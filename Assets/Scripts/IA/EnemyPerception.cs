using UnityEngine;

// percepcao do inimigo: distancia, angulo de visao e raycast contra obstaculos
// roda em intervalo (checkInterval) e nao a cada frame, para poupar processamento
public class EnemyPerception : MonoBehaviour
{
    [Header("Visao")]
    public float viewDistance = 12f;
    [Range(10f, 360f)] public float viewAngle = 110f;
    public float eyeHeight = 1.6f;

    [Header("Audicao")]
    // dentro desse raio o inimigo percebe o player mesmo sem ver
    public float hearRadius = 3f;

    [Header("Deteccao")]
    public float checkInterval = 0.15f;
    // layers que podem bloquear a visao (paredes, mesas...); o player e outros inimigos sao tratados a parte
    public LayerMask obstacleMask = ~0;

    public Transform Target { get; private set; }
    public bool CanSeeTarget { get; private set; }
    public Vector3 LastKnownPosition { get; private set; }

    private float nextCheck;
    private static readonly RaycastHit[] hits = new RaycastHit[16];

    void Start()
    {
        FindTarget();
    }

    void Update()
    {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;

        if (Target == null)
        {
            FindTarget();
            if (Target == null)
            {
                CanSeeTarget = false;
                return;
            }
        }

        CanSeeTarget = Evaluate();
        if (CanSeeTarget) LastKnownPosition = Target.position;
    }

    // chamado quando o inimigo leva dano: ele passa a saber onde o player esta
    public void Alert()
    {
        if (Target != null) LastKnownPosition = Target.position;
    }

    void FindTarget()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null) Target = player.transform;
    }

    bool Evaluate()
    {
        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 toTarget = Target.position - eye;
        float distance = toTarget.magnitude;

        if (distance > viewDistance) return false;

        Vector3 flat = Target.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= hearRadius) return true;

        if (Vector3.Angle(transform.forward, flat) > viewAngle * 0.5f) return false;

        return HasLineOfSight(eye, toTarget.normalized, distance);
    }

    bool HasLineOfSight(Vector3 origin, Vector3 direction, float distance)
    {
        int count = Physics.RaycastNonAlloc(origin, direction, hits, distance, obstacleMask, QueryTriggerInteraction.Ignore);

        float nearest = float.MaxValue;
        bool playerIsNearest = false;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.transform.IsChildOf(transform)) continue;                          // o proprio corpo
            if (hit.collider.GetComponentInParent<EnemyBrain>() != null) continue;     // outros inimigos nao bloqueiam
            if (hit.distance >= nearest) continue;

            nearest = hit.distance;
            playerIsNearest = hit.collider.GetComponentInParent<PlayerHealth>() != null;
        }
        return playerIsNearest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearRadius);
        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
    }
}
