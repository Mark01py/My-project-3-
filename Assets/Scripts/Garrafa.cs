using UnityEngine;

public class Garrafa : MonoBehaviour
{
    public float damage = 2f;
    private Animator animator;
    private AudioController audioController;

    // Flag que impede múltiplos danos no mesmo ataque
    private bool alreadyHit = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioController = FindFirstObjectByType<AudioController>();
    }

    public void Attack()
    {
        // a animacao de ataque agora vem do Animator do Skatista; a da garrafa so toca se existir
        if (animator != null && animator.enabled && animator.runtimeAnimatorController != null)
            animator.Play("Ataque");
        if (audioController != null)
            audioController.TocarEfeito(AudioController.SOM_ESTOCADA);

        // Reseta o flag para este novo ataque
        alreadyHit = false;
    }

    void OnTriggerEnter(Collider collision)
    {
        // Se já acertou alguém neste ataque, ignora
        if (alreadyHit) return;

        // barreira de Fixed Joints: o golpe empurra os blocos e pode romper as juntas
        BreakableBarrier barrier = collision.GetComponentInParent<BreakableBarrier>();
        if (barrier != null)
        {
            barrier.Hit(transform.position);
            alreadyHit = true;
            return;
        }

        Destructible destructible = collision.GetComponentInParent<Destructible>();
        if (destructible != null)
        {
            destructible.TakeDamage(damage);
            alreadyHit = true;
            return;
        }

        EnemyStatus enemy = collision.GetComponent<EnemyStatus>();
        if (enemy != null)
        {
            enemy.GetHit(damage);
            alreadyHit = true; // Impede novos danos até o próximo ataque
        }
    }
}