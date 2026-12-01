using System;
using UnityEngine;

public class WhackAMoleMinigame : Minigame
{
    [SerializeField] private MoleHolesContainer _moleHolesContainer;

    private void Start()
    {
        StartMinigame();
    }

    public override void StartMinigame()
    {
        // TODO: выдать лопату, выбрать лопату, заблокировать инвентарь
        // TODO: если лопата сломается, проигрыш: перезагрузить сцену

        _moleHolesContainer.OnHolesWhacked += OnHolesWhacked;
        _moleHolesContainer.Initialize();
    }

    public override void Dispose()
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

    private void Reload()
    {
        Dispose();
    }

    private void OnDestroy()
    {
        Dispose();
    }
}



/*
 * 
 * Перед началом мини-игры:
 * Заставка-переход, в это время:
 * Ставим игрока к выходу из мини-игры
 * Сохранение данных
 * Отключение всех сохранений
 * Перенос на локацию с мини-игрой
 * 
 * При проигрыше:
 * Заставка-переход, в это время:
 * Перезапуск мини-игры
 * Перенос на локацию с мини-игрой
 * 
 * При выигрыше:
 * Заставка-переход, в это время
 * Перенос обратно
 * Включение сохранений
 * Сохранение данных
 *
 */