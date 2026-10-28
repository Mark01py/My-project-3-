using UnityEngine;
using UnityEngine.AI;

public enum EnemyAttackType { Melee, Ranged }

// cerebro do inimigo: guarda os parametros de balanceamento, cria os estados e
// oferece a logica de movimento/animacao/combate que os estados usam
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyBrain : MonoBehaviour
{
    [Header("Movimento")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3.5f;
    public float returnSpeed = 2.5f;
    public float acceleration = 8f;
    public float stopTolerance = 0.8f;

    [Header("Patrulha")]
    // se vazio, patrulha pontos aleatorios em volta do ponto de origem
    public Transform[] waypoints;
    public float patrolRadius = 8f;
    public float idleTime = 2f;

    [Header("Perseguicao e busca")]
    // tempo entre ver o player e comecar a reagir
    public float reactionTime = 0.3f;
    // tempo sem ver o player ate desistir da perseguicao direta
    public float loseTargetTime = 1.5f;
    public float maxChaseDistance = 25f;
    public float searchTime = 5f;
    public float searchTurnSpeed = 90f;

    [Header("Combate")]
    public EnemyAttackType attackType = EnemyAttackType.Melee;
    public float damage = 25f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.2f;
    // atraso entre iniciar a animacao e o golpe acertar (sincroniza dano com a animacao)
    public float attackHitDelay = 0.4f;
    public float turnSpeed = 8f;

    [Header("Modelo")]
    // tamanho do modelo 3D em unidades de mundo (0 = nao mexe na escala do filho)
    public float modelWorldScale = 3.71f;
    // mantem os pes do modelo no chao do NavMesh, qualquer que seja a animacao tocando
    public bool groundFeet = true;
    // distancia do osso do pe/dedos ate a sola, em unidades de mundo
    public float footOffset = 0.15f;
    // velocidade em que a animacao de andar tem o ritmo original; acima disso ela toca mais rapido
    public float walkReferenceSpeed = 2f;

    [Header("Dano e morte")]
    public float hurtDuration = 0.4f;
    public float deathDestroyDelay = 4f;
    // se nao houver animacao de morte, o corpo tomba por codigo
    public bool proceduralDeath = true;

    public NavMeshAgent Agent { get; private set; }
    public EnemyPerception Perception { get; private set; }
    public Vector3 Home { get; private set; }
    public bool NoticesPlayer { get; private set; }
    public bool IsDead { get; private set; }
    public string CurrentStateName => machine != null && machine.Current != null ? machine.Current.GetType().Name : "-";

    public IdleState Idle { get; private set; }
    public PatrolState Patrol { get; private set; }
    public ChaseState Chase { get; private set; }
    public AttackState Attack { get; private set; }
    public SearchState Search { get; private set; }
    public HurtState Hurt { get; private set; }
    public DeadState Dead { get; private set; }
    public ReturnState Return { get; private set; }

    private EnemyStateMachine machine;
    private Animator animator;
    private Transform model;
    private float seenTime;
    private int waypointIndex;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HurtHash = Animator.StringToHash("Hurt");
    private static readonly int DeadHash = Animator.StringToHash("Dead");
    private bool hasSpeed, hasAttack, hasHurt, hasDead;
    private readonly RaycastHit[] floorHits = new RaycastHit[8];

    void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Agent.acceleration = acceleration;

        Perception = GetComponent<EnemyPerception>();
        if (Perception == null) Perception = gameObject.AddComponent<EnemyPerception>();

        // usa o Animator do modelo (filho); o da raiz, se existir, e um resto do setup antigo
        foreach (var a in GetComponentsInChildren<Animator>(true))
        {
            if (a.transform == transform) continue;
            animator = a;
            break;
        }
        if (animator != null)
        {
            model = animator.transform;
            AjustarModelo();
            foreach (var p in animator.parameters)
            {
                if (p.nameHash == SpeedHash) hasSpeed = true;
                else if (p.nameHash == AttackHash) hasAttack = true;
                else if (p.nameHash == HurtHash) hasHurt = true;
                else if (p.nameHash == DeadHash) hasDead = true;
            }
        }

        Idle = new IdleState(this);
        Patrol = new PatrolState(this);
        Chase = new ChaseState(this);
        Attack = new AttackState(this);
        Search = new SearchState(this);
        Hurt = new HurtState(this);
        Dead = new DeadState(this);
        Return = new ReturnState(this);
        machine = new EnemyStateMachine();
    }

    void Start()
    {
        Home = transform.position;
        machine.Change(Idle);
    }

    void Update()
    {
        if (IsDead)
        {
            machine.Tick();
            return;
        }

        // reacao: o player precisa ficar visivel por reactionTime antes de ser notado
        if (Perception.CanSeeTarget) seenTime += Time.deltaTime;
        else seenTime = 0f;
        NoticesPlayer = seenTime >= reactionTime;

        machine.Tick();

        if (animator != null && hasSpeed && Agent.enabled)
        {
            float velocity = Agent.velocity.magnitude;
            animator.SetFloat(SpeedHash, velocity, 0.1f, Time.deltaTime);
            // o passo da animacao acompanha a velocidade real, para as pernas nao "patinarem"
            animator.speed = Mathf.Clamp(velocity / walkReferenceSpeed, 1f, 3f);
        }
    }

    // o modelo e muito pequeno na escala 1; aplica a escala em unidades de mundo (compensando a
    // escala da raiz) e apoia os pes no chao do NavMesh (a raiz fica baseOffset acima dele)
    void AjustarModelo()
    {
        if (modelWorldScale <= 0f) return;
        Vector3 pai = transform.lossyScale;
        model.localScale = new Vector3(modelWorldScale / pai.x, modelWorldScale / pai.y, modelWorldScale / pai.z);
        model.localPosition = new Vector3(0f, -Agent.baseOffset / pai.y, 0f);
    }

    // depois que a animacao posiciona os ossos, sobe/desce o modelo para o pe mais baixo tocar o chao
    void LateUpdate()
    {
        if (!groundFeet || model == null || animator == null || !animator.isHuman) return;

        Transform left = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
        Transform right = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        if (left == null || right == null) return;

        float lowest = Mathf.Min(left.position.y, right.position.y) - footOffset;
        float error = FloorY() - lowest;
        Vector3 p = model.position;
        p.y += Mathf.Lerp(0f, error, 1f - Mathf.Exp(-15f * Time.deltaTime));
        model.position = p;
    }

    // altura do piso visivel logo abaixo do inimigo: o NavMesh pode estar mais baixo que o piso
    // (aqui chega a ~0.4), entao o chao dos pes vem de um raycast, nao da altura do agente
    float FloorY()
    {
        int count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 3f, Vector3.down, floorHits, 12f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        float y = transform.position.y;
        for (int i = 0; i < count; i++)
        {
            var h = floorHits[i];
            if (h.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<EnemyBrain>() != null) continue;
            if (h.collider.GetComponentInParent<PlayerHealth>() != null) continue;
            if (h.distance < best) { best = h.distance; y = h.point.y; }
        }
        return y;
    }

    // ---- API usada pelos estados ----

    public void GoTo(EnemyState state)
    {
        if (!IsDead) machine.Change(state);
    }

    public void MoveTo(Vector3 destination, float speed)
    {
        if (!Agent.isOnNavMesh) return;
        Agent.isStopped = false;
        Agent.speed = speed;

        // destino fora do NavMesh (ex.: player no fundo, em cima de algo) deixaria o caminho invalido
        // e o inimigo parado; projeta o destino no ponto navegavel mais proximo
        if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            destination = hit.position;
        Agent.SetDestination(destination);
    }

    public void StopMoving()
    {
        if (Agent.isOnNavMesh) Agent.isStopped = true;
    }

    public bool HasReached(Vector3 point)
    {
        Vector3 flat = point - transform.position;
        flat.y = 0f;
        return flat.magnitude <= stopTolerance + Agent.stoppingDistance;
    }

    public float DistanceToTarget()
    {
        if (Perception.Target == null) return float.MaxValue;
        Vector3 flat = Perception.Target.position - transform.position;
        flat.y = 0f;
        return flat.magnitude;
    }

    public float DistanceFromHome()
    {
        Vector3 flat = Home - transform.position;
        flat.y = 0f;
        return flat.magnitude;
    }

    public void FaceTarget(Vector3 point)
    {
        Vector3 dir = point - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    public Vector3 NextPatrolPoint()
    {
        if (waypoints != null && waypoints.Length > 0)
        {
            var wp = waypoints[waypointIndex % waypoints.Length];
            waypointIndex++;
            return wp.position;
        }

        Vector3 random = Home + Random.insideUnitSphere * patrolRadius;
        random.y = Home.y;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            return hit.position;
        return Home;
    }

    // ---- combate ----

    public void PlayAttack()
    {
        if (animator != null && hasAttack) animator.SetTrigger(AttackHash);
    }

    // chamado no momento do golpe (attackHitDelay depois do inicio da animacao)
    public void DealDamage()
    {
        var target = Perception.Target;
        if (target == null) return;

        if (attackType == EnemyAttackType.Melee)
        {
            if (DistanceToTarget() > attackRange * 1.3f) return;
        }
        else if (!Perception.CanSeeTarget) return;

        var health = target.GetComponentInParent<PlayerHealth>();
        if (health != null) health.TakeDamage(damage);
    }

    // ---- dano e morte ----

    public void OnHurt()
    {
        if (IsDead) return;
        Perception.Alert();
        machine.Change(Hurt);
    }

    public void Die()
    {
        if (IsDead) return;
        machine.Change(Dead);
    }

    public void PlayHurt()
    {
        if (animator != null && hasHurt) animator.SetTrigger(HurtHash);
    }

    public void OnDeadEnter()
    {
        IsDead = true;
        GameEvents.RaiseEnemyKilled();
        if (Agent.isOnNavMesh) Agent.isStopped = true;
        Agent.enabled = false;

        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        var rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // sai da contagem de inimigos da fase (EnemySceneChanger usa a tag)
        gameObject.tag = "Untagged";

        if (animator != null && hasDead) animator.SetBool(DeadHash, true);
    }

    // tombo simples quando nao ha animacao de morte
    public void TickDeath(float time)
    {
        if (!proceduralDeath || model == null) return;
        float t = Mathf.Clamp01(time / 0.5f);
        model.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -90f, t), 0f, 0f);
    }
}
