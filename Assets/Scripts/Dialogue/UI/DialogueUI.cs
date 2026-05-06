using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class DialogueUI : SingleTon_NO<DialogueUI>
{
    public Dialogue_SO currentDialogue_SO;
    public GameObject SetUpDialoguePanel;
    private int currentIndex = 0;
    [Header("TalkPanel")]
    public Button next_PieceButton;
    public Image image;
    public Text text_Content;
    public Transform next_PieceButton_Transform;
    [Header("OptionPanel")]
    public NextOptionButton nextButtonPrefab;
    protected override void Awake()
    {
        base.Awake();
        next_PieceButton.onClick.AddListener(Continue_Dialogue);
    }
    private void Continue_Dialogue()
    {
        if (currentIndex < currentDialogue_SO.dialoguePieces.Count)
        { 
            SetUp_MainDialoguePiece(currentDialogue_SO.dialoguePieces[currentIndex]);
        }
        else
            SetUpDialoguePanel.SetActive(false);
    }
    public void SetUp_FirstDialoguePiece(Dialogue_SO dialogue_SO)
    {
        currentDialogue_SO = dialogue_SO;
        currentIndex = 0;
    }
    public void JumpToDialoguePiece(DialoguePiece dialoguePiece,int targetID)
    {
        currentIndex = targetID;
        SetUp_MainDialoguePiece(dialoguePiece, true);
    }
    public void SetUp_MainDialoguePiece(DialoguePiece dialoguePiece, bool isJump = false)
    {
        SetUpDialoguePanel.SetActive(true);
        //text_Content.text = dialoguePiece.dialoguePiece_Content;
        text_Content.text = string.Empty;
        text_Content.DOText(dialoguePiece.dialoguePiece_Content, 0.7f);
        image.sprite = dialoguePiece.image;
        if (dialoguePiece.dialogueOptions.Count > 0)
        {
            next_PieceButton.gameObject.SetActive(false);
        }
        else
            next_PieceButton.gameObject.SetActive(true);
         
            currentIndex++;

        SetUp_NextOptionButton(dialoguePiece);
    }
    public void SetUp_NextOptionButton(DialoguePiece dialoguePiece)
    {
        for (int i = 0; i < next_PieceButton_Transform.childCount; i++)
        {
            if (next_PieceButton_Transform.childCount > 0)
            {
                Destroy(next_PieceButton_Transform.GetChild(i).gameObject);
            }
        }
        for (int i = 0; i < dialoguePiece.dialogueOptions.Count; i++)
        {
            var button = Instantiate(nextButtonPrefab, next_PieceButton_Transform);
            button.SetUp_Button_Text(dialoguePiece.dialogueOptions[i]);
        }
    }
}
