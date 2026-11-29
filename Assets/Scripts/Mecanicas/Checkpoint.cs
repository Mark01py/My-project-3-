using UnityEngine;

// ao encostar, define onde o player renasce (PlayerHealth.respawnPoint)
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    // ponto de renascimento; se vazio, usa este proprio objeto
    public Transform spawnPoint;
    public Color activeColor = Color.green;

    private bool active;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (active) return;

        var health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        active = true;
        health.respawnPoint = spawnPoint != null ? spawnPoint : transform;
        GameEvents.RaiseCheckpointReached(health.respawnPoint);

        var rend = GetComponentInChildren<Renderer>();
        if (rend != null) rend.material.color = activeColor;
        Debug.Log("Checkpoint ativado: " + name);
    }
}
