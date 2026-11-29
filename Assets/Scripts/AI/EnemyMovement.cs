using UnityEngine;
using UnityEngine.AI;

// Movimentacao do inimigo pelo NavMesh. Separada da logica (EnemyBrain e estados): quem decide aonde ir e o
// estado; quem sabe COMO ir (NavMeshAgent, destinos, pontos de patrulha) e este componente.
public class EnemyMovement : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform[] patrolPoints;

    [Tooltip("Distancia (mundo) em que o destino conta como alcancado")]
    public float arrivalTolerance = 1f;

    private int currentPoint = 0;

    void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        // cada inimigo comeca a patrulha por um ponto diferente
        if (patrolPoints != null && patrolPoints.Length > 0)
            currentPoint = Random.Range(0, patrolPoints.Length);
    }

    public void SetSpeed(float speed)
    {
        agent.speed = speed;
    }

    public void Stop()
    {
        if (agent.isOnNavMesh)
            agent.isStopped = true;
    }

    public void MoveTo(Vector3 position)
    {
        if (!agent.isOnNavMesh)
            return;

        agent.isStopped = false;

        // destino fora do NavMesh deixaria o caminho invalido e o inimigo parado: usa o ponto navegavel mais proximo
        if (NavMesh.SamplePosition(position, out NavMeshHit hit, 15f, NavMesh.AllAreas))
            position = hit.position;

        agent.SetDestination(position);
    }

    public bool ReachedDestination()
    {
        if (!agent.isOnNavMesh || agent.pathPending)
            return false;

        return agent.remainingDistance <= agent.stoppingDistance + arrivalTolerance;
    }

    public bool HasPatrolPoints => patrolPoints != null && patrolPoints.Length > 0;

    public void GoToNextPatrolPoint()
    {
        if (!HasPatrolPoints)
            return;

        MoveTo(patrolPoints[currentPoint].position);

        currentPoint++;

        if (currentPoint >= patrolPoints.Length)
            currentPoint = 0;
    }

    public bool GoToRandomPoint(float radius)
    {
        Vector3 randomDirection = Random.insideUnitSphere * radius;

        randomDirection += transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, radius, NavMesh.AllAreas))
        {
            MoveTo(hit.position);
            return true;
        }

        return false;
    }
}
