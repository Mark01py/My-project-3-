using UnityEngine;

// Patrol: anda entre os pontos de patrulha (PatrolPoint_A, B, C, D). Ao ver o jogador, passa para Chase;
// ao ouvir um ruido ou receber um alerta de aliado, passa para Investigate.
public class PatrolState : IEnemyState
{
    private EnemyBrain enemy;

    public PatrolState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        enemy.movement.SetSpeed(enemy.patrolSpeed);
        enemy.movement.GoToNextPatrolPoint();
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
            enemy.movement.GoToNextPatrolPoint();
        }
    }

    public void Exit()
    {
    }
}
