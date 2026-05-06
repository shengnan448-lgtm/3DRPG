using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class RequireMent : MonoBehaviour
{
   public Text textName;
   public Text targetAmount_Text; 
    public void SetUp_RequireMent( string targetName ,int currentAmount,int targetAmount)
    { 
        textName.text = targetName;
        targetAmount_Text.text =  $"{currentAmount}/{targetAmount}";
    } 
    public void SetUp_RequireMent(string targetName,bool isFinished)
    {
        textName.text = targetName;
        targetAmount_Text.text = "完成";
        targetAmount_Text.color = Color.gray;
    }
}
