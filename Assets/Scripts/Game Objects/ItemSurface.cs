using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ItemSurface : MonoBehaviour, IDescriptable
{
    [SerializeField] private Transform _itemsParent;
    [SerializeField] private List<GameObject> _startItems;
    private List<IPlaceableItem> _items = new();

    private ObjectRegistrator _objectRegistrator;

    [Inject]
    private void Construct(ObjectRegistrator objectRegistrator)
    {
        _objectRegistrator = objectRegistrator;
    }

    private void Start()
    {
        foreach (GameObject item in _startItems)
        {
            Place(item.GetComponent<IPlaceableItem>());
        }
    }

    public bool Place(IPlaceableItem item)
    {
        if (_items.Contains(item))
        {
            return false;
        }

        item.SetSurface(this, _itemsParent);
        _items.Add(item);
        return true;
    }

    public bool Bring(IPlaceableItem item)
    {
        item.ResetSurface();
        return _items.Remove(item);
    }

    public List<string> GetTags()
    {
        return _items.Select(x => x.Id.ToString()).ToList();
    }

    public void ApplyTags(List<string> tags)
    {
        foreach (string tag in tags)
        {
            if (!int.TryParse(tag, out int itemId))
            {
                Debug.LogError("Wrong item id format.", this);
                continue;
            }

            IPlaceableItem item = _objectRegistrator.Get(itemId)?.GetComponent<IPlaceableItem>();

            if (item == null)
            {
                Debug.LogError("Item cannot be null.", this);
                continue;
            }

            Place(item);
        }
    }
}
