using UnityEngine;

// Search: vai ate a ultima posicao conhecida do jogador e procura por um tempo. Se o ve, volta a perseguir;
// se o tempo acaba, retorna ao ponto de origem (Return).
public class SearchState : IEnemyState
{
    private EnemyBrain enemy;
    private float timer;
    private bool arrived;

    public SearchState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        timer = 0f;
        arrived = false;

        enemy.movement.SetSpeed(enemy.chaseSpeed);
        enemy.movement.MoveTo(
            enemy.GetLastKnownPosition());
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

        if (!arrived && enemy.movement.ReachedDestination())
        {
            arrived = true;
            enemy.movement.Stop();
        }

        // chegou: gira no lugar olhando em volta
        if (arrived)
            enemy.transform.Rotate(0f, 90f * Time.deltaTime, 0f);

        timer += Time.deltaTime;

        if (timer >= enemy.SearchDuration())
        {
            enemy.ChangeState(enemy.Return);
        }
    }

    public void Exit()
    {
    }
}
