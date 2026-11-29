using UnityEngine;

// Dead: desliga navegacao e colisao, solta o ragdoll, sai da contagem de inimigos da fase e some depois de um tempo.
public class DeadState : IEnemyState
{
    private EnemyBrain enemy;
    private float timer;

    public DeadState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        timer = 0f;
        enemy.OnDeadEnter();
    }

    public void Update()
    {
        timer += Time.deltaTime;

        if (timer >= enemy.deathDestroyDelay)
            Object.Destroy(enemy.gameObject);
    }

    public void Exit()
    {
    }
}
