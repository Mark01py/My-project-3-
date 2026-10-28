using UnityEngine;

// porta presa por um HingeJoint: abre e fecha por motor, respeita os limites do joint
// e pode exigir uma chave do PlayerKeys
[RequireComponent(typeof(Rigidbody))]
public class HingeDoor : MonoBehaviour, IInteractable
{
    [Header("Trava")]
    // deixe vazio para uma porta sem chave
    public string requiredKey = "";

    [Header("Movimento")]
    public float openAngle = 95f;
    public float motorSpeed = 120f;
    public float motorForce = 400f;
    // 1 ou -1: para que lado a porta gira
    public int openDirection = 1;

    [Header("Dobradica (so usado se a porta nao tiver HingeJoint)")]
    public Vector3 hingeAnchor = new Vector3(-0.5f, 0f, 0f);
    public Vector3 hingeAxis = Vector3.up;

    private HingeJoint joint;
    private bool open;
    private bool unlocked;

    public string Prompt => open ? "Fechar porta" : (unlocked || string.IsNullOrEmpty(requiredKey) ? "Abrir porta" : "Porta trancada");

    void Awake()
    {
        var rb = GetComponent<Rigidbody>();
        rb.mass = 5f;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePosition;

        joint = GetComponent<HingeJoint>();
        if (joint == null)
        {
            joint = gameObject.AddComponent<HingeJoint>();
            joint.anchor = hingeAnchor;
            joint.axis = hingeAxis;
        }

        joint.useLimits = true;
        joint.limits = new JointLimits
        {
            min = openDirection > 0 ? 0f : -openAngle,
            max = openDirection > 0 ? openAngle : 0f,
        };
        joint.useMotor = true;
        SetMotor(false);
        unlocked = string.IsNullOrEmpty(requiredKey);
    }

    public bool CanInteract(GameObject interactor) => true;

    public void Interact(GameObject interactor)
    {
        if (!unlocked)
        {
            var keys = interactor.GetComponent<PlayerKeys>();
            if (keys == null || !keys.HasKey(requiredKey))
            {
                Debug.Log("A porta precisa da chave: " + requiredKey);
                return;
            }
            unlocked = true;
        }

        open = !open;
        SetMotor(open);
    }

    void SetMotor(bool abrir)
    {
        var motor = joint.motor;
        motor.force = motorForce;
        motor.freeSpin = false;
        motor.targetVelocity = (abrir ? 1f : -1f) * motorSpeed * openDirection;
        joint.motor = motor;
    }
}
