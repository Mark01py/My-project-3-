using UnityEngine;
using UnityEngine.InputSystem;

// Demonstracao do Occlusion Portal na cena OclusaoDemo: a tecla E abre/fecha a porta (portal.open acompanha).
// Fechado, o portal oculta a sala de tras (nao e desenhada); aberto, a sala volta a ser desenhada.
[RequireComponent(typeof(OcclusionPortal))]
public class PortaDemo : MonoBehaviour
{
    public bool aberta;
    private OcclusionPortal portal;
    private Renderer[] visuais;

    void Awake() { portal = GetComponent<OcclusionPortal>(); visuais = GetComponentsInChildren<Renderer>(); Aplicar(); }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Alternar();
    }

    public void Alternar() { aberta = !aberta; Aplicar(); }

    void Aplicar()
    {
        if (portal == null) portal = GetComponent<OcclusionPortal>();
        if (visuais == null) visuais = GetComponentsInChildren<Renderer>();
        portal.open = aberta;
        foreach (var r in visuais) r.enabled = !aberta;
    }
}
