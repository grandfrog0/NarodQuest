using System;
using UnityEngine;

public class MoleHole : InteractableObject, IMoleHole
{
    public event EventHandler OnWhacked;
    private MoleHoleConfig _config;

    [SerializeField] private Animator _animator;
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
            _state?.Start(this);
        }
    }

    public IMoleHoleState DefaultState => new DefaultMoleHoleState();
    public IMoleHoleState HoleState => new HoleMoleHoleState(_config);
    public IMoleHoleState MoleState => new MoleMoleHoleState(_config);
    public IMoleHoleState CoveredState => new CoveredMoleHoleState(_config);
    public IMoleHoleState WhackedState => new WhackedMoleHoleState();

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        SetState(DefaultState);
    }

    public void Initialize(MoleHoleConfig config)
    {
        _config = config;

        IsActive = true;
        SetState(HoleState);
    }

    public void Dispose()
    {
        SetState(DefaultState);
    }

    public void SetState(IMoleHoleState state)
    {
        State = state;
    }

    public void HandleAttack(IAttackItem weapon)
    {
        try
        {
            _state.HandleAttack(weapon);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Удар по лопате! (Лопаты пока нет): {ex}");
        }
    }

    public void ResetHole()
    {
        _animator.SetTrigger("Reset");
    }

    public void ShowMole()
    {
        IsActive = true;
        _animator.SetTrigger("ShowMole");
    }

    public void HideMole()
    {
        _animator.SetTrigger("HideMole");
    }

    public void Cover()
    {
        _animator.SetTrigger("Cover");
    }

    public void Uncover()
    {
        _animator.SetTrigger("Uncover");
    }

    public void Whack()
    {
        _animator.SetTrigger("Whack");

        OnWhacked?.Invoke(this, EventArgs.Empty);
        IsActive = false;
    }

    protected override void HandleInteraction(InteractionData data)
    {
        HandleAttack(data.Inventory.SelectedItem as IAttackItem);
    }
}