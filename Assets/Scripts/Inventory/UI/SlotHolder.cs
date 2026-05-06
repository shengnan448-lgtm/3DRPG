using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public enum SlotType
{
    Bag, Weapon, Armor, Action
}
public class SlotHolder : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int Index { get; set; }
    public Bag_SO bag;
    public SlotType slotType;
    public ItemUI itemUI;
    private void OnDisable()
    {
        InventoryManager.Instance.toolTipUI.gameObject.SetActive(false);
    }
    public void SetUpSlotUI()
    {
        switch (slotType)
        {
            case SlotType.Bag:
                bag = InventoryManager.Instance.bag_SO;
                break;
            case SlotType.Action:
                bag = InventoryManager.Instance.action_Bag_SO;
                break;
            case SlotType.Weapon:
                bag = InventoryManager.Instance.weapon_Bag_SO;
                Slot_Weapon(bag.Bag[Index].item_SO);
                break;
            case SlotType.Armor:
                bag = InventoryManager.Instance.shield_Bag_SO;
                Slot_Armor(bag.Bag[Index].item_SO);
                break;
            default:
                break;
        }

        itemUI.bag = bag;
        var item = bag.Bag[Index];
        itemUI.SetUp_ItemUI(item.item_SO, item.amount, Index);
    }

    private void Slot_Armor(Item_SO item_SO)
    {
        if (bag.Bag[Index].item_SO != null)
        {
            GameManager.Instance.playerCharacter.ChangeEquipMent_Shield(item_SO);
        }
        else
        {
            GameManager.Instance.playerCharacter.Un_EquipMent_Shield();
        }
    }
    private void Slot_Weapon(Item_SO item_SO)
    {
        if (bag.Bag[Index].item_SO != null)
        {
            GameManager.Instance.playerCharacter.ChangeEquipMent(item_SO);
        }
        else
        {
            GameManager.Instance.playerCharacter.UnEquipMent();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (bag.Bag[Index].item_SO != null)
        {
            print(bag.Bag[Index].amount);
            InventoryManager.Instance.toolTipUI.gameObject.SetActive(true);
            InventoryManager.Instance.toolTipUI.SetUpToolTipUI((bag.Bag[Index].item_SO));
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        InventoryManager.Instance.toolTipUI.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount % 2 == 0)
        {
            UseItem();
        }
    }
    public void UseItem()
    {
        if (bag.Bag[Index].item_SO != null)
        {
            if (bag.Bag[Index].item_SO.itemType == ItemType.Usable && bag.Bag[Index].amount > 0)
            {
                GameManager.Instance.playerCharacter.Restore_Health(bag.Bag[Index].item_SO.usefulItem_SO);
                bag.Bag[Index].amount--;
                itemUI.SetUp_ItemUI(bag.Bag[Index].item_SO, bag.Bag[Index].amount);
                QuestController.Instance.UpdateTaskProgress(bag.Bag[Index].item_SO.itemName, -1);
            }
        }

    }
}