using UnityEngine;

// controla porta que abre apenas com a chave certa.
// A porta tambem tem um OcclusionPortal: fechada, ela bloqueia a visibilidade da sala de tras (a camera nao desenha
// o que esta atras dela); ao abrir, o portal abre e a sala volta a ser desenhada.
public class KeyDoor : MonoBehaviour
{
    // nome/id da chave necessária para abrir esta porta
    public string requiredKey = "Chave1";

    private OcclusionPortal portal;
    private bool aberta;

    void Awake()
    {
        portal = GetComponent<OcclusionPortal>();
        if (portal != null) portal.open = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (aberta) return;

        // verifica se quem encostou foi o player
        if (collision.gameObject.CompareTag("Player"))
        {
            // pega o script de chaves do player
            PlayerKeys playerKeys = collision.gameObject.GetComponent<PlayerKeys>();

            // se o player tem a chave certa
            if (playerKeys != null && playerKeys.HasKey(requiredKey))
                Abrir();
        }
    }

    public void Abrir()
    {
        aberta = true;
        if (portal == null) { Destroy(gameObject); return; }

        // abre o portal de oclusao e some com a porta (visual e colisao); o objeto fica para manter o portal
        portal.open = true;
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
    }
}
