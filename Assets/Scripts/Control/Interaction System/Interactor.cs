using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class Interactor : MonoBehaviour
{
    [SerializeField] private InteractionPointViewer _interactionPointViewer;
    [SerializeField] private float _selectionDistanceMultiplier = 3f;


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
    private Vector3 _interactionPoint;

    private HashSet<Blocker> _blockers = new();
    public bool CanInteract => _blockers.Count == 0;

    private HashSet<IJoystickInput> _inputs = new();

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
        _inputs.Add(inputSystemManager);

        _interactablesSelector = interactableSelector;
        _outlineController = outlineController;
        _bringableObjectController = bringableController;

        _inventory = inventory;
        _inventoryManager = inventoryManager;
    }

    private void Start()
    {
        foreach (IJoystickInput input in _inputs)
        {
            Subscribe(input);
        }
    }

    private void Subscribe(IJoystickInput input)
    {
        input.OnDragging += OnPointerMove;
        input.OnDragStart += OnPointerDragStart;
        input.OnCancelled += OnPointerCancelled;
        input.OnPerformed += OnPointerPerformed;
        input.OnClick += OnPointerClick;
    }

    private void Unsubscribe(IJoystickInput input)
    {
        input.OnDragging -= OnPointerMove;
        input.OnDragStart -= OnPointerDragStart;
        input.OnCancelled -= OnPointerCancelled;
        input.OnPerformed -= OnPointerPerformed;
        input.OnClick -= OnPointerClick;
    }

    private void Update()
    {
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
            _interactionPoint = _interactablesSelector.transform.position + (Vector3)direction * _selectionDistanceMultiplier;
            _interactionPointViewer.transform.position = _interactionPoint;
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


        _interactionPoint = _interactablesSelector.transform.position;
        _interactionPointViewer.gameObject.SetActive(false);
    }

    /// <summary>
    /// Джойстик просто был нажат - обновляем текущую цель и взаимодействуем
    /// </summary>
    public void OnPointerClick()
    {
        if (CanInteract)
        {
            _interactionPoint = _interactablesSelector.transform.position;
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

        _interactionPoint = _interactablesSelector.transform.position;
        _interactionPointViewer.gameObject.SetActive(false);
    }

    private void HandleNearest()
    {
        if (!CanInteract)
        {
            return;
        }

        Target = _interactablesSelector.Targets.OrderBy(x => Vector2.Distance(_interactionPoint, x.transform.position)).FirstOrDefault();

        if (_bringableObjectController.Current != null)
        {
            Target = null;
            _interactionPointViewer.SetPlaceCorrect(_bringableObjectController.IsCorrectPlace(_interactionPoint));
        }
    }

    private bool TryInteract()
    {
        if (!CanInteract)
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
                point: _interactionPoint,
                player: gameObject,
                inventory: _inventory,
                inventoryManager: _inventoryManager,
                bringableController: _bringableObjectController
            ));

            if (Target is TakeableObject takeable)
            {
                ItemSurface surface = _bringableObjectController.GetSurface(_interactionPoint);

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

            if (Target.IsActive == false)
            {
                _interactablesSelector.RemoveTarget(Target);
            }

            Target = null;

            return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        foreach (IJoystickInput input in _inputs)
        {
            Unsubscribe(input);
        }
    }
}
