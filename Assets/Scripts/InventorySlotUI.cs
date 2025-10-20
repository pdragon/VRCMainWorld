// InventorySlotUI.cs
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : UdonSharpBehaviour
{
    public Image itemIcon;
    public Text countText;
    public GameObject selectionHighlight;

    public void UpdateSlot(ItemData item, int count, bool selected)
    {
        if (item != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.color = Color.white;
            countText.text = count > 1 ? count.ToString() : "";
        }
        else
        {
            itemIcon.sprite = null;
            itemIcon.color = Color.clear;
            countText.text = "";
        }

        selectionHighlight.SetActive(selected);
    }
}