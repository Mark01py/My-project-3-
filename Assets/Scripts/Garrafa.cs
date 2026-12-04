using UnityEngine;

public class Garrafa : MonoBehaviour
{
    public float damage = 2f;
    // duração da janela em que a garrafa causa dano (a partir do instante do golpe, vindo do Animation Event)
    public float attackWindow = 0.4f;

    private Animator animator;
    private AudioController audioController;

    // Flag que impede múltiplos danos no mesmo ataque
    private bool alreadyHit = false;
    private float attackUntil = -1f;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioController = FindFirstObjectByType<AudioController>();
    }

    // chamado no momento do golpe (Animation Event do ataque do Skatista): abre a janela de dano
    public void Attack()
    {
        // a animacao de ataque agora vem do Animator do Skatista; a da garrafa so toca se existir
        if (animator != null && animator.enabled && animator.runtimeAnimatorController != null)
            animator.Play("Ataque");
        if (audioController != null)
            audioController.TocarEfeito(AudioController.SOM_ESTOCADA);

        // Reseta o flag para este novo ataque e abre a janela de dano
        alreadyHit = false;
        attackUntil = Time.time + attackWindow;
    }

    void OnTriggerEnter(Collider collision)
    {
        TryHit(collision);
    }

    // inimigo que ja estava encostado quando o golpe comecou
    void OnTriggerStay(Collider collision)
    {
        TryHit(collision);
    }

    void TryHit(Collider collision)
    {
        // so causa dano durante o golpe, e uma vez por golpe
        if (alreadyHit || Time.time > attackUntil) return;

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
