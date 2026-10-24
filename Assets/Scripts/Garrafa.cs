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

        EnemyStatus enemy = collision.GetComponent<EnemyStatus>();
        if (enemy != null)
        {
            enemy.GetHit(damage);
            alreadyHit = true; // Impede novos danos até o próximo ataque
        }
    }
}