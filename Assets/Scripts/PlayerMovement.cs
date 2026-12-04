using UnityEngine;
using UnityEngine.InputSystem;

// Movimento por fisica: a entrada e lida em Update (a cada frame) e o movimento e aplicado ao Rigidbody
// em FixedUpdate (no ciclo da fisica). Mover o Transform de um objeto com Rigidbody "teleporta" o corpo,
// ignora colisoes e brigava com a simulacao (o player era empurrado/arrastado); com velocidade no Rigidbody
// o player colide com paredes e empurra caixas normalmente.
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;

    [Header("Passos")]
    public float stepInterval = 0.5f;
    private float stepTimer = 0f;
    private AudioController audioController;
    private Animator animator;
    private PlayerNoise noise;
    private Rigidbody body;

    // direcao lida em Update e consumida em FixedUpdate
    private Vector3 inputDirection;

    // para testes automatizados (sem teclado): se diferente de zero, substitui a leitura do teclado
    [HideInInspector] public Vector3 inputOverride;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate; // movimento suave com a camera seguindo
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        audioController = Object.FindFirstObjectByType<AudioController>();
        noise = GetComponent<PlayerNoise>();
        // o animator do Skatista e o humanoide; garrafa e vape tambem tem Animator proprio
        foreach (var a in GetComponentsInChildren<Animator>())
            if (a.isHuman) { animator = a; break; }
    }

    // Update: entrada, animacao e passos (nada de fisica aqui)
    void Update()
    {
        inputDirection = ReadInput();
        bool moving = inputDirection != Vector3.zero;

        if (animator != null)
        {
            animator.SetBool("IsMoving", moving);
            // Blend Tree 1D de locomocao: 0 = Idle, 1 = Walk, com transicao suave (dampTime 0.1 s)
            animator.SetFloat("Speed", moving ? 1f : 0f, 0.1f, Time.deltaTime);

            // Blend Tree 2D: velocidade relativa ao corpo (X = lateral, Y = frente), de -1 a 1
            Vector3 local = transform.InverseTransformDirection(inputDirection);
            animator.SetFloat("MoveX", local.x, 0.1f, Time.deltaTime);
            animator.SetFloat("MoveY", local.z, 0.1f, Time.deltaTime);
        }

        // Controle de passos
        if (moving)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                stepTimer = 0f;
                if (audioController != null)
                    audioController.TocarEfeito(AudioController.SOM_PASSOS);

                // passos fazem pouco barulho: zumbis muito perto podem ouvir
                if (noise != null) noise.MakeNoise(noise.stepNoise);
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    // FixedUpdate: a fisica. A velocidade horizontal vem da entrada; a vertical continua sendo da gravidade.
    void FixedUpdate()
    {
        Vector3 velocity = inputDirection * moveSpeed;
        velocity.y = body.linearVelocity.y;
        body.linearVelocity = velocity;

        if (inputDirection != Vector3.zero)
        {
            Quaternion target = Quaternion.LookRotation(inputDirection);
            body.MoveRotation(Quaternion.Slerp(body.rotation, target, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    Vector3 ReadInput()
    {
        if (inputOverride != Vector3.zero) return inputOverride.normalized;

        Vector3 dir = Vector3.zero;
        var kb = Keyboard.current;
        if (kb == null) return dir;

        if (kb.wKey.isPressed) dir += Vector3.right;
        if (kb.sKey.isPressed) dir += Vector3.left;
        if (kb.aKey.isPressed) dir += Vector3.forward;
        if (kb.dKey.isPressed) dir += Vector3.back;
        return dir.normalized;
    }
}
