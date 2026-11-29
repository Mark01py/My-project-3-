using UnityEngine;

// Hurt: levou dano; para por um instante e depois reage ao agressor (Chase, que cai em Search se ele nao estiver visivel).
public class HurtState : IEnemyState
{
    private EnemyBrain enemy;
    private float timer;

    public HurtState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        timer = 0f;
        enemy.movement.Stop();

        if (enemy.enemyAnimator != null)
            enemy.enemyAnimator.PlayHurt();
    }

    public void Update()
    {
        timer += Time.deltaTime;

        if (timer >= enemy.hurtDuration)
            enemy.ChangeState(enemy.Chase);
    }

    public void Exit()
    {
    }
}
