using System;
using UnityEngine;

public abstract class ItemInteractionModifier : ScriptableObject, IInteractiveItem
{
    private ItemInteractionModifier _next;
    protected Item _parentItem;

    public void Initialize(Item parentItem, ItemInteractionModifier next)
    {
        _parentItem = parentItem;
        _next = next;
    }

    public bool CanInteract(InteractionData data, InteractableObject target)
    {
        bool isBlocked = false;
        return CanInteract(ref isBlocked, data, target);
    }

    private bool CanInteract(ref bool isBlocked, InteractionData data, InteractableObject target)
    {
        return CanHandle(ref isBlocked, data, target) && !isBlocked && (_next == null || _next.CanInteract(ref isBlocked, data, target));
    }

    public bool HandleInteraction(InteractionData data, InteractableObject target)
    {
        bool isHandled = Handle(data, target);

        if (isHandled)
        {
            return true;
        }
        else if (_next != null)
        {
            return _next.HandleInteraction(data, target);
        }

        if (target != null)
        {
            target.Interact(data);
        }

        return false;
    }

    protected abstract bool CanHandle(ref bool isBlocked, InteractionData data, InteractableObject target);
    protected abstract bool Handle(InteractionData data, InteractableObject target);
}
