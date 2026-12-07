using UnityEngine;

public class InteractionData
{
    public Vector3 Point { get; }
    public GameObject Player { get; }
    public InventoryData Inventory { get; }
    public InventoryManager InventoryManager { get; }
    public Mainhand Mainhand { get; }

    public InteractionData(
        Vector3 point,
        GameObject player,
        InventoryData inventory,
        InventoryManager inventoryManager,
        Mainhand mainhand
        )
    {
        Point = point;
        Player = player;
        Inventory = inventory;
        InventoryManager = inventoryManager;
        Mainhand = mainhand;
    }
}
