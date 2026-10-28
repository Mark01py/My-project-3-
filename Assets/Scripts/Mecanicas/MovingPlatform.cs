using System.Collections.Generic;
using UnityEngine;

// plataforma que vai e volta entre dois pontos e leva junto quem estiver em cima
[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    // deslocamento em relacao a posicao inicial (espaco do mundo)
    public Vector3 offset = new Vector3(0f, 0f, 6f);
    public float speed = 2f;
    public float waitTime = 1f;

    private Rigidbody body;
    private Vector3 start;
    private Vector3 end;
    private Vector3 target;
    private float waitUntil;
    private readonly HashSet<Transform> riders = new HashSet<Transform>();

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        start = transform.position;
        end = start + offset;
        target = end;
    }

    void FixedUpdate()
    {
        if (Time.time < waitUntil) return;

        Vector3 next = Vector3.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        Vector3 delta = next - body.position;
        body.MovePosition(next);

        foreach (var rider in riders)
            if (rider != null) rider.position += delta;

        if ((target - next).sqrMagnitude < 0.0001f)
        {
            target = target == end ? start : end;
            waitUntil = Time.time + waitTime;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // so conta quem esta em cima da plataforma
        if (collision.GetContact(0).normal.y > -0.5f) return;
        var player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player != null) riders.Add(player.transform);
    }

    void OnCollisionExit(Collision collision)
    {
        var player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player != null) riders.Remove(player.transform);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 a = Application.isPlaying ? start : transform.position;
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(a, a + offset);
        Gizmos.DrawWireCube(a + offset, transform.localScale);
    }
}
