using UnityEngine;

// Apoia os pes do modelo no piso visivel: o NavMesh desta cena fica ~0.4 abaixo do piso, entao a altura do agente
// nao serve de referencia. Depois que a animacao posiciona os ossos, mede o pe mais baixo e ajusta o modelo.
public class EnemyFootGrounding : MonoBehaviour
{
    public Animator animator;
    // distancia do osso do pe ate a sola (mundo)
    public float footOffset = 0.15f;

    private EnemyBrain brain;
    private readonly RaycastHit[] hits = new RaycastHit[8];
    private float cachedFloorY;
    private float nextCheck;

    void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void LateUpdate()
    {
        if ((brain != null && brain.IsDead) || animator == null || !animator.enabled || !animator.isHuman)
            return;

        Transform left = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
        Transform right = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        if (left == null || right == null) return;

        float lowest = Mathf.Min(left.position.y, right.position.y) - footOffset;
        float error = FloorY() - lowest;

        Transform model = animator.transform;
        Vector3 p = model.position;
        p.y += Mathf.Lerp(0f, error, 1f - Mathf.Exp(-15f * Time.deltaTime));
        model.position = p;
    }

    // raycast para baixo so a cada 0.1 s
    float FloorY()
    {
        if (Time.time < nextCheck) return cachedFloorY;
        nextCheck = Time.time + 0.1f;

        int count = Physics.RaycastNonAlloc(transform.position + Vector3.up * 3f, Vector3.down, hits, 12f, ~0, QueryTriggerInteraction.Ignore);
        float best = float.MaxValue;
        float y = transform.position.y;
        for (int i = 0; i < count; i++)
        {
            var h = hits[i];
            if (h.transform.IsChildOf(transform)) continue;
            if (h.collider.GetComponentInParent<EnemyBrain>() != null) continue;
            if (h.collider.GetComponentInParent<PlayerHealth>() != null) continue;
            if (h.distance < best) { best = h.distance; y = h.point.y; }
        }
        cachedFloorY = y;
        return y;
    }
}
