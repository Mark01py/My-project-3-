using UnityEngine;

// Ruido: quem faz barulho (PlayerNoise) avisa os inimigos dentro do raio, sem conhecer cada um.
public static class NoiseSystem
{
    private static readonly Collider[] buffer = new Collider[32];

    public static void EmitNoise(Vector3 position, float radius, LayerMask enemyLayer)
    {
        int count = Physics.OverlapSphereNonAlloc(position, radius, buffer, enemyLayer, QueryTriggerInteraction.Ignore);

        EnemyBrain last = null;
        for (int i = 0; i < count; i++)
        {
            EnemyBrain brain = buffer[i].GetComponentInParent<EnemyBrain>();

            if (brain != null && brain != last)
            {
                last = brain;
                brain.ReceiveNoise(position);
            }
        }
    }
}
