using UnityEngine;

// Fixed Joint: barreira de blocos presos uns aos outros e ao mundo.
// Cada FixedJoint tem breakForce/breakTorque: quando um golpe aplica forca maior que isso,
// o joint se rompe e o bloco solta. A barreira so abre se o jogador bater com forca suficiente.
public class BreakableBarrier : MonoBehaviour
{
    [Header("Golpe")]
    public float hitForce = 12f;
    public float hitRadius = 1.6f;

    public int BrokenParts { get; private set; }
    public int TotalParts { get; private set; }

    private readonly Collider[] buffer = new Collider[16];

    void Awake()
    {
        foreach (var joint in GetComponentsInChildren<FixedJoint>())
        {
            TotalParts++;
            joint.gameObject.AddComponent<JointBreakNotifier>().barrier = this;
        }
    }

    // chamado pela garrafa: empurra os blocos perto do ponto do golpe (OverlapSphere + impulso)
    public void Hit(Vector3 point)
    {
        int count = Physics.OverlapSphereNonAlloc(point, hitRadius, buffer);
        for (int i = 0; i < count; i++)
        {
            var body = buffer[i].attachedRigidbody;
            if (body == null || !body.transform.IsChildOf(transform)) continue;
            body.AddExplosionForce(hitForce, point, hitRadius, 0.2f, ForceMode.Impulse);
        }
    }

    public void OnPartBroken()
    {
        BrokenParts++;
        Debug.Log("Barreira: " + BrokenParts + "/" + TotalParts + " juntas rompidas");
    }
}

// avisa a barreira quando o FixedJoint deste bloco quebra (OnJointBreak so chega no objeto do joint)
public class JointBreakNotifier : MonoBehaviour
{
    [HideInInspector] public BreakableBarrier barrier;

    void OnJointBreak(float breakForce)
    {
        if (barrier != null) barrier.OnPartBroken();
    }
}
