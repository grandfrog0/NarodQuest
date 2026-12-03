using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class NPC : InteractableObject, IDescriptable
{
    public event Action OnDialogComplete;

    [SerializeField] private List<CompanionSerializable> _companions;
    [SerializeField] private DialogConfig _dialog;

    public int Id => this.GetId();

    public override bool IsActive { get => base.IsActive && _dialog != null; set => base.IsActive = value; }

    private DialogManager _dialogManager;
    private DialogsContainer _dialogsContainer;

    [Inject]
    private void Construct(DialogManager dialogManager, DialogsContainer dialogsContainer)
    {
        _dialogManager = dialogManager;
        _dialogsContainer = dialogsContainer;
    }

    protected override void HandleInteraction(InteractionData data)
    {
        _dialogManager.Show(_dialog, _companions);

        _dialogManager.OnDialogComplete.AddListener(OnDialogEnd);

        void OnDialogEnd()
        {
            _dialog = null;

            _dialogManager.OnDialogComplete.RemoveListener(OnDialogEnd);
            OnDialogComplete?.Invoke();
        }
    }

    public virtual List<string> GetTags()
    {
        return new List<string>()
        {
            _dialog != null ? _dialogsContainer.GetId(_dialog).ToString() : "-"
        };
    }

    public virtual void ApplyTags(List<string> tags)
    {
        if (tags.Count > 0)
        {
            if (tags[0] == "-")
            {
                _dialog = null;
            }
            else
            {
                _dialog = _dialogsContainer.GetById(int.Parse(tags[0]));
            }
            IsActive = IsActive;

            Debug.Log(IsActive, this);
        }
    }
}
