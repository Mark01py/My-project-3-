using UnityEngine;
using System.Collections;

// controla a essência no mapa
public class EssencePickup : MonoBehaviour
{
    [Header("Tipo da Essência")]
    public EssenceType essenceType;

    [Header("Respawn")]
    public float respawnTime = 15f;

    // objeto visual da essência
    private Renderer[] renderers;

    // collider usado para coletar
    private Collider essenceCollider;

    void Start()
    {
        // pega todos os Renderers deste objeto e dos filhos
        renderers = GetComponentsInChildren<Renderer>();

        // pega o Collider deste objeto
        essenceCollider = GetComponent<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        // só coleta se for o Player
        if (!other.CompareTag("Player")) return;

        // pega o controlador de essência do Player
        PlayerEssenceController controller =
            other.GetComponent<PlayerEssenceController>();

        if (controller == null) return;

        // tenta coletar
        bool collected = controller.CollectEssence(essenceType);

        // se coletou, some e reaparece depois
        if (collected)
        {
            Efeitos.Coleta(transform.position);
            StartCoroutine(RespawnEssence());
        }
    }

    IEnumerator RespawnEssence()
    {
        // esconde todos os visuais
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }

        // desliga o collider
        essenceCollider.enabled = false;

        // espera o tempo de respawn
        yield return new WaitForSeconds(respawnTime);

        // mostra todos os visuais de novo
        foreach (Renderer r in renderers)
        {
            r.enabled = true;
        }

        // liga o collider
        essenceCollider.enabled = true;
    }
}