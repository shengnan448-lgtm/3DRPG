using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private bool isCanTouch;
    public Item_SO item_SO;
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R)&&isCanTouch)
        {
            //背包数据改变 本身消失   先让其消失  狐狸变换武器 
            InventoryManager.Instance.bag_SO.AddItem(item_SO, item_SO.amount);
            InventoryManager.Instance.bagUI_Contain.Refresh_SlotHolder();
            QuestController.Instance.UpdateTaskProgress(item_SO.itemName, item_SO.amount);
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isCanTouch = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isCanTouch = false;
        }
    }
}
