using UnityEngine;

public class EnemyStatus : MonoBehaviour
{
    public float life = 10f;

    [Header("Áudio")]
    public int somMorteIndex = 5; // padrão: zumbi lento (índice 5)
    private AudioController audioController;

    void Start()
    {
        audioController = FindFirstObjectByType<AudioController>();
    }

    public void GetHit(float damage)
    {
        life -= damage;
        Debug.Log("Vida do inimigo: " + life);

        if (life <= 0)
        {
            if (audioController != null)
                audioController.TocarEfeito(somMorteIndex);

            // Destrói o inimigo
            Destroy(gameObject);
        }
    }
}