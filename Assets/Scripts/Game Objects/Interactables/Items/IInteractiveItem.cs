public interface IInteractiveItem
{
    public bool CanInteract(InteractionData interactionData, InteractableObject interactableObject);
    public bool HandleInteraction(InteractionData interactionData, InteractableObject interactableObject);
}