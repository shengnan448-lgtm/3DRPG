using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [Header("接收任务")]
    private Quest_SO quest;
    DialogueController controller;
    public Dialogue_SO Start_Dialogue_SO;
    public Dialogue_SO Progress_Dialogue_SO;
    public Dialogue_SO Complete_Dialogue_SO;
    public Dialogue_SO Finish_Dialogue_SO;
    #region read the quest 属性
    private bool IsStarted
    {
        get
        {
            if(QuestController.Instance.HasTheSame(quest))
            {
               return QuestController.Instance.GetQuestTask(quest).IsStarted;
            }
            return false;
        }
    }
    private bool IsComplete
    {
        get
        {
            if (QuestController.Instance.HasTheSame(quest))
            {
                return QuestController.Instance.GetQuestTask(quest).IsComplete;
            }
            return false;
        }
    }
    private bool IsFinished
    {
        get
        {
            if (QuestController.Instance.HasTheSame(quest))
            {
                return QuestController.Instance.GetQuestTask(quest).IsFinished;
            }
            return false;
        }
    }
    #endregion
    private void Awake()
    {
        controller = GetComponent<DialogueController>();
    }
    private void Start()
    {
        quest = DialogueController.Instance.GetQuest_SO();
        controller.dialogue_SO = Start_Dialogue_SO;
    }
    private void Update()
    {
        if(IsStarted)
        {
            if(IsComplete)
            {
                controller.dialogue_SO = Complete_Dialogue_SO;
            }
            else
            {
                controller.dialogue_SO = Progress_Dialogue_SO;
            }
        }
        if(IsFinished)
        {
            controller.dialogue_SO = Finish_Dialogue_SO;
        }
    }
}
