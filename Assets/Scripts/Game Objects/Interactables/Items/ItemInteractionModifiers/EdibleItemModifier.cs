using System;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEdibleItemModifier", menuName = "SO/Items/Modifiers/Edible Item Modifier")]
public class EdibleItemModifier : ItemInteractionModifier
{
    [SerializeField] private ParticleSystem _eatingEffectPrefab;

    protected override bool CanHandle(ref bool isBlocked, InteractionData data, InteractableObject target)
    {
        isBlocked = true;
        return false;
    }

    protected override bool Handle(InteractionData data, InteractableObject target)
    {
        Eat(data);
        return true;
    }

    public void Eat(InteractionData data)
    {
        data.InventoryManager.Remove(_parentItem, 1);
        Instantiate(_eatingEffectPrefab, data.Point, _eatingEffectPrefab.transform.rotation);
    }
}