using UnityEngine;

// Idle: parado por um instante antes de voltar a rotina (patrulha ou vagar).
public class IdleState : IEnemyState
{
    private EnemyBrain enemy;
    private float timer;

    public IdleState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        timer = 0f;
        enemy.movement.Stop();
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

        timer += Time.deltaTime;

        if (timer >= enemy.idleTime)
            enemy.ChangeState(enemy.Routine());
    }

    public void Exit()
    {
    }
}
