using UnityEngine;
using UnityEngine.UI;

// feedback visual de dano: a tela pisca em vermelho quando o player leva dano (reage ao evento do GameEvents)
[RequireComponent(typeof(Image))]
public class DamageFlash : MonoBehaviour
{
    public float maxAlpha = 0.35f;
    public float fadeSpeed = 2.5f;

    private Image image;
    private float alpha;

    void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false;
        Apply(0f);
    }

    void OnEnable() { GameEvents.PlayerDamaged += OnDamaged; }
    void OnDisable() { GameEvents.PlayerDamaged -= OnDamaged; }

    void OnDamaged(float damage)
    {
        alpha = maxAlpha;
        Apply(alpha);
    }

    // so faz algo enquanto o flash esta visivel
    void Update()
    {
        if (alpha <= 0f) return;
        alpha = Mathf.Max(0f, alpha - fadeSpeed * Time.unscaledDeltaTime * maxAlpha);
        Apply(alpha);
    }

    void Apply(float a)
    {
        var c = image.color;
        c.a = a;
        image.color = c;
    }
}
