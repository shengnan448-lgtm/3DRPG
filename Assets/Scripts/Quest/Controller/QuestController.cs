using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class QuestController : SingleTon_NO<QuestController>
{
    [System.Serializable]
    public class QuestTask
    {
        public Quest_SO quest;
        public bool IsStarted { get { return quest.isStarted; } set { quest.isStarted = value; } }
        public bool IsComplete { get { return quest.isComplete; } set { quest.isComplete = value; } }
        public bool IsFinished { get { return quest.isFinished; } set { quest.isFinished = value; } }
    };
    public List<QuestTask> questTasks = new List<QuestTask>();
    private void Start()
    {
        LoadQuestManager();
    }
    public bool HasTheSame(Quest_SO questTask)
    {
        return questTasks.Any(q => q.quest.questName == questTask.questName);
    }
    public QuestTask GetQuestTask(Quest_SO questTask)
    {
        return questTasks.Find(q => q.quest.questName == questTask.questName);
    }

    //更新任务进度
    public void UpdateTaskProgress(string requireName,int amount)
    {
        foreach (var task in questTasks)
        {
            if (task.IsFinished)
                continue;
            var tempTask = task.quest.quest_Requires_Lists.Find(r => r.targetName == requireName);
            if(tempTask!=null)
            {
                tempTask.currentAmount += amount;
            }
            task.quest.CheckQuestProgress();
        }
    }
    #region 保存和加载数据
    public void SaveQuestManager()
    {
        PlayerPrefs.SetInt("QuestCount", questTasks.Count);
        for (int i = 0; i < questTasks.Count; i++)
        {
            SaveManager.Instance.Save(questTasks[i].quest, "task" + i);
        }
    }

    public void LoadQuestManager()
    {
        var questCount = PlayerPrefs.GetInt("QuestCount");
        for (int i = 0; i < questCount; i++)
        {
            var newQuest = ScriptableObject.CreateInstance<Quest_SO>();
            SaveManager.Instance.Load(newQuest, "task" + i);
            questTasks.Add(new QuestTask { quest = newQuest });
        }
    }
    #endregion
}
