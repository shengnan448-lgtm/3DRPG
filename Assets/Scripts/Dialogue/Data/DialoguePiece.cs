using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class DialoguePiece  
{
    [HideInInspector]
    public int id;
    public string dialoguePiece_ID;
    public Sprite image;
    [TextArea]
    public string dialoguePiece_Content;
    public List<DialogueOption> dialogueOptions = new List<DialogueOption>();
}
