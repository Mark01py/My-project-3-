using UnityEngine;

// Spring Joint: plataforma presa por uma mola a um ponto do mundo.
//  - spring: rigidez da mola (quanto maior, menos a plataforma afunda com o peso);
//  - damper: amortecimento (quanto maior, menos ela oscila);
//  - min/max distance: folga permitida antes da mola esticar.
// Ao pisar, o peso do jogador comprime a mola e a plataforma oscila; o pulo extra vem do impulso abaixo.
[RequireComponent(typeof(Rigidbody))]
public class SpringPlatform : MonoBehaviour
{
    public float spring = 180f;
    public float damper = 6f;
    public float landingImpulse = 6f;

    private Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        // so oscila na vertical
        body.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;

        var joint = GetComponent<SpringJoint>();
        if (joint == null) joint = gameObject.AddComponent<SpringJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = transform.position; // ponto fixo no mundo, onde a plataforma nasce
        joint.spring = spring;
        joint.damper = damper;
        joint.minDistance = 0f;
        joint.maxDistance = 0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        // so conta quem pousa por cima
        if (collision.GetContact(0).normal.y > -0.5f) return;
        if (collision.collider.GetComponentInParent<PlayerHealth>() == null) return;
        body.AddForce(Vector3.down * landingImpulse, ForceMode.Impulse);
    }
}
