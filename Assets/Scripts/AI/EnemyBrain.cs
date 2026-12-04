using UnityEngine;

// Cerebro do inimigo: guarda o estado atual da maquina de estados, os sistemas (sensor, movimento, animator,
// comunicacao) e os parametros de balanceamento. Cada comportamento vive em uma classe de estado separada
// (IdleState, PatrolState, WanderState, InvestigateState, ChaseState, AttackState, SearchState, HurtState,
// DeadState, ReturnState). Para criar um comportamento novo basta uma nova classe que implemente IEnemyState.
public class EnemyBrain : MonoBehaviour
{
    [Header("Systems")]
    public EnemySensor sensor;
    public EnemyMovement movement;
    public EnemyAnimator enemyAnimator;
    public EnemyCommunication communication;

    [Header("Behavior")]
    public bool isPatroller = true;
    public float searchTime = 5f;
    public float idleTime = 2f;
    public float wanderRadius = 10f;
    // tempo que o player precisa ficar visivel ate o inimigo reagir
    public float reactionTime = 0.3f;

    [Header("Velocidades")]
    public float patrolSpeed = 2f;
    public float investigateSpeed = 2.5f;
    public float chaseSpeed = 3.5f;

    [Header("Combate")]
    public float damage = 25f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.2f;
    // tempo de seguranca: se o Animation Event do golpe nao vier, o dano sai depois desse intervalo
    public float attackHitDelay = 1.0f;
    public float turnSpeed = 8f;

    [Header("Dano e morte")]
    public float hurtDuration = 0.4f;
    public float deathDestroyDelay = 4f;

    // ---- estados (criados uma vez e reaproveitados: menos lixo para o Garbage Collector) ----
    public IdleState Idle { get; private set; }
    public PatrolState Patrol { get; private set; }
    public WanderState Wander { get; private set; }
    public ChaseState Chase { get; private set; }
    public AttackState Attack { get; private set; }
    public SearchState Search { get; private set; }
    public HurtState Hurt { get; private set; }
    public DeadState Dead { get; private set; }
    public ReturnState Return { get; private set; }

    public Vector3 Home { get; private set; }
    public bool IsDead { get; private set; }
    public string CurrentStateName => currentState != null ? currentState.GetType().Name : "-";

    private IEnemyState currentState;
    private EnemyRagdoll ragdoll;

    private Vector3 lastKnownPosition;
    private bool hasNoise;
    private bool hasAlert;
    private float seenTime;
    private bool hitDealt;

    void Awake()
    {
        if (sensor == null) sensor = GetComponent<EnemySensor>();
        if (movement == null) movement = GetComponent<EnemyMovement>();
        if (enemyAnimator == null) enemyAnimator = GetComponent<EnemyAnimator>();
        if (communication == null) communication = GetComponent<EnemyCommunication>();
        ragdoll = GetComponent<EnemyRagdoll>();

        Idle = new IdleState(this);
        Patrol = new PatrolState(this);
        Wander = new WanderState(this);
        Chase = new ChaseState(this);
        Attack = new AttackState(this);
        Search = new SearchState(this);
        Hurt = new HurtState(this);
        Dead = new DeadState(this);
        Return = new ReturnState(this);
    }

    void Start()
    {
        Home = transform.position;

        if (sensor != null && sensor.player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                sensor.player = playerObject.transform;
        }

        // o corpo principal do inimigo nao colide com o player (nao o empurra); o dano vem do ataque
        var myCollider = GetComponent<Collider>();
        if (sensor != null && sensor.player != null && myCollider != null)
            foreach (var c in sensor.player.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(myCollider, c, true);

        ChangeState(Routine());
    }

    void Update()
    {
        // reacao: o player precisa ficar visivel por reactionTime antes de ser notado
        if (!IsDead && sensor != null)
        {
            if (sensor.CanSeePlayer()) seenTime += Time.deltaTime;
            else seenTime = 0f;
        }

        currentState?.Update();

        if (!IsDead && enemyAnimator != null && movement != null && movement.agent != null && movement.agent.enabled)
            enemyAnimator.SetSpeed(movement.agent.velocity.magnitude);
    }

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null || newState == currentState)
            return;

        currentState?.Exit();

        currentState = newState;

        // em alerta (ritmo de perseguicao na Blend Tree) so perseguindo, atacando, procurando ou ferido
        if (enemyAnimator != null)
            enemyAnimator.SetAlert(newState == Chase || newState == Attack || newState == Search || newState == Hurt);

        currentState?.Enter();
    }

    // comportamento padrao quando nao ha nada a fazer: patrulhar entre pontos ou vagar
    public IEnemyState Routine()
    {
        if (isPatroller && movement != null && movement.HasPatrolPoints)
            return Patrol;

        return Wander;
    }

    // ---- percepcao ----

    public bool CanSeePlayer()
    {
        return sensor != null && sensor.CanSeePlayer() && seenTime >= reactionTime;
    }

    public Vector3 GetLastKnownPosition()
    {
        return lastKnownPosition;
    }

    public float DistanceToPlayer()
    {
        if (sensor == null || sensor.player == null)
            return float.MaxValue;

        Vector3 flat = sensor.player.position - transform.position;
        flat.y = 0f;
        return flat.magnitude;
    }

    public void FacePlayer()
    {
        if (sensor == null || sensor.player == null)
            return;

        Vector3 dir = sensor.player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    // ---- ruido e alerta ----

    public void ReceiveNoise(Vector3 position)
    {
        if (IsDead) return;
        lastKnownPosition = position;
        hasNoise = true;
    }

    public void ReceiveAlert(Vector3 position)
    {
        if (IsDead) return;
        lastKnownPosition = position;
        hasAlert = true;
    }

    public bool ConsumeNoise(out Vector3 position)
    {
        position = lastKnownPosition;

        if (!hasNoise)
            return false;

        hasNoise = false;
        return true;
    }

    public bool ConsumeAlert(out Vector3 position)
    {
        position = lastKnownPosition;

        if (!hasAlert)
            return false;

        hasAlert = false;
        return true;
    }

    // estimulos antigos perdem o sentido quando o inimigo ja viu o player
    public void ClearStimuli()
    {
        hasNoise = false;
        hasAlert = false;
    }

    public void PlayerSeen()
    {
        lastKnownPosition = sensor.player.position;

        if (communication != null)
        {
            communication.AlertNearbyEnemies(lastKnownPosition);
        }

        if (enemyAnimator != null)
            enemyAnimator.SetAlert(true);
    }

    public float SearchDuration()
    {
        return searchTime;
    }

    // ---- combate ----

    public void PlayAttack()
    {
        hitDealt = false;
        if (enemyAnimator != null) enemyAnimator.PlayAttack();
    }

    // Animation Event do clipe de ataque: o punho chegou ao ponto do golpe
    // contador de Animation Events recebidos (estatistica para testes)
    public static int AnimHitEvents;

    public void OnAnimHit()
    {
        AnimHitEvents++;
        if (IsDead || hitDealt) return;
        hitDealt = true;
        DealDamage();
    }

    // timer de seguranca do AttackState: so causa dano se o evento nao veio
    public void DealDamageIfNotDealt()
    {
        if (hitDealt) return;
        hitDealt = true;
        DealDamage();
    }

    void DealDamage()
    {
        if (sensor == null || sensor.player == null) return;
        if (DistanceToPlayer() > attackRange * 1.3f) return;

        var health = sensor.player.GetComponentInParent<PlayerHealth>();
        if (health != null) health.TakeDamage(damage);
    }

    // ---- dano e morte (chamados pelo EnemyStatus) ----

    public void OnHurt()
    {
        if (IsDead) return;
        if (sensor != null && sensor.player != null) lastKnownPosition = sensor.player.position;
        ChangeState(Hurt);
    }

    public void Die()
    {
        if (IsDead) return;
        ChangeState(Dead);
    }

    // chamado pelo DeadState: desliga navegacao e colisao e solta o ragdoll (Character Joints)
    public void OnDeadEnter()
    {
        IsDead = true;
        GameEvents.RaiseEnemyKilled();

        if (movement != null) movement.Stop();
        if (movement != null && movement.agent != null) movement.agent.enabled = false;

        var rb = GetComponent<Rigidbody>();
        // colisores do corpo principal saem; os das partes do ragdoll (com Rigidbody proprio) ficam
        foreach (var c in GetComponentsInChildren<Collider>())
            if (c.attachedRigidbody == null || c.attachedRigidbody == rb) c.enabled = false;
        if (rb != null) rb.isKinematic = true;

        // sai da contagem de inimigos da fase (EnemySceneChanger usa a tag)
        gameObject.tag = "Untagged";

        if (ragdoll != null && ragdoll.HasParts)
        {
            Vector3 from = sensor != null && sensor.player != null ? sensor.player.position : transform.position - transform.forward;
            ragdoll.Activate(from);
        }
        else if (enemyAnimator != null) enemyAnimator.SetDead(true);
    }
}
