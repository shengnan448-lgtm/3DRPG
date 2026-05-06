using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    public Image image;
    public Text amountText;
    public Bag_SO bag;
    public Item_SO currentItem_SO;
    public void SetUp_ItemUI(Item_SO item_SO, int amount,int index=0)
    {
        if (item_SO!= null&&amount>0)
        {
            currentItem_SO = item_SO;
            gameObject.SetActive(true);
            image.sprite = item_SO.image;
            amountText.text = amount.ToString("00");
        }
        else if(amount==0)
        {
            bag.Bag[index].item_SO = null;
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    } 
}
