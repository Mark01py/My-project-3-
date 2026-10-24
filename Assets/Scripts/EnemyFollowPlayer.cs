using UnityEngine;
using UnityEngine.AI;

// controla o inimigo seguindo o player pelo NavMesh
public class EnemyFollowPlayer : MonoBehaviour
{
    // referência do player
    public Transform player;

    // componente NavMeshAgent do inimigo
    NavMeshAgent agent;

    // executa ao iniciar
    void Start()
    {
        // pega o NavMeshAgent que está no inimigo
        agent = GetComponent<NavMeshAgent>();

        ConfigureCollisionAgainstPlayer();

        // tenta encontrar o player automaticamente se o campo não estiver preenchido
        if (player == null)
        {
            var playerGO = GameObject.FindWithTag("Player");
            if (playerGO != null)
            {
                player = playerGO.transform;
            }
            else
            {
                var pm = FindFirstObjectByType<PlayerMovement>();
                if (pm != null)
                {
                    player = pm.transform;
                }
                else
                {
                    var ph = FindFirstObjectByType<PlayerHealth>();
                    if (ph != null)
                    {
                        player = ph.transform;
                    }
                    else
                    {
                        var named = GameObject.Find("Player");
                        if (named != null)
                        {
                            player = named.transform;
                        }
                    }
                }
            }

            if (player == null)
            {
                Debug.LogWarning("EnemyFollowPlayer: não encontrou o player automaticamente. Arraste o GameObject do player para o campo 'player' no Inspector.");
            }
        }
    }

    // executa a cada frame
    void Update()
    {
        // se não tiver player, não faz nada
        if (player == null) return;

        // manda o inimigo calcular caminho até o player
        if (agent != null)
        {
            agent.SetDestination(player.position);
        }
    }

    private void ConfigureCollisionAgainstPlayer()
    {
        Collider enemyCollider = GetComponent<Collider>();
        if (enemyCollider == null)
        {
            return;
        }

        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO == null)
        {
            return;
        }

        Collider playerCollider = playerGO.GetComponent<Collider>();
        if (playerCollider == null)
        {
            return;
        }

        Physics.IgnoreCollision(enemyCollider, playerCollider, true);
    }
}