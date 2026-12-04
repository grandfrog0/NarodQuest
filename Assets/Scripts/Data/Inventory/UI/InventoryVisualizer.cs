using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InventoryVisualizer : MonoBehaviour
{
    [SerializeField] private GameObject _viewPanel;
    [SerializeField] private RectTransform _itemsParent;
    [SerializeField] private ItemView _itemViewPrefab;
    [SerializeField] private RectTransform _selectionMark;
    [SerializeField] private SpriteRenderer _selectedRenderer;
    private InventoryManager _inventoryManager;
    private BringableObjectController _bringableController;
    private List<ItemView> _itemViews = new();

    [SerializeField] private bool _isHidden;
    public bool IsHidden
    {
        get => _isHidden;
        set
        {
            _isHidden = value;
            RefreshVisibility();
        }
    }

    [Inject]
    private void Construct(InventoryManager inventoryManager, BringableObjectController bringableController)
    {
        _inventoryManager = inventoryManager;
        _inventoryManager.OnChanged.AddListener(Refresh);
        _inventoryManager.OnSelectionChanged.AddListener(OnSelectionChanged);
        _bringableController = bringableController;
    }

    private void Start()
    {
        _bringableController.OnCurrentChanged += _inventoryManager.DeselectItem;
        RefreshVisibility();
    }

    public void Refresh()
    {
        Clear();

        RefreshVisibility();

        int i = 0;
        foreach (ItemCountPair pair in _inventoryManager.GetEnumerator())
        {
            int a = i;

            ItemView itemView = Instantiate(_itemViewPrefab, _itemsParent);
            itemView.Initialize(pair, () => OnItemViewClick(a));
            _itemViews.Add(itemView);

            i++;
        }
    }

    private void RefreshVisibility()
    {
        _viewPanel.SetActive(!_isHidden && !_inventoryManager.IsEmpty);
    }

    private void OnItemViewClick(int index)
    {
        if (_bringableController.Current != null)
        {
            return;
        }

        _inventoryManager.SwitchItemSelected(index);
    }

    public void OnSelectionChanged(int selectedIndex)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(_itemsParent);

        if (selectedIndex == -1)
        {
            _selectionMark.gameObject.SetActive(false);
            SetSelectedItem(null);
            return;
        }

        ItemView itemView = _itemViews[selectedIndex];

        _selectionMark.gameObject.SetActive(true);
        _selectionMark.transform.position = itemView.transform.position;

        SetSelectedItem(itemView.ItemCountPair.Item);
    }

    private void SetSelectedItem(Item item)
    {
        if (item == null)
        {
            _selectedRenderer.gameObject.SetActive(false);
            return;
        }

        _selectedRenderer.gameObject.SetActive(true);
        _selectedRenderer.sprite = item.Icon;
    }

    public void Clear()
    {
        foreach (ItemView itemView in _itemViews)
        {
            Destroy(itemView.gameObject);
        }
        _itemViews.Clear();
    }

    private void OnDestroy()
    {
        _inventoryManager.OnChanged.RemoveListener(Refresh);
        _inventoryManager.OnSelectionChanged.RemoveListener(OnSelectionChanged);
        _bringableController.OnCurrentChanged -= _inventoryManager.DeselectItem;

    }
}
