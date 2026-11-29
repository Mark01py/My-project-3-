using UnityEngine;

// Sensor de visao do inimigo. CanSeePlayer combina distancia + angulo + Linecast:
//   - distancia: o player esta dentro do alcance de visao?
//   - angulo: esta dentro do campo de visao (frente do inimigo)?
//   - Linecast olho -> player: existe parede ou obstaculo no meio? (evita falso positivo)
// SphereDetectPlayer e RaycastDetectPlayer ficam disponiveis para experimentar os outros sensores da aula.
public class EnemySensor : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Vision")]
    public Transform eyePoint;
    public float viewDistance = 25f;
    [Range(0, 360)]
    public float viewAngle = 120f;

    [Header("Optional SphereCast")]
    public float sphereRadius = 0.35f;

    [Header("Layers")]
    // layers que BLOQUEIAM a visao (paredes, mesas...). Nao inclua Player nem Enemy.
    public LayerMask obstacleMask = ~0;

    [Header("Desempenho")]
    // a visao e consultada a cada checkInterval, nao a cada frame
    public float checkInterval = 0.15f;

    public Vector3 LastKnownPosition { get; private set; }

    private float nextCheck;
    private bool cachedResult;

    Vector3 EyePosition()
    {
        return eyePoint != null ? eyePoint.position : transform.position + Vector3.up;
    }

    public bool CanSeePlayer()
    {
        if (player == null)
            return false;

        if (Time.time < nextCheck)
            return cachedResult;
        nextCheck = Time.time + checkInterval;

        cachedResult = Evaluate();
        return cachedResult;
    }

    bool Evaluate()
    {
        Vector3 origin = EyePosition();
        Vector3 direction = player.position - origin;
        float distance = direction.magnitude;

        if (distance > viewDistance)
            return false;

        Vector3 flat = player.position - transform.position;
        flat.y = 0f;
        float angle = Vector3.Angle(transform.forward, flat);

        if (angle > viewAngle / 2f)
            return false;

        // Confirma se existe obstaculo entre o inimigo e o jogador.
        if (Physics.Linecast(origin, player.position, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        LastKnownPosition = player.position;
        return true;
    }

    public bool SphereDetectPlayer()
    {
        if (player == null)
            return false;

        if (Physics.SphereCast(EyePosition(), sphereRadius, transform.forward, out RaycastHit hit, viewDistance))
        {
            if (hit.transform.CompareTag("Player") || hit.transform.GetComponentInParent<PlayerHealth>() != null)
            {
                LastKnownPosition = player.position;
                return true;
            }
        }

        return false;
    }

    public bool RaycastDetectPlayer()
    {
        if (player == null)
            return false;

        if (Physics.Raycast(EyePosition(), transform.forward, out RaycastHit hit, viewDistance))
        {
            if (hit.transform.CompareTag("Player") || hit.transform.GetComponentInParent<PlayerHealth>() != null)
            {
                LastKnownPosition = player.position;
                return true;
            }
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * transform.forward;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
    }
}
