using System;
using UnityEngine;

public interface IJoystickInput
{
    event Action<Vector2> OnDragging;
    event Action OnDragStart;
    event Action OnCancelled;
    event Action OnPerformed;
    event Action OnClick;
}
