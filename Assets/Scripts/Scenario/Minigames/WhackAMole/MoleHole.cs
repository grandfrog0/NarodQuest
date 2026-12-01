using System;
using UnityEngine;

public class MoleHole : InteractableObject, IMoleHole
{
    public event EventHandler OnWhacked;
    public event EventHandler OnCovered;

    [SerializeField] private Animator _animator;
    [SerializeField] private MoleHoleConfig _config;
    private Collider2D _collider;

    public override bool IsActive
    {
        get => base.IsActive;
        set
        {
            base.IsActive = value;
            _collider.enabled = value;
        }
    }

    public IMoleHoleState _state;
    public IMoleHoleState State
    {
        get => _state;
        set
        {
            _state?.Finish();

            _state = value;
            _state.Start(this);
        }
    }

    public IMoleHoleState HoleState => new HoleMoleHoleState(_config);
    public IMoleHoleState MoleState => new MoleMoleHoleState(_config);
    public IMoleHoleState CoveredState => new CoveredMoleHoleState();
    public IMoleHoleState WhackedState => new WhackedMoleHoleState();

    private void Start()
    {
        Initialize(_config);
    }

    public void Initialize(MoleHoleConfig config)
    {
        _collider = GetComponent<Collider2D>();
        _config = config;

        IsActive = true;
        SetState(HoleState);
    }

    public void SetState(IMoleHoleState state)
    {
        State = state;
    }

    public void HandleAttack(IDurable weapon)
    {
        try
        {
            _state.HandleAttack(weapon);
        }
        catch
        {
            Debug.LogWarning("Удар по лопате! (Лопаты пока нет)");
        }
    }

    public void ShowMole()
    {
        IsActive = true;
        _animator.Play("ShowMole");
    }

    public void HideMole()
    {
        _animator.Play("HideMole");
    }

    public void Cover()
    {
        _animator.Play("Cover");
        OnCovered?.Invoke(this, EventArgs.Empty);
    }

    public void Whack()
    {
        _animator.Play("Whack");

        IsActive = false;
        OnWhacked?.Invoke(this, EventArgs.Empty);
    }

    protected override void HandleInteraction(InteractionData data)
    {
        HandleAttack(data.Inventory.SelectedItem as IDurable);
    }
}

/*
 class MoleHolesContainer is 
    event OnHolesWhacked;
    property Holes;
    method Initialize(Config);

class WhackAMoleMinigame inherits Minigame is
    property MoleHolesContainer;
    void Start(); -- Вызов инициализации всего контейнера.
    void Complete();
 */