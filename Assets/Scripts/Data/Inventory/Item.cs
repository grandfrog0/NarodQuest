using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "item", menuName = "SO/Inventory/Item")]
public class Item : ScriptableObject, IInteractiveItem, INamed
{
    public string Name;
    public Sprite Icon;

    string INamed.Name => Name;

    [SerializeField] private List<ItemInteractionModifier> _interactionModifiers;

    public void Initialize()
    {
        if (_interactionModifiers.Count > 0)
        {
            for (int i = 0; i < _interactionModifiers.Count - 1; i++)
            {
                _interactionModifiers[i].Initialize(this, _interactionModifiers[i + 1]);
            }
            _interactionModifiers[^1].Initialize(this, null);
        }
    }

    public virtual bool CanInteract(InteractionData interactionData, InteractableObject interactableObject)
    {
        return _interactionModifiers.Count > 0 ? _interactionModifiers[0].CanInteract(interactionData, interactableObject) : true;
    }

    public virtual bool HandleInteraction(InteractionData interactionData, InteractableObject interactableObject)
    {
        if (_interactionModifiers.Count > 0)
        {
            return _interactionModifiers[0].HandleInteraction(interactionData, interactableObject);
        }

        if (interactableObject != null)
        {
            interactableObject.Interact(interactionData);
        }
        return true;
    }
}
