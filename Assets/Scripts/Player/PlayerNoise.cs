using UnityEngine;

// o player faz barulho em certas acoes; os zumbis ouvem pelo NoiseSystem
public class PlayerNoise : MonoBehaviour
{
    public LayerMask enemyLayer = ~0;

    [Header("Raio do ruido (unidades de mundo)")]
    public float stepNoise = 8f;
    public float attackNoise = 30f;
    public float essenceNoise = 20f;

    public void MakeNoise(float radius)
    {
        NoiseSystem.EmitNoise(transform.position, radius, enemyLayer);
    }
}
