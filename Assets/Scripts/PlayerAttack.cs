using UnityEngine;
using UnityEngine.InputSystem;

// controla o ataque do player (compatível com o novo Input System).
// O clique dispara a animação; o golpe (som e dano da garrafa) acontece no Animation Event do clipe,
// no instante em que a garrafa chega ao ponto mais avançado (SkatistaAnimationEvents -> OnAttackHit).
public class PlayerAttack : MonoBehaviour
{
    // tempo entre um ataque e outro
    public float cooldown = 2f;

    // se o Animation Event nao chegar nesse tempo, o golpe acontece mesmo assim
    public float eventTimeout = 0.8f;

    // contador interno do cooldown
    private float timer = 0f;

    // controla se pode atacar
    private bool canAttack = true;

    // referência da garrafa
    public Garrafa garrafa;

    // animator do skatista (parâmetro Attack)
    private Animator animator;

    private bool swingPending;
    private float swingTimeout;

    void Start()
    {
        foreach (var a in GetComponentsInChildren<Animator>())
            if (a.isHuman) { animator = a; break; }

        // se não arrastar a garrafa no Inspector,
        // tenta procurar automaticamente nos filhos do Player
        if (garrafa == null)
        {
            garrafa = GetComponentInChildren<Garrafa>();
        }
    }

    void Update()
    {
        // se não pode atacar, conta o tempo
        if (!canAttack)
        {
            timer += Time.deltaTime;

            // quando passa o cooldown, libera ataque
            if (timer >= cooldown)
            {
                canAttack = true;
                timer = 0f;
            }
        }

        // seguranca: o golpe sai mesmo se o Animation Event nao for entregue
        if (swingPending && Time.time >= swingTimeout)
            OnAttackHit();

        // se apertar o botão esquerdo do mouse e puder atacar (usa o novo Input System)
        bool attackPressed = false;

        if (Mouse.current != null)
        {
            attackPressed = Mouse.current.leftButton.wasPressedThisFrame;
        }

        if (attackPressed && canAttack)
        {
            // bloqueia novo ataque
            canAttack = false;

            // golpe e barulho alto
            var noise = GetComponent<PlayerNoise>();
            if (noise != null) noise.MakeNoise(noise.attackNoise);

            if (animator != null)
            {
                // a animação começa agora; o golpe acontece no evento
                animator.SetTrigger("Attack");
                swingPending = true;
                swingTimeout = Time.time + eventTimeout;
            }
            else
            {
                OnAttackHit();
            }
        }
    }

    // chamado pelo Animation Event do clipe de ataque
    public void OnAttackHit()
    {
        swingPending = false;
        if (garrafa != null) garrafa.Attack();
    }
}
