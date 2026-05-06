using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems; 
public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private SlotHolder currentSlotHolder;
    private SlotHolder targetSlotHolder;
    private void Awake()
    {
        currentSlotHolder = GetComponentInParent<SlotHolder>();
    }
    /// <summary>
    /// 在点击时起作用
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        InventoryManager.Instance.dragData = new InventoryManager.DragData();
        InventoryManager.Instance.dragData.originalHolder = GetComponentInParent<SlotHolder>();
        InventoryManager.Instance.dragData.originalParent = (RectTransform)transform.parent;
        transform.SetParent(InventoryManager.Instance.DragCanvasTransform, true);
    }
    /// <summary>
    /// 过程起作用  跟随鼠标移动
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
       if(EventSystem.current.IsPointerOverGameObject())
        {
            if(InventoryManager.Instance.CheckInWeaponUI(eventData.position)|| InventoryManager.Instance.CheckInBagUI(eventData.position)||InventoryManager.Instance.CheckInActionUI(eventData.position)||InventoryManager.Instance.CheckInShieldUI(eventData.position))
            {
                if(eventData.pointerEnter.GetComponent<SlotHolder>())
                {
                    targetSlotHolder = eventData.pointerEnter.GetComponent<SlotHolder>();
                }
                else
                {
                    targetSlotHolder = eventData.pointerEnter .GetComponentInParent<SlotHolder>();
                } 
                switch (targetSlotHolder.slotType)
                {
                    case SlotType.Bag:
                        SwapItem();
                        break;
                    case SlotType.Action:
                        if (currentSlotHolder.bag.Bag[currentSlotHolder.Index].item_SO.itemType==ItemType.Usable)
                        SwapItem();
                        break;
                    case SlotType.Weapon:
                        if (currentSlotHolder.bag.Bag[currentSlotHolder.Index].item_SO.itemType == ItemType.Equippable)
                            SwapItem();
                        break;
                    case SlotType.Armor:
                        if (currentSlotHolder.bag.Bag[currentSlotHolder.Index].item_SO.itemType == ItemType.Arror)
                            SwapItem();
                        break;
                    default:
                        break;
                }
                transform.SetParent(InventoryManager.Instance.dragData.originalParent);
                RectTransform t1 = transform as RectTransform;
                t1.offsetMax = -Vector2.zero;
                t1.offsetMin = Vector2.zero;
                currentSlotHolder.SetUpSlotUI();
                targetSlotHolder.SetUpSlotUI(); 
            }
            transform.SetParent(InventoryManager.Instance.dragData.originalParent);
            RectTransform t = transform as RectTransform;
            t.offsetMax = -Vector2.zero;
            t.offsetMin = Vector2.zero;
        }
        else
        {
            transform.SetParent(InventoryManager.Instance.dragData.originalParent);
        RectTransform t = transform as RectTransform;
        t.offsetMax = -Vector2.zero;
        t.offsetMin = Vector2.zero; 
        }

    }
    /// <summary>
    /// 交换背包数据
    /// </summary>
    private void SwapItem()
    {
        var tempItem = currentSlotHolder.bag.Bag[currentSlotHolder.Index];
        var targetItem = targetSlotHolder.bag.Bag[targetSlotHolder.Index];
        if(tempItem.item_SO==targetItem.item_SO&&targetItem.item_SO.isStackable)
        {
            targetItem.amount += tempItem.amount;
            tempItem.amount = 0;
            tempItem.item_SO = null;
        }
        else
        {
            currentSlotHolder.bag.Bag[currentSlotHolder.Index] = targetItem;
            targetSlotHolder.bag.Bag[targetSlotHolder.Index] = tempItem;
        }
    }
}
