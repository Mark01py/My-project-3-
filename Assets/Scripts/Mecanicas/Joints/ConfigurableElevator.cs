using UnityEngine;

// Configurable Joint: elevador fisico que so se move na vertical.
//  - Motion (X/Z = Locked, Y = Limited): trava dois eixos e permite curso limitado no outro;
//  - Linear Limit: tamanho do curso (distancia maxima a partir do ponto de ancoragem);
//  - Linear Drive (Position Spring/Damper): "motor" em forma de mola que leva a plataforma ate a Target Position;
//  - Angular Motion (Locked): impede a plataforma de girar ou inclinar.
// Um Hinge ou Fixed Joint nao faria isso: um prende tudo, o outro so gira.
[RequireComponent(typeof(Rigidbody))]
public class ConfigurableElevator : MonoBehaviour, IInteractable
{
    public float travel = 4f;
    public float driveSpring = 800f;
    public float driveDamper = 120f;

    private ConfigurableJoint joint;
    private bool up;

    public string Prompt => up ? "Descer elevador" : "Subir elevador";

    void Awake()
    {
        var body = GetComponent<Rigidbody>();
        body.mass = 20f;

        joint = GetComponent<ConfigurableJoint>();
        if (joint == null) joint = gameObject.AddComponent<ConfigurableJoint>();

        // o ponto de ancoragem fica no meio do curso; a plataforma nasce embaixo (anchor - travel/2)
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = transform.position + Vector3.up * (travel * 0.5f);

        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Limited;
        joint.angularXMotion = ConfigurableJointMotion.Locked;
        joint.angularYMotion = ConfigurableJointMotion.Locked;
        joint.angularZMotion = ConfigurableJointMotion.Locked;

        joint.linearLimit = new SoftJointLimit { limit = travel * 0.5f };

        joint.yDrive = new JointDrive
        {
            positionSpring = driveSpring,
            positionDamper = driveDamper,
            maximumForce = 100000f,
        };

        MoveTo(false);
    }

    public bool CanInteract(GameObject interactor) => true;

    public void Interact(GameObject interactor)
    {
        up = !up;
        MoveTo(up);
    }

    void MoveTo(bool goUp)
    {
        // targetPosition esta no espaco do joint: -travel/2 = embaixo, +travel/2 = em cima
        joint.targetPosition = new Vector3(0f, goUp ? travel * 0.5f : -travel * 0.5f, 0f);
    }
}
