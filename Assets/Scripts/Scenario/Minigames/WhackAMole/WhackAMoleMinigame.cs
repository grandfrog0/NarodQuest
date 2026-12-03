using System;
using UnityEngine;

public class WhackAMoleMinigame : Minigame
{
    [SerializeField] private MoleHolesContainer _moleHolesContainer;

    protected override void HandleStart()
    {
        // TODO: выдать лопату, выбрать лопату, заблокировать инвентарь
        // TODO: если лопата сломается, проигрыш: перезагрузить сцену

        _moleHolesContainer.OnHolesWhacked += OnHolesWhacked;
        _moleHolesContainer.Initialize();
    }

    protected override void HandleDispose()
    {
        _moleHolesContainer.OnHolesWhacked -= OnHolesWhacked;
        _moleHolesContainer.Dispose();
    }

    private void OnHolesWhacked()
    {
        Complete();
    }

    private void OnWeaponBroken()
    {
        Reload();
    }
}