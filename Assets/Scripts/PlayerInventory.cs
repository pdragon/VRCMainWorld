// PlayerInventory.cs
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using static PlayerInventory;

public class PlayerInventory : UdonSharpBehaviour
{
    [System.Serializable]
    public struct InventorySlot
    {
        public ItemData item;
        public int count;
    }

    [Header("UI References")]
    public GameObject inventoryPanel;
    public Transform slotContainer;

    [Header("Inventory Data")]
    public InventorySlot[] slots;
    public int selectedSlot = 0;

    [UdonSynced] private int[] syncItemIds;
    [UdonSynced] private int[] syncItemCounts;

    public void ToggleInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        if (inventoryPanel.activeSelf)
            RefreshUI();
    }

    public bool AddItem(ItemData item, int count = 1)
    {
        // Поиск существующего стека или пустого слота
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == item && slots[i].count < 64) // Макс стак 64
            {
                slots[i].count += count;
                RefreshUI();
                return true;
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == null)
            {
                slots[i].item = item;
                slots[i].count = count;
                RefreshUI();
                return true;
            }
        }

        return false; // Инвентарь полон
    }

    public bool RemoveItem(ItemData item, int count = 1)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == item)
            {
                slots[i].count -= count;
                if (slots[i].count <= 0)
                {
                    slots[i].item = null;
                    slots[i].count = 0;
                }
                RefreshUI();
                return true;
            }
        }
        return false;
    }

    public bool HasItem(ItemData item, int count = 1)
    {
        int total = 0;
        foreach (var slot in slots)
        {
            if (slot.item == item)
                total += slot.count;
        }
        return total >= count;
    }

    private void RefreshUI()
    {
        // Обновление UI слотов инвентаря
        InventorySlotUI[] slotUIs = slotContainer.GetComponentsInChildren<InventorySlotUI>();
        for (int i = 0; i < slotUIs.Length && i < slots.Length; i++)
        {
            slotUIs[i].UpdateSlot(slots[i].item, slots[i].count, i == selectedSlot);
        }
    }

    public ItemData GetSelectedItem()
    {
        return slots[selectedSlot].item;
    }
}