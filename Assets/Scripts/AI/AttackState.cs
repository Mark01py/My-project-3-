using UnityEngine;

// Attack: para, encara o jogador e ataca respeitando alcance e cooldown. O dano sai no Animation Event do golpe
// (EnemyBrain.OnAnimHit); o timer de seguranca so cobre o caso do evento nao chegar.
public class AttackState : IEnemyState
{
    private EnemyBrain enemy;
    private float nextAttack;
    private float safetyHit = -1f;

    public AttackState(EnemyBrain enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        enemy.movement.Stop();
        safetyHit = -1f;
    }

    public void Update()
    {
        if (enemy.sensor == null || enemy.sensor.player == null)
        {
            enemy.ChangeState(enemy.Return);
            return;
        }

        enemy.FacePlayer();

        if (safetyHit >= 0f && Time.time >= safetyHit)
        {
            safetyHit = -1f;
            enemy.DealDamageIfNotDealt();
        }

        // so troca de estado depois de terminar o golpe em andamento
        if (safetyHit < 0f)
        {
            bool outOfRange = enemy.DistanceToPlayer() > enemy.attackRange * 1.3f;

            if (outOfRange || !enemy.CanSeePlayer())
            {
                enemy.ChangeState(enemy.Chase);
                return;
            }

            if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + enemy.attackCooldown;
                safetyHit = Time.time + enemy.attackHitDelay;
                enemy.PlayAttack();
            }
        }
    }

    public void Exit()
    {
        safetyHit = -1f;
    }
}
