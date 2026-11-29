using UnityEngine;
using UnityEngine.InputSystem;

// controla o ataque do player (compatível com o novo Input System)
public class PlayerAttack : MonoBehaviour
{
    // tempo entre um ataque e outro
    public float cooldown = 2f;

    // contador interno do cooldown
    private float timer = 0f;

    // controla se pode atacar
    private bool canAttack = true;

    // referência da garrafa
    public Garrafa garrafa;

    // animator do skatista (parâmetro Attack)
    private Animator animator;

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

            // chama ataque da garrafa
            garrafa.Attack();

            // golpe e barulho alto
            var noise = GetComponent<PlayerNoise>();
            if (noise != null) noise.MakeNoise(noise.attackNoise);

            if (animator != null)
                animator.SetTrigger("Attack");
        }
    }
}