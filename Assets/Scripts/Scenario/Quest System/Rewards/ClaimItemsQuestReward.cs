using System.Collections.Generic;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "NewClaimItemQuestReward", menuName = "SO/Quests/Rewards/Claim Items Quest Reward")]
public class ClaimItemsQuestReward : QuestReward
{
    [SerializeField] private List<ItemCountPair> _reward;
    private InventoryManager _inventoryManager;
    private ClaimItemView _claimItemView;

    [Inject]
    private void Construct(InventoryManager inventoryManager, ClaimItemView claimItemView)
    {
        _inventoryManager = inventoryManager;
        _claimItemView = claimItemView;
    }

    public override void Receive()
    {
        foreach (ItemCountPair itemCountPair in _reward)
        {
            _inventoryManager.Add(itemCountPair.Item, itemCountPair.Count);
            _claimItemView.Show(itemCountPair);
        }
    }
}
