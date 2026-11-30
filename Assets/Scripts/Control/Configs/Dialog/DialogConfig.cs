using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialog", menuName = "SO/Dialogs/Dialog")]
public class DialogConfig : ScriptableObject
{
    public List<LogSerializable> dialog;
}