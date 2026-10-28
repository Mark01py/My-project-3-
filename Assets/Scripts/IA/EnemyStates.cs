using UnityEngine;

// Idle: parado no lugar ate decidir patrulhar
public class IdleState : EnemyState
{
    private float timer;
    public IdleState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        brain.StopMoving();
        timer = 0f;
    }

    public override void Tick()
    {
        if (brain.NoticesPlayer) { brain.GoTo(brain.Chase); return; }

        timer += Time.deltaTime;
        if (timer >= brain.idleTime) brain.GoTo(brain.Patrol);
    }
}

// Patrol: anda entre waypoints (ou pontos aleatorios perto do ponto de origem)
public class PatrolState : EnemyState
{
    private Vector3 destination;
    public PatrolState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        destination = brain.NextPatrolPoint();
        brain.MoveTo(destination, brain.patrolSpeed);
    }

    public override void Tick()
    {
        if (brain.NoticesPlayer) { brain.GoTo(brain.Chase); return; }
        if (brain.HasReached(destination)) brain.GoTo(brain.Idle);
    }
}

// Chase: persegue o player enquanto ele estiver visivel
public class ChaseState : EnemyState
{
    private float lostTimer;
    private float nextPath;
    public ChaseState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        lostTimer = 0f;
        nextPath = 0f;
    }

    public override void Tick()
    {
        var perception = brain.Perception;
        if (perception.Target == null) { brain.GoTo(brain.Return); return; }

        if (perception.CanSeeTarget) lostTimer = 0f;
        else lostTimer += Time.deltaTime;

        if (lostTimer >= brain.loseTargetTime) { brain.GoTo(brain.Search); return; }
        if (brain.DistanceFromHome() > brain.maxChaseDistance) { brain.GoTo(brain.Return); return; }
        if (brain.DistanceToTarget() <= brain.attackRange && perception.CanSeeTarget) { brain.GoTo(brain.Attack); return; }

        if (Time.time >= nextPath)
        {
            nextPath = Time.time + 0.1f;
            Vector3 goal = perception.CanSeeTarget ? perception.Target.position : perception.LastKnownPosition;
            brain.MoveTo(goal, brain.chaseSpeed);
        }
    }
}

// Attack: para, encara o player e ataca respeitando cooldown e alcance
public class AttackState : EnemyState
{
    private float nextAttack;
    private float pendingHit = -1f;
    public AttackState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        brain.StopMoving();
        pendingHit = -1f;
    }

    public override void Exit()
    {
        pendingHit = -1f;
    }

    public override void Tick()
    {
        var perception = brain.Perception;
        if (perception.Target == null) { brain.GoTo(brain.Return); return; }

        brain.FaceTarget(perception.Target.position);

        if (pendingHit >= 0f && Time.time >= pendingHit)
        {
            pendingHit = -1f;
            brain.DealDamage();
        }

        // so troca de estado depois de terminar o golpe em andamento
        if (pendingHit < 0f)
        {
            bool outOfRange = brain.DistanceToTarget() > brain.attackRange * 1.3f;
            if (outOfRange || !perception.CanSeeTarget) { brain.GoTo(brain.Chase); return; }

            if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + brain.attackCooldown;
                pendingHit = Time.time + brain.attackHitDelay;
                brain.PlayAttack();
            }
        }
    }
}

// Search: vai ate a ultima posicao conhecida do player e procura por um tempo
public class SearchState : EnemyState
{
    private float timer;
    private bool arrived;
    public SearchState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        timer = 0f;
        arrived = false;
        brain.MoveTo(brain.Perception.LastKnownPosition, brain.chaseSpeed);
    }

    public override void Tick()
    {
        if (brain.NoticesPlayer) { brain.GoTo(brain.Chase); return; }

        if (!arrived && brain.HasReached(brain.Perception.LastKnownPosition))
        {
            arrived = true;
            brain.StopMoving();
        }

        if (arrived)
        {
            brain.transform.Rotate(0f, brain.searchTurnSpeed * Time.deltaTime, 0f);
            timer += Time.deltaTime;
            if (timer >= brain.searchTime) brain.GoTo(brain.Return);
        }
    }
}

// Hurt: leva dano, para por um instante e depois reage ao agressor
public class HurtState : EnemyState
{
    private float timer;
    public HurtState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        timer = 0f;
        brain.StopMoving();
        brain.PlayHurt();
    }

    public override void Tick()
    {
        timer += Time.deltaTime;
        if (timer >= brain.hurtDuration) brain.GoTo(brain.Chase);
    }
}

// Dead: desliga navegacao e colisao, sai da contagem de inimigos e some depois de um tempo
public class DeadState : EnemyState
{
    private float timer;
    public DeadState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        timer = 0f;
        brain.OnDeadEnter();
    }

    public override void Tick()
    {
        timer += Time.deltaTime;
        brain.TickDeath(timer);
        if (timer >= brain.deathDestroyDelay) Object.Destroy(brain.gameObject);
    }
}

// Return: perdeu o alvo, volta ao ponto de origem e retoma o comportamento inicial
public class ReturnState : EnemyState
{
    public ReturnState(EnemyBrain brain) : base(brain) { }

    public override void Enter()
    {
        brain.MoveTo(brain.Home, brain.returnSpeed);
    }

    public override void Tick()
    {
        if (brain.NoticesPlayer) { brain.GoTo(brain.Chase); return; }
        if (brain.HasReached(brain.Home)) brain.GoTo(brain.Idle);
    }
}
