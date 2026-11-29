using UnityEngine;

// Chase: persegue o jogador enquanto ele estiver visivel. Perto o bastante, ataca; se perder o alvo, procura (Search).
public class ChaseState : IEnemyState
{
    private EnemyBrain enemy;
    private float nextPath;

    public ChaseState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        nextPath = 0f;
        enemy.ClearStimuli();
        enemy.movement.SetSpeed(enemy.chaseSpeed);
        enemy.movement.agent.isStopped = false;
    }

    public void Update()
    {
        if (enemy.sensor == null ||
            enemy.sensor.player == null)
            return;

        if (enemy.CanSeePlayer())
        {
            if (enemy.DistanceToPlayer() <= enemy.attackRange)
            {
                enemy.ChangeState(enemy.Attack);
                return;
            }

            // recalcula o caminho a cada 0.1 s, nao a cada frame
            if (Time.time >= nextPath)
            {
                nextPath = Time.time + 0.1f;
                enemy.movement.MoveTo(enemy.sensor.player.position);
            }
        }
        else
        {
            enemy.ChangeState(enemy.Search);
        }
    }

    public void Exit()
    {
    }
}
