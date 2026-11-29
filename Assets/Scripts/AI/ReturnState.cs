using UnityEngine;

// Return: perdeu o alvo; volta ao ponto de origem e retoma a rotina (patrulha ou vagar).
public class ReturnState : IEnemyState
{
    private EnemyBrain enemy;

    public ReturnState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        enemy.movement.SetSpeed(enemy.patrolSpeed);
        enemy.movement.MoveTo(enemy.Home);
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
            enemy.ChangeState(enemy.Idle);
        }
    }

    public void Exit()
    {
    }
}
