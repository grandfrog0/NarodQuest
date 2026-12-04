using System;
using UnityEngine;
using Zenject;

public class Mainhand : IInitializable, IDisposable
{
    public event Action<IInteractiveItem> OnCurrentChanged;

    private BringableObjectController _bringableController;
    private InventoryManager _inventoryManager;

    public IInteractiveItem Current
    {
        get => _current;
        private set
        {
            if (_current != value)
            {
                _current = value;
                OnCurrentChanged?.Invoke(_current);
            }
        }
    }
    private IInteractiveItem _current;
    private bool _isBringable;

    [Inject]
    public Mainhand(BringableObjectController bringableObject, InventoryManager inventoryManager)
    {
        _bringableController = bringableObject;
        _inventoryManager = inventoryManager;
    }

    public void Initialize()
    {
        _bringableController.OnCurrentChanged += OnCurrentBringableChanged;
        _inventoryManager.OnSelectionChanged.AddListener(OnInventorySelectionChanged);
    }

    public void Dispose()
    {
        _bringableController.OnCurrentChanged -= OnCurrentBringableChanged;
        _inventoryManager.OnSelectionChanged.RemoveListener(OnInventorySelectionChanged);
    }

    private void OnCurrentBringableChanged()
    {
        Debug.Log(_bringableController.Current);
        PlayerBringable bringable = _bringableController.Current;
        Current = bringable as IInteractiveItem;
        _isBringable = Current != null;
    }

    private void OnInventorySelectionChanged(int index)
    {
        if (_isBringable)
        {
            return;
        }

        Debug.Log(index);

        if (index == -1)
        {
            Current = null;
            return;
        }

        ItemCountPair pair = _inventoryManager[index];
        Current = pair.Item as IInteractiveItem;
    }
}
