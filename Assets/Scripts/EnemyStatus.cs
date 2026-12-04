using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    public float life = 10f;

    [Header("Áudio")]
    public int somMorteIndex = 5; // padrão: zumbi lento (índice 5)
    private AudioController audioController;
    private EnemyBrain brain;
    private bool dead = false;

    void Start()
    {
        audioController = FindFirstObjectByType<AudioController>();
        brain = GetComponent<EnemyBrain>();
    }

    public void GetHit(float damage)
    {
        if (dead) return;

        life -= damage;
        Debug.Log("Vida do inimigo: " + life);

        // particulas de impacto (pool): maiores na morte
        Efeitos.Impacto(transform.position + Vector3.up * 2f, life <= 0 ? 2f : 1f);

        if (life <= 0)
        {
            dead = true;

            if (audioController != null)
                audioController.TocarEfeito(somMorteIndex);

            // com IA, o inimigo entra no estado Dead; sem IA, é destruído direto
            if (brain != null) brain.Die();
            else Destroy(gameObject);
        }
        else if (brain != null)
        {
            brain.OnHurt();
        }
    }
}
