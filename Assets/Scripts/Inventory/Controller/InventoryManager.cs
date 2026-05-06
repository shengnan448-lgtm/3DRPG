using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryManager : SingleTon<InventoryManager>
{
    public class DragData
    {
        public SlotHolder originalHolder;
        public RectTransform originalParent;
    }
    public DragData dragData;
    public RectTransform DragCanvasTransform;
    [Header("数据模板")]
    public Bag_SO bag_SO_Template;
    public Bag_SO action_SO_Template;
    public Bag_SO weapon_SO_Template;
    public Bag_SO shield_Bag_SO_Template;
    public Bag_SO bag_SO;
    public Bag_SO action_Bag_SO;
    public Bag_SO weapon_Bag_SO;
    public Bag_SO shield_Bag_SO;
    [Header("背包容器")]
    public ContainUI bagUI_Contain;
    public ContainUI action_Bag_SO_ContainUI;
    public ContainUI weapon_Bag_SO_ContainUI;
    public ContainUI shield_Bag_SO_ContainUI;
    [Header("ToolTip")]
    public ToolTipUI toolTipUI;
    [Header("切换装备数值")]
    public Text healthText;
    public Text attackText;
    protected override void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
            instance = (InventoryManager)this;

        if(bag_SO_Template!=null)
        {
            bag_SO = Instantiate(bag_SO_Template); 
        }
        if(action_SO_Template!=null)
        {
            action_Bag_SO = Instantiate(action_SO_Template);
        }
        if(weapon_SO_Template!=null)
        {
            weapon_Bag_SO = Instantiate(weapon_SO_Template);
        }
        if(shield_Bag_SO_Template!=null)
        {
            shield_Bag_SO = Instantiate(shield_Bag_SO_Template);
        }
    }
    private void Start()
    {
        bagUI_Contain.Refresh_SlotHolder();
        action_Bag_SO_ContainUI.Refresh_SlotHolder();
        weapon_Bag_SO_ContainUI.Refresh_SlotHolder();
        shield_Bag_SO_ContainUI.Refresh_SlotHolder();
    }
    #region read for checkArea
    public bool CheckInBagUI(Vector3 position)
    {
        foreach (var item in bagUI_Contain.slotHolders)
        {
            RectTransform t = item.transform as RectTransform;
            if(RectTransformUtility.RectangleContainsScreenPoint(t,position))
            {
                return true;
            }
        }
        return false;
    }
    public bool CheckInActionUI(Vector3 position)
    {
        foreach (var item in action_Bag_SO_ContainUI.slotHolders)
        {
            RectTransform t = item.transform as RectTransform;
            if (RectTransformUtility.RectangleContainsScreenPoint(t, position))
            {
                return true;
            }
        }
        return false;
    }
    public bool CheckInWeaponUI(Vector3 position)
    {
        foreach (var item in weapon_Bag_SO_ContainUI.slotHolders)
        {
            RectTransform t = item.transform as RectTransform;
            if (RectTransformUtility.RectangleContainsScreenPoint(t, position))
            {
                return true;
            }
        }
        return false;
    }
    public bool CheckInShieldUI(Vector3 position)
    {
        foreach (var item in shield_Bag_SO_ContainUI.slotHolders)
        {
            RectTransform t = item.transform as RectTransform;
            if (RectTransformUtility.RectangleContainsScreenPoint(t, position))
            {
                return true;
            }
        }
        return false;
    }
    #endregion
     
    public void SetUpHealth_Attack( CharacterAttack_SO characterAttack_SO,CharacterData_SO characterData_SO)
    {
        healthText.text = $"Health:{characterData_SO.currentHealth}";
        attackText.text = $"Attack:{characterAttack_SO.minDamage}-{characterAttack_SO.MaxDamage}";
    }
    #region read for SaveOrLoad
    public void SaveData()
    {
        SaveManager.Instance.Save(bag_SO, bag_SO.name);
        SaveManager.Instance.Save(action_Bag_SO, action_Bag_SO.name);
        SaveManager.Instance.Save(weapon_Bag_SO, weapon_Bag_SO.name);
        SaveManager.Instance.Save(shield_Bag_SO, shield_Bag_SO.name);
    }

    public void LoadData()
    {
        SaveManager.Instance.Load(bag_SO, bag_SO.name);
        SaveManager.Instance.Load(action_Bag_SO, action_Bag_SO.name);
        SaveManager.Instance.Load(weapon_Bag_SO, weapon_Bag_SO.name);
        SaveManager.Instance.Load(shield_Bag_SO, shield_Bag_SO.name);
        bagUI_Contain.Refresh_SlotHolder();
        action_Bag_SO_ContainUI.Refresh_SlotHolder();
        weapon_Bag_SO_ContainUI.Refresh_SlotHolder();
        shield_Bag_SO_ContainUI.Refresh_SlotHolder();
    }
    #endregion

    public  void CheckQuestItemInBag(string requireName)
    {
        foreach (var item in bag_SO.Bag)
        {
            if(item.item_SO!=null)
            {
                if(item.item_SO.itemName==requireName)
                {
                    QuestController.Instance.UpdateTaskProgress(item.item_SO.itemName, item.amount);
                }
            }
        }

        foreach (var item in action_Bag_SO.Bag)
        {
            if (item.item_SO != null)
            {
                if (item.item_SO.itemName == requireName)
                {
                    QuestController.Instance.UpdateTaskProgress(item.item_SO.itemName, item.amount);
                }
            }
        }
    }
    public Bag_SO.Item QuestItemInBag(Item_SO item_SO)
    {
        return bag_SO.Bag.Find(q => q.item_SO == item_SO);
    }
    public Bag_SO.Item QuestItemInActionBag(Item_SO item_SO)
    {
        return action_Bag_SO.Bag.Find(q => q.item_SO == item_SO);
    }
}
