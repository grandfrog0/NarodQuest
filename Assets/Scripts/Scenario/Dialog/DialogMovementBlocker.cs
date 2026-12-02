using System;
using UnityEngine;
using Zenject;

public class DialogMovementBlocker : MovementBlocker, IInitializable, IDisposable
{
    private DialogManager _dialogManager;
    private PlayerMovementController _playerMovementController;

    [Inject]
    public DialogMovementBlocker(DialogManager dialogManager, GameObject player)
    {
        _dialogManager = dialogManager;
        _playerMovementController = player.GetComponent<PlayerMovementController>();
    }

    public void Initialize()
    {
        _dialogManager.OnDialogStart.AddListener(OnDialogStart);
        _dialogManager.OnDialogComplete.AddListener(OnDialogComplete);
    }

    public void Dispose()
    {
        _dialogManager.OnDialogStart.RemoveListener(OnDialogStart);
        _dialogManager.OnDialogComplete.RemoveListener(OnDialogComplete);
    }

    private void OnDialogStart()
    {
        _playerMovementController.AddBlocker(this);
    }

    private void OnDialogComplete()
    {
        _playerMovementController.RemoveBlocker(this);
    }
}
