using UnityEngine;
[CreateAssetMenu(menuName = "Characters/Attack")]
public class CharacterAttack_SO : ScriptableObject
{
    public float attackRange;
    public float skillRange;
    public float coolDown;
    public int minDamage;
    public int MaxDamage;
    public int criticalMultipller;
    public float criticalChance;
    public void ChangeAttackValues(CharacterAttack_SO characterAttack_SO)
    {
        if (characterAttack_SO != null)
        {
            attackRange = characterAttack_SO.attackRange;
            minDamage = characterAttack_SO.minDamage;
            MaxDamage = characterAttack_SO.MaxDamage; 
        }
    }
}
