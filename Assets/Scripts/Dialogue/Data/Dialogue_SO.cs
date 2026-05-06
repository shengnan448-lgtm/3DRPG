using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
[CreateAssetMenu(menuName ="Dialogue/Dialogue_SO")]
public class Dialogue_SO : ScriptableObject
{
    public List<DialoguePiece> dialoguePieces = new List<DialoguePiece>();
    public Dictionary<string, DialoguePiece> dialoguePieceDic = new Dictionary<string, DialoguePiece>();
    public Dictionary<int, DialoguePiece> dialoguePieceDic_Int = new Dictionary<int, DialoguePiece>();
#if UNITY_EDITOR
    void OnValidate()
    {
        //进行清空操作 不重复添加
        dialoguePieceDic.Clear();
        foreach (var item in dialoguePieces)
        {
            if(!dialoguePieceDic.ContainsKey(item.dialoguePiece_ID))
            dialoguePieceDic.Add(item.dialoguePiece_ID, item);
        }

        dialoguePieceDic_Int.Clear();
        for (int i = 0; i < dialoguePieces.Count; i++)
        {
            if (!dialoguePieceDic_Int.ContainsKey(i))
            {
                dialoguePieceDic_Int.Add(i, dialoguePieces[i]);
            }
        }
    } 
#endif
    public int GetKeyInDic(DialoguePiece piece)
    {
        foreach (var item in dialoguePieceDic_Int)
        {
            if(item.Value==piece)
            {
                return item.Key;
            }
        }
        return -1;
    }
}
