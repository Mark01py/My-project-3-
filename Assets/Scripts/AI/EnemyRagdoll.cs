using UnityEngine;

// Character Joint: ragdoll do zumbi. As partes do corpo (Rigidbody + Collider + CharacterJoint) ficam
// "desligadas" (cinematicas, colisor off) enquanto o zumbi esta vivo e o Animator manda nos ossos.
// Na morte o Animator e desligado e a fisica assume: o corpo cai e se dobra pelas articulacoes.
public class EnemyRagdoll : MonoBehaviour
{
    [Tooltip("Impulso aplicado no quadril na morte, na direcao oposta ao jogador")]
    public float deathImpulse = 6f;

    private Rigidbody[] parts;
    private Collider[] partColliders;
    private Animator animator;

    public bool HasParts => parts != null && parts.Length > 0;

    void Awake()
    {
        var root = GetComponent<Rigidbody>();
        var list = new System.Collections.Generic.List<Rigidbody>();
        foreach (var rb in GetComponentsInChildren<Rigidbody>(true))
            if (rb != root) list.Add(rb);
        parts = list.ToArray();

        partColliders = new Collider[parts.Length];
        for (int i = 0; i < parts.Length; i++) partColliders[i] = parts[i].GetComponent<Collider>();

        animator = GetComponentInChildren<Animator>(true);
        SetRagdoll(false);
    }

    void SetRagdoll(bool active)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].isKinematic = !active;
            if (partColliders[i] != null) partColliders[i].enabled = active;
        }
        if (animator != null) animator.enabled = !active;
    }

    public void Activate(Vector3 awayFrom)
    {
        // o corpo caido nao deve empurrar o jogador
        var player = GameObject.FindWithTag("Player");
        if (player != null)
            foreach (var playerCol in player.GetComponentsInChildren<Collider>())
                foreach (var c in partColliders)
                    if (c != null) Physics.IgnoreCollision(c, playerCol, true);

        SetRagdoll(true);

        Vector3 dir = transform.position - awayFrom;
        dir.y = 0.3f;
        if (parts.Length > 0)
            parts[0].AddForce(dir.normalized * deathImpulse, ForceMode.Impulse);
    }
}
