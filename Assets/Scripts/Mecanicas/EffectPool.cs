using System.Collections.Generic;
using UnityEngine;

// Object Pooling de efeitos de particulas: o efeito e criado uma vez e reaproveitado a cada uso,
// em vez de Instantiate/Destroy a cada golpe (menos alocacao de memoria e menos Garbage Collector).
public class EffectPool : MonoBehaviour
{
    private static EffectPool instance;
    private readonly Dictionary<GameObject, Queue<PooledEffect>> free = new Dictionary<GameObject, Queue<PooledEffect>>();

    static EffectPool Instance
    {
        get
        {
            if (instance == null) instance = new GameObject("EffectPool").AddComponent<EffectPool>();
            return instance;
        }
    }

    public static void Play(GameObject prefab, Vector3 position, float scale = 1f)
    {
        if (prefab == null) return;
        Instance.Take(prefab, position, scale);
    }

    void Take(GameObject prefab, Vector3 position, float scale)
    {
        if (!free.TryGetValue(prefab, out var fila)) free[prefab] = fila = new Queue<PooledEffect>();

        PooledEffect effect = null;
        while (fila.Count > 0 && effect == null) effect = fila.Dequeue();

        if (effect == null)
        {
            var go = Instantiate(prefab, transform);
            effect = go.AddComponent<PooledEffect>();
            effect.Prefab = prefab;
            effect.Pool = this;
            effect.Particles = go.GetComponentsInChildren<ParticleSystem>();
        }

        effect.transform.SetPositionAndRotation(position, Quaternion.identity);
        effect.transform.localScale = Vector3.one * scale;
        effect.gameObject.SetActive(true);
        foreach (var ps in effect.Particles) { ps.Clear(true); ps.Play(true); }
    }

    public void Return(PooledEffect effect)
    {
        effect.gameObject.SetActive(false);
        free[effect.Prefab].Enqueue(effect);
    }
}

public class PooledEffect : MonoBehaviour
{
    [HideInInspector] public GameObject Prefab;
    [HideInInspector] public EffectPool Pool;
    [HideInInspector] public ParticleSystem[] Particles;

    // so roda enquanto o efeito esta ativo; devolve ao pool quando as particulas terminam
    void Update()
    {
        foreach (var ps in Particles) if (ps.IsAlive(true)) return;
        Pool.Return(this);
    }
}

// atalhos para os efeitos do jogo (prefabs em Assets/Resources/Efeitos), carregados uma vez
public static class Efeitos
{
    private static GameObject impacto, coleta;

    public static void Impacto(Vector3 posicao, float escala = 1f)
    {
        if (impacto == null) impacto = Resources.Load<GameObject>("Efeitos/Impacto");
        EffectPool.Play(impacto, posicao, escala);
    }

    public static void Coleta(Vector3 posicao)
    {
        if (coleta == null) coleta = Resources.Load<GameObject>("Efeitos/Coleta");
        EffectPool.Play(coleta, posicao);
    }
}
