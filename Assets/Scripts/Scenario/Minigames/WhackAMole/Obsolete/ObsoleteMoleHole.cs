using System;
using UnityEngine;

public class ObsoleteMoleHole : InteractableObject
{
    private Action _onInteract;
    public ObsoleteMoleHoleState HoleState
    {
        get => _holeState;
        set
        {
            _holeState = value;
            ShowHoleType(value);
        }
    }
    private ObsoleteMoleHoleState _holeState;

    private SpriteRenderer _renderer;

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        HoleState = ObsoleteMoleHoleState.Grassed;
        IsActive = false;

        DropTakeableTrigger _dropTrigger = GetComponent<DropTakeableTrigger>();
        _dropTrigger.OnTrigger.AddListener(OnTakeableDropped);

        void OnTakeableDropped()
        {
            HoleState = ObsoleteMoleHoleState.Rock;
            _dropTrigger.OnTrigger.RemoveListener(OnTakeableDropped);
        }
    }

    private void ShowHoleType(ObsoleteMoleHoleState holeType)
    {
        _renderer.color = holeType switch
        {
            ObsoleteMoleHoleState.Grassed => Color.green,
            ObsoleteMoleHoleState.Hole => Color.black,
            ObsoleteMoleHoleState.MoleHole => Color.brown,
            ObsoleteMoleHoleState.Rock => Color.gray,
            _ => Color.white
        };
    }

    public void Subscribe(Action onInteract)
    {
        _onInteract = onInteract;
        IsActive = true;
    }
    public void Unsubscribe()
    {
        _onInteract = null;
        IsActive = false;
    }
    protected override void HandleInteraction(InteractionData data)
    {
        _onInteract?.Invoke();
    }
}
