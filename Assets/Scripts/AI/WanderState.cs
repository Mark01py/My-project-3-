using UnityEngine;

// Wander: vaga por pontos aleatorios do NavMesh (usado quando o inimigo nao tem pontos de patrulha).
public class WanderState : IEnemyState
{
    private EnemyBrain enemy;

    public WanderState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        enemy.movement.SetSpeed(enemy.patrolSpeed);
        ChooseDestination();
    }

    public void Update()
    {
        if (enemy.CanSeePlayer())
        {
            enemy.PlayerSeen();
            enemy.ChangeState(enemy.Chase);
            return;
        }

        if (enemy.ConsumeAlert(out Vector3 alertPosition))
        {
            enemy.ChangeState(new InvestigateState(enemy, alertPosition));
            return;
        }

        if (enemy.ConsumeNoise(out Vector3 noisePosition))
        {
            enemy.ChangeState(new InvestigateState(enemy, noisePosition));
            return;
        }

        if (enemy.movement.ReachedDestination())
        {
            ChooseDestination();
        }
    }

    void ChooseDestination()
    {
        enemy.movement.GoToRandomPoint(enemy.wanderRadius);
    }

    public void Exit()
    {
    }
}
