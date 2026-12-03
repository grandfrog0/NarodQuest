using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class Interactor : MonoBehaviour
{
    [SerializeField] private InteractionPointViewer _interactionPointViewer;
    [SerializeField] private float _selectionDistanceMultiplier = 3f;
    [SerializeField] private float _interactionCooldown = 0.1f;

    private InteractablesSelector _interactablesSelector;
    private OutlineController _outlineController;
    private BringableObjectController _bringableObjectController;

    private InventoryData _inventory;
    private InventoryManager _inventoryManager;

    private InteractableObject _target;
    public InteractableObject Target
    {
        get => _target;
        private set
        {
            if (_target != value)
            {
                if (_target is not null)
                {
                    _outlineController.DeselectTarget(_target);
                }

                _target = value;

                if (_target is not null)
                {
                    _outlineController.SelectTarget(_target);
                }
            }
        }
    }

    private Vector3 InteractionPoint => _interactablesSelector.transform.position + Offset * _selectionDistanceMultiplier;
    private Vector3 Offset { get; set; }

    private HashSet<Blocker> _blockers = new();
    public bool CanInteract => _blockers.Count == 0;

    private HashSet<IJoystickInput> _inputs = new();

    private float _lastInteractionTime;

    [Inject]
    private void Construct(
        JoystickController interactJoystick,
        InputSystemManager inputSystemManager,
        InteractablesSelector interactableSelector,
        OutlineController outlineController,
        BringableObjectController bringableController,
        InventoryData inventory,
        InventoryManager inventoryManager)
    {
        _inputs.Clear();
        _inputs.Add(interactJoystick);
        //_inputs.Add(inputSystemManager);

        _interactablesSelector = interactableSelector;
        _outlineController = outlineController;
        _bringableObjectController = bringableController;

        _inventory = inventory;
        _inventoryManager = inventoryManager;
    }

    private void Start()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        foreach (IJoystickInput input in _inputs)
        {
            input.OnDragging += OnPointerMove;
            input.OnDragStart += OnPointerDragStart;
            input.OnCancelled += OnPointerCancelled;
            input.OnPerformed += OnPointerPerformed;
            input.OnClick += OnPointerClick;
        }
    }

    private void Unsubscribe()
    {
        foreach (IJoystickInput input in _inputs)
        {
            input.OnDragging -= OnPointerMove;
            input.OnDragStart -= OnPointerDragStart;
            input.OnCancelled -= OnPointerCancelled;
            input.OnPerformed -= OnPointerPerformed;
            input.OnClick -= OnPointerClick;
        }
    }

    private void Update()
    {
        _interactionPointViewer.transform.position = InteractionPoint;
        HandleNearest();
    }

    public void AddBlocker(Blocker blocker)
    {
        _blockers.Add(blocker);
    }

    public void RemoveBlocker(Blocker blocker)
    {
        _blockers.Remove(blocker);
    }

    /// <summary>
    /// Джойстик схвачен, показываем область выбора объектов
    /// </summary>
    public void OnPointerDragStart()
    {
        if (CanInteract)
        {
            Debug.Log("BEGIN");
            _interactionPointViewer.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Джойстик двигается, меняем позицию области выбора и текущую цель
    /// </summary>
    /// <param name="direction"></param>
    public void OnPointerMove(Vector2 direction)
    {
        if (CanInteract)
        {
            Offset = direction;
        }
    }

    /// <summary>
    /// Джойстик отпущен - взаимодействуем, а затем скрываем область выбора
    /// </summary>
    public void OnPointerPerformed()
    {
        if (CanInteract)
        {
            TryInteract();
        }

            Debug.Log("PERFORM");
        Offset = Vector2.zero;
        _interactionPointViewer.gameObject.SetActive(false);
    }

    /// <summary>
    /// Джойстик просто был нажат - обновляем текущую цель и взаимодействуем
    /// </summary>
    public void OnPointerClick()
    {
        if (CanInteract)
        {
            Offset = Vector2.zero;
            TryInteract();
        }
            Debug.Log("CLICK");
        _interactionPointViewer.gameObject.SetActive(false);
    }

    /// <summary>
    /// Действие отменено - скрываем область выбора
    /// </summary>
    private void OnPointerCancelled()
    {
        Target = null;

        Offset = Vector2.zero;
            Debug.Log("CANCEL");
        _interactionPointViewer.gameObject.SetActive(false);
    }

    private void HandleNearest()
    {
        if (!CanInteract)
        {
            return;
        }

        Vector3 interactionPoint = InteractionPoint;

        Target = _interactablesSelector.Targets.OrderBy(x => Vector2.Distance(interactionPoint, x.transform.position)).FirstOrDefault();

        if (_bringableObjectController.Current != null)
        {
            Target = null;
            _interactionPointViewer.SetPlaceCorrect(_bringableObjectController.IsCorrectPlace(interactionPoint));
        }
    }

    private bool TryInteract()
    {
        if (!CanInteract)
        {
            return false;
        }

        if (Time.time < _lastInteractionTime + _interactionCooldown)
        {
            return false;
        }

        if (_bringableObjectController.Current != null)
        {
            Target = _bringableObjectController.Current.GetComponent<TakeableObject>();
        }

        if (Target != null)
        {
            _outlineController.OnBeforeTargetInteracting(Target);

            Target.Interact(new InteractionData(
                point: InteractionPoint,
                player: gameObject,
                inventory: _inventory,
                inventoryManager: _inventoryManager,
                bringableController: _bringableObjectController
            ));

            if (Target is TakeableObject takeable)
            {
                ItemSurface surface = _bringableObjectController.GetSurface(InteractionPoint);

                if (surface != null)
                {
                    if (takeable.Bringable.IsDropped)
                    {
                        surface.Place(takeable.Bringable);
                    }
                    else
                    {
                        surface.Bring(takeable.Bringable);
                    }
                }
            }

            Target = null;
            _lastInteractionTime = Time.time;

            return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
