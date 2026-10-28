using UnityEngine;
using System.Collections.Generic;

// guarda as chaves coletadas pelo player
public class PlayerKeys : MonoBehaviour
{
    // lista de chaves que o player possui
    private List<string> keys = new List<string>();

    // coleta uma chave
    public void CollectKey(string keyName)
    {
        // evita pegar chave repetida
        if (!keys.Contains(keyName))
        {
            keys.Add(keyName);
            GameEvents.RaiseItemCollected(keyName);
        }
    }

    // verifica se o player tem uma chave
    public bool HasKey(string keyName)
    {
        return keys.Contains(keyName);
    }
}