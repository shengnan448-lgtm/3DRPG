using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using static QuestController;
[CreateAssetMenu(menuName = "Quest/Quest_SO")]
public class Quest_SO : ScriptableObject
{
    public string questName;
    [TextArea]
    public string description;
    public bool isStarted;
    public bool isComplete;
    public bool isFinished;
    [Header("需求")]
    public List<Quest_Require> quest_Requires_Lists = new List<Quest_Require>();
    [Header("奖励")]
    public List<Bag_SO.Item> items = new List<Bag_SO.Item>();
    [System.Serializable]
    public class Quest_Require
    {
        public string targetName;
        public int currentAmount;
        public int targetAmount;
    }
    public void CheckQuestProgress()
    {
        var finishRequires = quest_Requires_Lists.Where(r => r.targetAmount <= r.currentAmount);
        isComplete = finishRequires.Count() == quest_Requires_Lists.Count(); 
    }
    public List<string> RequireName()
    {
        List<string> requireNames = new List<string>();
        foreach (var item in quest_Requires_Lists)
        { 
            requireNames.Add(item.targetName);
        }
        return requireNames;
    }
    public void GiveRewards()
    {
        foreach (var reward in items)
        {
            if(reward.amount>0)
            { 
                InventoryManager.Instance.bag_SO.AddItem(reward.item_SO, reward.amount);
            }
            else
            {
                int amount = Mathf.Abs(reward.amount);
                if(InventoryManager.Instance.QuestItemInBag(reward.item_SO)!=null)
                {
                    if(InventoryManager.Instance.QuestItemInBag(reward.item_SO).amount<amount)
                    {
                        amount -= InventoryManager.Instance.QuestItemInBag(reward.item_SO).amount;
                        InventoryManager.Instance.QuestItemInBag(reward.item_SO).amount = 0;
                        if(InventoryManager.Instance.QuestItemInActionBag(reward.item_SO)!=null)
                        {
                            InventoryManager.Instance.QuestItemInActionBag(reward.item_SO).amount -= amount;
                        }
                    }
                    else
                    {
                        InventoryManager.Instance.QuestItemInBag(reward.item_SO).amount -= amount;
                    }
                }
                else
                {
                    if (InventoryManager.Instance.QuestItemInActionBag(reward.item_SO) != null)
                    {
                        InventoryManager.Instance.QuestItemInActionBag(reward.item_SO).amount -= amount;
                    }
                }
            }
            InventoryManager.Instance.bagUI_Contain.Refresh_SlotHolder();
            InventoryManager.Instance.action_Bag_SO_ContainUI.Refresh_SlotHolder();
        }
    }
}
