using UnityEngine;

// Investigate: vai ate o lugar de um ruido ou alerta. Se ver o jogador, persegue; se chegar sem ver ninguem, procura (Search).
public class InvestigateState : IEnemyState
{
    private EnemyBrain enemy;
    private Vector3 position;

    public InvestigateState(EnemyBrain enemy, Vector3 position)
    {
        this.enemy = enemy;
        this.position = position;
    }

    public void Enter()
    {
        enemy.movement.SetSpeed(enemy.investigateSpeed);
        enemy.movement.MoveTo(position);
    }

    public void Update()
    {
        if (enemy.CanSeePlayer())
        {
            enemy.PlayerSeen();
            enemy.ChangeState(enemy.Chase);
            return;
        }

        // um ruido mais novo muda o destino
        if (enemy.ConsumeNoise(out Vector3 noisePosition))
        {
            position = noisePosition;
            enemy.movement.MoveTo(position);
        }

        if (enemy.movement.ReachedDestination())
        {
            enemy.ChangeState(enemy.Search);
        }
    }

    public void Exit()
    {
    }
}
