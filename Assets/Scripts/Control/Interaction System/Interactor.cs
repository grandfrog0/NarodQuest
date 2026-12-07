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

    private InventoryData _inventory;
    private InventoryManager _inventoryManager;
    private Mainhand _mainhand;
    private BringableObjectController _bringableController;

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
        InteractablesSelector interactableSelector,
        OutlineController outlineController,
        InventoryData inventory,
        InventoryManager inventoryManager,
        Mainhand mainhand,
        BringableObjectController bringableController)
    {
        _inputs.Clear();
        _inputs.Add(interactJoystick);

        _interactablesSelector = interactableSelector;
        _outlineController = outlineController;

        _inventory = inventory;
        _inventoryManager = inventoryManager;
        _mainhand = mainhand;
        _bringableController = bringableController;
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
        _interactionPointViewer.gameObject.SetActive(false);
    }

    /// <summary>
    /// Действие отменено - скрываем область выбора
    /// </summary>
    private void OnPointerCancelled()
    {
        Target = null;

        Offset = Vector2.zero;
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

        if (_bringableController.Current != null)
        {
            _interactionPointViewer.SetPlaceCorrect(_bringableController.IsCorrectPlace(interactionPoint));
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

        InteractionData interactionData = GetInteractionData();

        if (Target == null)
        {
            if (_mainhand.Current != null)
            {
                _mainhand.Current.HandleInteraction(interactionData, null);
            }
        }

        if (Target != null)
        {
            _outlineController.OnBeforeTargetInteracting(Target);

            if (_mainhand.Current != null)
            {
                _mainhand.Current.HandleInteraction(interactionData, Target);
            }
            else
            {
                Target.Interact(interactionData);
            }

            if (Target is TakeableObject takeable)
            {
                ItemSurface surface = _bringableController.GetSurface(InteractionPoint);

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

    private InteractionData GetInteractionData()
    {
        return new InteractionData(
                point: InteractionPoint,
                player: gameObject,
                inventory: _inventory,
                inventoryManager: _inventoryManager,
                mainhand: _mainhand
            );
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
