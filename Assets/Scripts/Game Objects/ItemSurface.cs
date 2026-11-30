using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class ItemSurface : MonoBehaviour
{
    [SerializeField] private Transform _itemsParent;
    [SerializeField] private List<GameObject> _startItems;
    private List<IItem> _items = new();

    private void Start()
    {
        foreach (GameObject item in _startItems)
        {
            Place(item.GetComponent<IItem>());
        }
    }

    public void Place(IItem item)
    {
        item.SetParent(_itemsParent);
        _items.Add(item);
    }

    public void Bring(IItem item)
    {
        _items.Remove(item);
    }
}
