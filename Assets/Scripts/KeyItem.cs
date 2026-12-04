using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public string keyName = "Chave1";
    private AudioController audioController;

    void Start()
    {
        audioController = Object.FindFirstObjectByType<AudioController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerKeys>().CollectKey(keyName);
            if (audioController != null)
                audioController.TocarEfeito(AudioController.SOM_CHAVE);
            Efeitos.Coleta(transform.position);
            Destroy(gameObject);
        }
    }
}