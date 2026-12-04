using System.Collections;
using UnityEngine;

// Balanceamento: o dano de cada golpe de zumbi diminui conforme a fase tem mais zumbis, para que a pressao total
// sobre o jogador cresca devagar (dificuldade crescente) em vez de matar em segundos.
//   dano = orcamento / raiz(quantidade) x multiplicador do tipo
// Exemplo (orcamento 40): 14 zumbis = 10,7 de dano; 25 = 8; 41 = 6,2 (verde). O amarelo (rapido) bate mais fraco e o roxo (lento) mais forte.
public class DifficultyScaler : MonoBehaviour
{
    [Tooltip("Valor de referencia: dano de um zumbi comum quando ha 1 zumbi na fase")]
    public float damageBudget = 40f;
    public float minDamage = 4f;
    [Tooltip("Zumbis com velocidade de perseguicao acima disso sao 'rapidos' (batem mais fraco)")]
    public float fastSpeed = 5f;
    public float fastMultiplier = 0.8f;
    [Tooltip("Zumbis com velocidade de perseguicao abaixo disso sao 'lentos' (batem mais forte)")]
    public float slowSpeed = 2.5f;
    public float slowMultiplier = 1.5f;

    IEnumerator Start()
    {
        // espera o Spawner criar os zumbis (ele cria no Start)
        yield return null;
        yield return null;

        var zumbis = FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None);
        if (zumbis.Length == 0) yield break;

        float baseDamage = Mathf.Max(minDamage, damageBudget / Mathf.Sqrt(zumbis.Length));
        foreach (var z in zumbis)
        {
            float mult = 1f;
            if (z.chaseSpeed >= fastSpeed) mult = fastMultiplier;
            else if (z.chaseSpeed <= slowSpeed) mult = slowMultiplier;
            z.damage = Mathf.Max(minDamage, baseDamage * mult);
        }
        Debug.Log("Dificuldade: " + zumbis.Length + " zumbis, dano base " + baseDamage.ToString("F1"));
    }
}
