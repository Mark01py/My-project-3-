using UnityEngine;

// Arma do jogador. O golpe e resolvido no instante do Animation Event do ataque (PlayerAttack.OnAttackHit):
// uma OverlapSphere na frente do jogador encontra tudo que a garrafa alcanca (inimigos, caixas, barreiras).
// Isso e mais confiavel do que depender do colisor da garrafa tocar o inimigo, e deixa o alcance ajustavel.
public class Garrafa : MonoBehaviour
{
    public float damage = 2f;

    [Header("Alcance do golpe (hitbox)")]
    // distancia do centro da esfera a frente do jogador e raio dela
    public float reachForward = 1.1f;
    public float reachRadius = 1.9f;
    // maximo de alvos atingidos por golpe
    public int maxTargets = 3;

    private Animator animator;
    private AudioController audioController;
    private readonly Collider[] buffer = new Collider[24];

    // estatisticas para testes
    public static int Golpes, Acertos;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioController = FindFirstObjectByType<AudioController>();
    }

    // chamado no momento do golpe (Animation Event do ataque do Skatista)
    public void Attack()
    {
        // a animacao de ataque agora vem do Animator do Skatista; a da garrafa so toca se existir
        if (animator != null && animator.enabled && animator.runtimeAnimatorController != null)
            animator.Play("Ataque");
        if (audioController != null)
            audioController.TocarEfeito(AudioController.SOM_ESTOCADA);

        Golpes++;
        Transform dono = GetComponentInParent<PlayerHealth>() != null ? GetComponentInParent<PlayerHealth>().transform : transform;
        Vector3 frente = dono.forward; frente.y = 0f; frente.Normalize();
        Vector3 centro = dono.position + frente * reachForward;

        int n = Physics.OverlapSphereNonAlloc(centro, reachRadius, buffer, ~0, QueryTriggerInteraction.Ignore);
        int atingidos = 0;
        var jaAtingidos = new System.Collections.Generic.HashSet<Object>();

        for (int i = 0; i < n && atingidos < maxTargets; i++)
        {
            var col = buffer[i];
            if (col.transform.IsChildOf(dono)) continue; // o proprio jogador

            // so o que esta a frente (meio plano)
            Vector3 paraAlvo = col.bounds.center - dono.position; paraAlvo.y = 0f;
            if (paraAlvo.sqrMagnitude > 0.01f && Vector3.Dot(frente, paraAlvo.normalized) < 0f) continue;

            // barreira de Fixed Joints: o golpe empurra os blocos e pode romper as juntas
            BreakableBarrier barrier = col.GetComponentInParent<BreakableBarrier>();
            if (barrier != null)
            {
                if (jaAtingidos.Add(barrier)) { barrier.Hit(centro); atingidos++; }
                continue;
            }

            Destructible destructible = col.GetComponentInParent<Destructible>();
            if (destructible != null)
            {
                if (jaAtingidos.Add(destructible)) { destructible.TakeDamage(damage); atingidos++; }
                continue;
            }

            EnemyStatus enemy = col.GetComponentInParent<EnemyStatus>();
            if (enemy != null && jaAtingidos.Add(enemy))
            {
                enemy.GetHit(damage);
                Acertos++;
                atingidos++;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        var dono = GetComponentInParent<PlayerHealth>();
        if (dono == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(dono.transform.position + dono.transform.forward * reachForward, reachRadius);
    }
}
