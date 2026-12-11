using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>();

    public event Action<string, int> ItemAdded;

    public void AddItem(string itemId, int amount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0) return;

        if (items.ContainsKey(itemId))
        {
            items[itemId] += amount;
        }
        else
        {
            items[itemId] = amount;
        }

        Debug.Log($"[Inventory] T-zad '{itemId}' (Total: {items[itemId]})");
        ItemAdded?.Invoke(itemId, items[itemId]);
    }

    public bool HasItem(string itemId, int minCount = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return false;
        return items.TryGetValue(itemId, out int count) && count >= minCount;
    }

    public int GetCount(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId)) return 0;
        return items.TryGetValue(itemId, out int count) ? count : 0;
    }
}