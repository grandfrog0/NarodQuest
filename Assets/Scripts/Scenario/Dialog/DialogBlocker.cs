using System;
using TMPro.EditorUtilities;
using UnityEngine;
using Zenject;

public class DialogBlocker : Blocker, IInitializable, IDisposable
{
    private DialogManager _dialogManager;
    private PlayerMovementController _playerMovementController;
    private Interactor _interactor;

    [Inject]
    public DialogBlocker(DialogManager dialogManager, GameObject player, Interactor interactor)
    {
        _dialogManager = dialogManager;
        _playerMovementController = player.GetComponent<PlayerMovementController>();
        _interactor = interactor;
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
        _interactor.AddBlocker(this);
    }

    private void OnDialogComplete()
    {
        _playerMovementController.RemoveBlocker(this);
        _interactor.RemoveBlocker(this);
    }
}
