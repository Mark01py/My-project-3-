using System;
using System.Collections.Generic;
using UnityEngine;

// inventario simples: conta itens por id e avisa quando muda
public class PlayerInventory : MonoBehaviour
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>();

    public event Action Changed;

    void OnEnable()
    {
        GameEvents.ItemCollected += OnItemCollected;
    }

    void OnDisable()
    {
        GameEvents.ItemCollected -= OnItemCollected;
    }

    // itens coletados por outros sistemas (ex.: chaves) entram no inventario pelo evento
    void OnItemCollected(string id)
    {
        Add(id, 1);
    }

    public void Add(string id, int amount = 1, int maxStack = 99)
    {
        items.TryGetValue(id, out int current);
        items[id] = Mathf.Min(current + amount, maxStack);
        Changed?.Invoke();
    }

    public void Add(ItemData item, int amount = 1)
    {
        Add(item.id, amount, item.stackable ? item.maxStack : 1);
    }

    public bool Remove(string id, int amount = 1)
    {
        if (Count(id) < amount) return false;
        items[id] -= amount;
        if (items[id] <= 0) items.Remove(id);
        Changed?.Invoke();
        return true;
    }

    public int Count(string id)
    {
        return items.TryGetValue(id, out int value) ? value : 0;
    }

    public bool Has(string id)
    {
        return Count(id) > 0;
    }
}
