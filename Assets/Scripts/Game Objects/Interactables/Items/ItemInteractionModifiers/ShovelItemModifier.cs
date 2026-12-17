using UnityEngine;

[CreateAssetMenu(fileName = "NewShovelItemModifier", menuName = "SO/Items/Modifiers/Shovel Item Modifier")]
public class ShovelItemModifier : ItemInteractionModifier
{
    protected override bool CanHandle(ref bool isBlocked, InteractionData data, InteractableObject target)
    {
        if (target is MoleHole)
        {
            return true;
        }

        return false;
    }

    protected override bool Handle(InteractionData data, InteractableObject target)
    {
        if (CanInteract(data, target))
        {
            target.Interact(data);
            return true;
        }

        return false;
    }
}
