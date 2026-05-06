using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestNameButton : MonoBehaviour
{
    Text questName_Text;
    Button button;
    Quest_SO currentQuest_SO;
    private void Awake()
    {
        questName_Text = GetComponentInChildren<Text>();
        button = GetComponent<Button>();
        button.onClick.AddListener(() => { Update_QuestInfo(currentQuest_SO); });
    }
    public void Update_QuestInfo(Quest_SO quest_SO)
    {
        QuestUI.Instance.text_Description.text = string.Empty;
        QuestUI.Instance.text_Description.text = quest_SO.description;
        QuestUI.Instance.SetUp_RequirmentList(quest_SO);
        QuestUI.Instance.SetUp_rewardPanel(quest_SO);
    }
    public void SetUp_QuestNameButton(Quest_SO quest_SO)
    {
        currentQuest_SO = quest_SO;
        questName_Text.text = string.Empty;
        questName_Text.text = quest_SO.questName;
    }
}
