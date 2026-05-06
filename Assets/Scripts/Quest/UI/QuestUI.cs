using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestUI : SingleTon_NO<QuestUI>
{
    bool isOpen;
    public GameObject panel;
    public Transform content_Transform;
    public Transform requireList_Transform;
    public Transform rewardPanel_Transform;
    [Header("prefab")]
    public QuestNameButton questNameButton_Prefab;
    public RequireMent requireMent_Prefab;
    public ItemUI itemUI_Prefab;
    [Header("任务描述")]
    public Text text_Description;
    [Header("小标题")]
    public ToolTipUI toolTipUI;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            isOpen = !isOpen;
            panel.SetActive(isOpen);
            if (isOpen)
                SetUp_Panel();
            else toolTipUI.gameObject.SetActive(false);

        }
    }  
    private void SetUp_Panel()
    {
        text_Description.text = string.Empty;
        for (int i = 0; i < content_Transform.childCount; i++)
        {
            Destroy(content_Transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < requireList_Transform.childCount; i++)
        {
            Destroy(requireList_Transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < rewardPanel_Transform.childCount; i++)
        {
            Destroy(rewardPanel_Transform.GetChild(i).gameObject);
        }
        //根据QuestController 中接受到的信息进行动态变换
        foreach (var task in QuestController.Instance.questTasks)
        {
            var item = Instantiate(questNameButton_Prefab, content_Transform);
            item.SetUp_QuestNameButton(task.quest);

        }
    }
    public void SetUp_RequirmentList(Quest_SO quest_SO)
    {
        foreach (Transform item in requireList_Transform)
        {
            Destroy(item.gameObject);
        }
        foreach (var requirment in quest_SO.quest_Requires_Lists)
        {
            var item = Instantiate(requireMent_Prefab, requireList_Transform);
            if(quest_SO.isFinished)
            {
                item.SetUp_RequireMent(requirment.targetName, true);
            }else
                item.SetUp_RequireMent(requirment.targetName, requirment.currentAmount, requirment.targetAmount);
        }
    }
    public void SetUp_rewardPanel(Quest_SO quest_SO)
    {
        foreach (Transform item in rewardPanel_Transform)
        {
            Destroy(item.gameObject);
        }
        foreach (var reward in quest_SO.items)
        {
            var item = Instantiate(itemUI_Prefab, rewardPanel_Transform);
            item.SetUp_ItemUI(reward.item_SO,reward.amount);
        }
    }
}
