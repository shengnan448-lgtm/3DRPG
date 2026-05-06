using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Characters/Data")]
public class CharacterData_SO : ScriptableObject
{
    public int maxHealth;
    public int currentHealth;
    public int defence;
    public int baseDefence;
    [Header("KillPoints")]
    public int killPoints;
    public int currentLevel;
    public int maxLevel;
    public int currentExp;
    public int maxExp;
    [Header("升级的倍率")]
    public float multip =0.5f;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="point">敌人的</param>
    public void UpdateExp(int point)
    { 
        currentExp += point; 
        if(currentExp>=maxExp)
        {
            UpdateGrade();
        }
    }

    private void UpdateGrade()
    {
        maxExp =  (int)Mathf.Round(maxExp*(1+multip));
        currentHealth = maxHealth;
        currentLevel = Mathf.Clamp(currentLevel + 1, 1, 10); 
    }
}
