using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MoleHolesContainer : MonoBehaviour
{
    public event Action OnHolesWhacked;

    [SerializeField] private List<MoleHole> _moleHoles;
    [SerializeField] private MoleHoleConfig _moleHoleConfig;

    private int _countLeft;

    public void Initialize()
    {
        _countLeft = _moleHoles.Count;

        foreach (MoleHole moleHole in _moleHoles)
        {
            Subscribe(moleHole);
            moleHole.Initialize(_moleHoleConfig);
        }
    }

    private void Subscribe(MoleHole moleHole)
    {
        moleHole.OnWhacked += OnMoleHoleWhacked;
    }

    private void Unsubscribe(MoleHole moleHole)
    {
        moleHole.OnWhacked -= OnMoleHoleWhacked;
    }

    private void UnsubscribeAll()
    {
        foreach (MoleHole moleHole in _moleHoles)
        {
            Unsubscribe(moleHole);
        }
    }

    private void OnMoleHoleWhacked(object sender, EventArgs e)
    {
        if (sender is not MoleHole moleHole)
        {
            return;
        }

        _countLeft--;
        Unsubscribe(moleHole);

        if (_countLeft <= 0)
        {
            UnsubscribeAll();
            OnHolesWhacked?.Invoke();
        }
    }

    public void Dispose()
    {
        UnsubscribeAll();

        foreach (MoleHole moleHole in _moleHoles)
        {
            moleHole.Dispose();
        }
    }
}
/*
 
 class MoleHolesContainer is 
    event OnHolesWhacked;
    property Holes;
    method Initialize(Config);

 */