using UnityEngine;
using UnityEngine.AI;

// liga o animator do modelo do zumbi ao movimento e ao ataque
public class ZombieAnimacao : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;
    private EnemyDamage enemyDamage;
    private Transform player;
    private float proximoAtaque = 0f;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        enemyDamage = GetComponent<EnemyDamage>();
        var playerGO = GameObject.FindWithTag("Player");
        if (playerGO != null) player = playerGO.transform;
    }

    void Update()
    {
        if (animator == null) return;

        bool andando = agent != null && agent.velocity.sqrMagnitude > 0.05f;
        animator.SetBool("IsMoving", andando);

        if (player == null || enemyDamage == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);
        if (distancia <= enemyDamage.attackRange && Time.time >= proximoAtaque)
        {
            animator.SetTrigger("Attack");
            proximoAtaque = Time.time + enemyDamage.damageCooldown;
        }
    }
}
