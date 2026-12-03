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

    private HashSet<InteractableObject> _interactables;

    public IEnumerable<InteractableObject> Targets => _interactables.Where(x => x.IsActive);

    [Inject]
    private void Construct(OutlineController outlineController)
    {
        _outlineController = outlineController;
    }

    public void Initialize()
    {
        _collider = GetComponent<CircleCollider2D>();
        _interactables = new();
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
        if (target.IsActive)
        {
            _outlineController.AddTarget(target);
        }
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

    private void OnInteractableActiveChanged(InteractableObject interactable, bool value)
    {
        Debug.Log($"({GetInstanceID()}) Interactable active changed: {value}", interactable);
        if (value)
        {
            _outlineController.AddTarget(interactable);
        }
        else
        {
            _outlineController.RemoveTarget(interactable);
        }

        OnTargetsChanged?.Invoke();
    }
}
