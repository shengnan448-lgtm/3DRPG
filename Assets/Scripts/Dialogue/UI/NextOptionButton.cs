using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static QuestController;

public class NextOptionButton : MonoBehaviour
{
    public Text text;
    string targetStringID; 
    Button button;
    bool isCheckQuest;
    DialogueOption currentDialogueOption;
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(UpdateDialoguePiece);
    }

    private void UpdateDialoguePiece()
    {
        if (targetStringID == "")
        {
            DialogueUI.Instance.SetUpDialoguePanel.SetActive(false);
        }
        else
        {
            if(currentDialogueOption.quest_SO!=null)//还要接受任务
            {
                QuestTask tempQuestTask = new QuestTask
                {
                    quest = Instantiate(currentDialogueOption.quest_SO)
                };
                if (isCheckQuest)
                {
                    if (QuestController.Instance.HasTheSame(tempQuestTask.quest))//避免重复
                    {
                        //判断是否完成，是否给予奖励
                        if(QuestController.Instance.GetQuestTask(tempQuestTask.quest).IsComplete)//完成后，给予奖励
                        {
                            tempQuestTask.quest.GiveRewards();
                            QuestController.Instance.GetQuestTask(tempQuestTask.quest).IsFinished = true;
                        } 
                    }
                    else
                    { 
                        QuestController.Instance.questTasks.Add(tempQuestTask);
                        QuestController.Instance.GetQuestTask(tempQuestTask.quest).IsStarted = true;
                        foreach (var item in tempQuestTask.quest.RequireName())
                        {
                            InventoryManager.Instance.CheckQuestItemInBag(item);
                        }
                    }
                }
            }
      
            DialoguePiece tempPiece = DialogueUI.Instance.currentDialogue_SO.dialoguePieceDic[targetStringID]; 
            DialogueUI.Instance.JumpToDialoguePiece(tempPiece,DialogueUI.Instance.currentDialogue_SO.GetKeyInDic(tempPiece));
        }
    }
    public void SetUp_Button_Text(DialogueOption option)
    {
        currentDialogueOption = option;
        text.text = option.option_Content;
        targetStringID = option.targetID;
        isCheckQuest = option.takeQuest;
    }
}
