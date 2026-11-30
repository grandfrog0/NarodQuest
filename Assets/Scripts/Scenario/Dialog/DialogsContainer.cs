using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogContainer", menuName = "SO/Dialogs/Dialogs Container")]
public class DialogsContainer : ScriptableObject
{
    [SerializeField] private List<DialogConfig> _dialogs;

    public int GetId(DialogConfig dialog)
    {
        return _dialogs.IndexOf(dialog);
    }

    public DialogConfig GetById(int id)
    {
        return id > 0 && id <= _dialogs.Count ? _dialogs[id] : null;
    }
}