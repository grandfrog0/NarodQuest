using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryData : IEnumerable<ItemCountPair>
{
    public List<ItemCountPair> Items = new();
    public int SelectedIndex = -1;
    public ItemCountPair Selected => (SelectedIndex >= 0 && SelectedIndex < Items.Count) ? Items[SelectedIndex] : null;
    public Item SelectedItem => Selected?.Item;

    public InventorySerializable CreateSerializable()
    {
        return new InventorySerializable
        {
            Items = Items.Select(x => new InventorySerializable.ItemPairSerializable { Name = x.Item.Name, Count = x.Count }).ToList(),
            SelectedIndex = SelectedIndex
        };
    }

    public void ApplySerializable(Func<string, Item> convertItem, InventorySerializable serializable)
    {
        Items = new();

        foreach (var itemPair in serializable.Items)
        {
            Items.Add(new ItemCountPair(convertItem(itemPair.Name), itemPair.Count));
        }

        SelectedIndex = serializable.SelectedIndex;
    }

    public IEnumerator<ItemCountPair> GetEnumerator() => Items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
