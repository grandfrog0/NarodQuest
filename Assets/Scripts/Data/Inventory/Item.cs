using UnityEngine;

[CreateAssetMenu(fileName = "item", menuName = "SO/Inventory/Item")]
public class Item : ScriptableObject, IInteractiveItem
{
    public string Name;
    public Sprite Icon;

    string IInteractiveItem.Name => Name;

    public virtual bool CanInteract(InteractionData interactionData, InteractableObject interactableObject)
    {
        return true;
    }

    public virtual bool HandleInteraction(InteractionData interactionData, InteractableObject interactableObject)
    {
        if (CanInteract(interactionData, interactableObject))
        {
            interactableObject.Interact(interactionData);
            return true;
        }
        return false;
    }
}
