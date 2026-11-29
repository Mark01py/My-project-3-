using UnityEngine;

// Comunicacao entre inimigos: quando um ve o jogador, avisa os aliados proximos (OverlapSphere + layer Enemy).
public class EnemyCommunication : MonoBehaviour
{
    public float alertRadius = 15f;
    public LayerMask enemyLayer = ~0;

    private readonly Collider[] buffer = new Collider[24];

    public void AlertNearbyEnemies(Vector3 playerPosition)
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, alertRadius, buffer, enemyLayer, QueryTriggerInteraction.Ignore);

        EnemyBrain last = null;
        for (int i = 0; i < count; i++)
        {
            EnemyBrain brain = buffer[i].GetComponentInParent<EnemyBrain>();

            // um inimigo pode ter varios colliders: avisa cada um uma vez
            if (brain != null && brain.gameObject != gameObject && brain != last)
            {
                last = brain;
                brain.ReceiveAlert(playerPosition);
            }
        }
    }
}
