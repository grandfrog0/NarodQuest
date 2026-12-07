public interface IInteractiveItem
{
    public string Name { get; }
    public bool CanInteract(InteractionData interactionData, InteractableObject interactableObject);
    public bool HandleInteraction(InteractionData interactionData, InteractableObject interactableObject);
}