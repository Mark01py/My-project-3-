using UnityEngine;

// objeto destrutivel: ao zerar a vida quebra em fragmentos com fisica
public class Destructible : MonoBehaviour
{
    public float health = 10f;

    [Header("Fragmentos")]
    public int fragments = 8;
    public float fragmentSize = 0.25f;
    public float explosionForce = 4f;
    public float explosionRadius = 2f;
    public float fragmentLifetime = 3f;

    private bool broken;

    public void TakeDamage(float damage)
    {
        if (broken) return;
        health -= damage;
        if (health <= 0f) Break();
    }

    void Break()
    {
        broken = true;

        var rend = GetComponentInChildren<Renderer>();
        Material material = rend != null ? rend.sharedMaterial : null;
        Vector3 origin = rend != null ? rend.bounds.center : transform.position;
        Vector3 spread = rend != null ? rend.bounds.extents : Vector3.one * 0.5f;

        for (int i = 0; i < fragments; i++)
        {
            var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piece.transform.position = origin + new Vector3(
                Random.Range(-spread.x, spread.x),
                Random.Range(-spread.y, spread.y),
                Random.Range(-spread.z, spread.z));
            piece.transform.rotation = Random.rotation;
            piece.transform.localScale = Vector3.one * fragmentSize * Random.Range(0.6f, 1.2f);
            if (material != null) piece.GetComponent<Renderer>().sharedMaterial = material;

            var body = piece.AddComponent<Rigidbody>();
            body.AddExplosionForce(explosionForce, origin, explosionRadius, 0.3f, ForceMode.Impulse);
            Destroy(piece, fragmentLifetime);
        }

        Destroy(gameObject);
    }
}
