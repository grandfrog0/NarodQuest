using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

public class InteractablesSelector : MonoBehaviour
{
    public event Action OnTargetsChanged;

    [SerializeField] private LayerMask _selectMask;
    private OutlineController _outlineController;
    private CircleCollider2D _collider;

    private Mainhand _mainhand;

    private HashSet<InteractableObject> _interactables;

    public IEnumerable<InteractableObject> Targets => _interactables.Where(x => IsTargetActive(x));

    [Inject]
    private void Construct(OutlineController outlineController, Mainhand mainhand)
    {
        _outlineController = outlineController;
        _mainhand = mainhand;
    }

    private void Awake()
    {
        _collider = GetComponent<CircleCollider2D>();
        _interactables = new();
    }

    public void Initialize()
    {
        
    }

    private void OnEnable()
    {
        _mainhand.OnCurrentChanged += OnItemChanged;
    }

    private void OnDisable()
    {
        _mainhand.OnCurrentChanged -= OnItemChanged;
    }

    private void AddInteractable(InteractableObject interactable)
    {
        if (_interactables.Add(interactable))
        {
            OnTargetsChanged?.Invoke();
            interactable.OnActiveChanged.AddListener(OnInteractableActiveChanged);
        }
    }

    private void RemoveInteractable(InteractableObject interactable)
    {
        if (_interactables.Remove(interactable))
        {
            OnTargetsChanged?.Invoke();
            interactable.OnActiveChanged.RemoveListener(OnInteractableActiveChanged);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interactable"))
        {
            if (!_interactables.Any(x => x.gameObject == collision.gameObject))
            {
                InteractableObject target = collision.GetComponent<InteractableObject>();
                AddTarget(target);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Interactable") && Vector3.Distance(transform.position, collision.transform.position) > _collider.radius)
        {
            if (_interactables.Any(x => x.gameObject == collision.gameObject))
            {
                InteractableObject target = collision.GetComponent<InteractableObject>();
                RemoveTarget(target);
            }
        }
    }

    public void AddTarget(InteractableObject target)
    {
        if (_interactables.Contains(target))
        {
            return;
        }

        AddInteractable(target);
        TryAddOutline(target);
    }

    public void RemoveTarget(InteractableObject target)
    {
        if (!_interactables.Contains(target))
        {
            return;
        }

        RemoveInteractable(target);
        _outlineController.RemoveTarget(target);
    }

    private bool IsTargetActive(InteractableObject target)
    {
        return target.IsActive && (_mainhand.Current == null || _mainhand.Current.CanInteract(null, target));
    }

    private void TryAddOutline(InteractableObject target)
    {
        if (IsTargetActive(target))
        {
            _outlineController.AddTarget(target);
        }
    }

    private void HandleOutline(InteractableObject interactable)
    {
        if (IsTargetActive(interactable))
        {
            TryAddOutline(interactable);
        }
        else
        {
            _outlineController.RemoveTarget(interactable);
        }
    }

    private void OnInteractableActiveChanged(InteractableObject interactable, bool value)
    {
        if (value)
        {
            TryAddOutline(interactable);
        }
        else
        {
            _outlineController.RemoveTarget(interactable);
        }

        OnTargetsChanged?.Invoke();
    }

    private void OnItemChanged(IInteractiveItem item)
    {
        foreach (InteractableObject interactable in _interactables)
        {
            HandleOutline(interactable);
        }
    }
}
