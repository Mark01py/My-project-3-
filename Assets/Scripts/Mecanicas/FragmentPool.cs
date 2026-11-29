using System.Collections.Generic;
using UnityEngine;

// Object Pooling: os fragmentos das caixas quebradas sao reaproveitados em vez de criados e destruidos
// a cada quebra (Instantiate/Destroy geram lixo de memoria e picos de Garbage Collector)
public class FragmentPool : MonoBehaviour
{
    private static FragmentPool instance;
    private readonly Queue<PooledFragment> free = new Queue<PooledFragment>();

    static FragmentPool Instance
    {
        get
        {
            if (instance == null) instance = new GameObject("FragmentPool").AddComponent<FragmentPool>();
            return instance;
        }
    }

    public static Rigidbody Rent(Material material, Vector3 position, Quaternion rotation, Vector3 scale, float lifetime)
    {
        return Instance.Take(material, position, rotation, scale, lifetime);
    }

    Rigidbody Take(Material material, Vector3 position, Quaternion rotation, Vector3 scale, float lifetime)
    {
        PooledFragment piece = free.Count > 0 ? free.Dequeue() : Create();
        var t = piece.transform;
        t.SetPositionAndRotation(position, rotation);
        t.localScale = scale;
        if (material != null) piece.Renderer.sharedMaterial = material;
        piece.ReturnAt = Time.time + lifetime;
        piece.gameObject.SetActive(true);
        piece.Body.linearVelocity = Vector3.zero;
        piece.Body.angularVelocity = Vector3.zero;
        return piece.Body;
    }

    PooledFragment Create()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.transform.SetParent(transform, false);
        var piece = go.AddComponent<PooledFragment>();
        piece.Pool = this;
        piece.Renderer = go.GetComponent<Renderer>();
        piece.Body = go.AddComponent<Rigidbody>();
        return piece;
    }

    public void Return(PooledFragment piece)
    {
        piece.gameObject.SetActive(false);
        free.Enqueue(piece);
    }
}

public class PooledFragment : MonoBehaviour
{
    [HideInInspector] public FragmentPool Pool;
    [HideInInspector] public Renderer Renderer;
    [HideInInspector] public Rigidbody Body;
    [HideInInspector] public float ReturnAt;

    // so roda enquanto o fragmento esta ativo
    void Update()
    {
        if (Time.time >= ReturnAt) Pool.Return(this);
    }
}
