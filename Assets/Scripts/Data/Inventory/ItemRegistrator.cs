using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Items", menuName = "SO/Inventory/ItemRegistrator")]
public class ItemRegistrator : ScriptableObject
{
    [SerializeField] private List<Item> _items;
    private Dictionary<string, Item> _itemPairs;

    public void Initialize()
    {
        _itemPairs = new();
        foreach (Item item in _items)
        {
            _itemPairs[item.Name] = item;
        }

        foreach (Item item in _items)
        {
            item.Initialize();
        }
    }

    public Item GetByName(string name)
    {
        if (!string.IsNullOrWhiteSpace(name) && _itemPairs.TryGetValue(name, out Item value))
        {
            return value;
        }

        Debug.LogError($"Предмет не зарегистрирован: {name}", this);
        return null;
    }
}
