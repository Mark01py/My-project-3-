using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damage = 25f;
    public float damageCooldown = 1f;
    public float attackRange = 1.8f;
    private float nextDamageTime = 0f;

    private void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance <= attackRange && Time.time >= nextDamageTime)
        {
            PlayerHealth playerHealth = player.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}