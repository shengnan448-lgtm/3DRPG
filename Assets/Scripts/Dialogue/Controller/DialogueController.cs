using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueController : SingleTon_NO<DialogueController>
{
    [Header("要返回的任务")]
    public Quest_SO currentQuest_SO;
    public Dialogue_SO dialogue_SO;
    Collider col;
    bool isOpen;
    bool isTKeyCode;
    private bool isInArea;
    protected override void Awake()
    {
        base.Awake();
        col = GetComponent<BoxCollider>();
    } 

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.T))
        {
            OpenDialoguePanel();
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            isOpen = true; 
        }
    }
    private void OnTriggerExit(Collider other)
    {
        isOpen = false;
        DialogueUI.Instance.SetUpDialoguePanel.SetActive(false);
    }
    private void OpenDialoguePanel()
    {
        DialogueUI.Instance.SetUp_FirstDialoguePiece(dialogue_SO);
        DialogueUI.Instance.SetUp_MainDialoguePiece(dialogue_SO.dialoguePieces[0]);

    }
    public Quest_SO GetQuest_SO()
    {
        Quest_SO target_Quest_SO = new Quest_SO();
        foreach (var piece in dialogue_SO.dialoguePieces)
        {
            DialoguePiece tempPiece = piece;
            foreach (var option in tempPiece.dialogueOptions)
            {
                if(option.quest_SO!=null)
                {
                    return currentQuest_SO = option.quest_SO;
                }
            }
        }
        return null;
    }
}
