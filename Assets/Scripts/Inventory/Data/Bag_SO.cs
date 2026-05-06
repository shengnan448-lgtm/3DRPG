using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName ="Inventory/Bag")]
public class Bag_SO : ScriptableObject
{
    [System.Serializable]
     public class Item
    {
       public Item_SO item_SO;
       public int amount;
    }
    public List<Item> Bag = new List<Item>();
    //给数值排序
    public void AddItem(Item_SO item_SO02,int amount)
    {
        bool isFind =false;
        if(item_SO02.isStackable)
        {
            foreach (var item in Bag)
            {
                if(item.item_SO==item_SO02)
                {
                    isFind = true; 
                    item.amount += amount; 
                    break;
                }
            }
        }
        for (int i = 0; i < Bag.Count; i++)
        {
            if (Bag[i].item_SO==null&&!isFind)
            {
                Bag[i].item_SO = item_SO02;
                Bag[i].amount =amount;
                break;
            }
        }
    }
}
