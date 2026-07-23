using Mirror;
using UnityEngine;
using TMPro;

public class PlayerInventory : NetworkBehaviour
{
    public readonly SyncList<string> playerInventory = new SyncList<string>();
    public TMP_Text inventoryText;

    public override void OnStartClient()
    {   
        playerInventory.Callback += OnInventoryChanged;
    }

    public override void OnStartLocalPlayer()
    {
        GameObject found = GameObject.Find("InventoryText");
        if (found != null) inventoryText = found.GetComponent<TMP_Text>();
        RefreshInventoryUI();
    }

    private void OnInventoryChanged(SyncList<string>.Operation op, int itemIndex, string oldItem, string newItem)
    {
        switch (op)
        {
            case SyncList<string>.Operation.OP_ADD:
                Debug.Log($"Client Inventory added item: {newItem} at index {itemIndex}");
                break;
            case SyncList<string>.Operation.OP_REMOVEAT:
                Debug.Log($"Client Inventory removed item at index {itemIndex}");
                break;
        }
        RefreshInventoryUI();
    }

    void RefreshInventoryUI()
    {
        if (inventoryText == null) return;
        inventoryText.text = "Inventory: " + string.Join(", ", playerInventory);
    }

    [Command]
    public void CmdAddItem(string itemName)
    {
        playerInventory.Add(itemName);
    }
}