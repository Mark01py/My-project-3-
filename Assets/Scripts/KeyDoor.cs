using UnityEngine;

// controla porta que abre apenas com a chave certa
public class KeyDoor : MonoBehaviour
{
    // nome/id da chave necessária para abrir esta porta
    public string requiredKey = "Chave1";

    private void OnCollisionEnter(Collision collision)
    {
        // verifica se quem encostou foi o player
        if (collision.gameObject.CompareTag("Player"))
        {
            // pega o script de chaves do player
            PlayerKeys playerKeys = collision.gameObject.GetComponent<PlayerKeys>();

            // se o player tem a chave certa
            if (playerKeys != null && playerKeys.HasKey(requiredKey))
            {
                // destrói a porta
                Destroy(gameObject);
            }
        }
    }
}