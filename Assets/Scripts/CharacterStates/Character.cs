using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public CharacterData_SO TempCharacterData_SO;
    public CharacterData_SO characterData_SO;
    public CharacterAttack_SO TempCharacterAttack_SO;
    public CharacterAttack_SO characterAttack_SO;
    [HideInInspector]
    public bool isCritical;
    public Transform equipMentTransform;
    public Transform equipMent_Shield_Transform;
    private RuntimeAnimatorController baseAniator;
    #region read from Data
    public int MaxHealth
    {
        get
        {
            if (characterData_SO != null)
            {
                return characterData_SO.maxHealth;
            }
            else
                return 0;
        }
        set
        {
            characterData_SO.maxHealth = value;
        }
    }
    public int CurrentHealth
    {
        get
        {
            if (characterData_SO != null)
            {
                return characterData_SO.currentHealth;
            }
            else
                return 0;
        }
        set
        {
            characterData_SO.currentHealth = value;
        }
    }
    public int Defence
    {
        get
        {
            if (characterData_SO != null)
            {
                return characterData_SO.defence;
            }
            else
                return 0;
        }
        set
        {
            characterData_SO.defence = value;
        }
    }
    public int BaseDefence
    {
        get
        {
            if (characterData_SO != null)
            {
                return characterData_SO.baseDefence;
            }
            else
                return 0;
        }
        set
        {
            characterData_SO.baseDefence = value;
        }
    }
    #endregion

    private void Awake()
    {
        if (TempCharacterData_SO != null)
        {
            characterData_SO = Instantiate(TempCharacterData_SO);
        }
        if (TempCharacterAttack_SO != null)
        {
            characterAttack_SO = Instantiate(TempCharacterAttack_SO);
        }
        baseAniator = GetComponent<Animator>().runtimeAnimatorController;
    }
    #region read Attack Data 
    public void TakeDamage(Character attacker, Character defencer)
    {

        int damage = Mathf.Max(attacker.currentTake() - defencer.Defence, 0);
        defencer.CurrentHealth -= damage;
        if (defencer.CurrentHealth <= 0)
        {
            attacker.characterData_SO.UpdateExp(defencer.characterData_SO.killPoints);
        }
        if (attacker.isCritical)
        {
            defencer.GetComponent<Animator>().SetTrigger("Hit");
        }
        defencer.GetComponent<HealthBarUI>()?.UpdateHealthBar(defencer.CurrentHealth, defencer.MaxHealth);
    }
    public void TakeDamage(int damage, Character denfencer)
    {
        var damage02 = Mathf.Max(damage - denfencer.Defence, 0);
        denfencer.CurrentHealth = Mathf.Max(denfencer.CurrentHealth - damage02, 0);
    }
    public int currentTake()
    {
        int attack = Random.Range(characterAttack_SO.minDamage, characterAttack_SO.MaxDamage);
        if (isCritical)
        {
            attack = attack * characterAttack_SO.criticalMultipller;
        }
        return attack;
    }
    #endregion
    #region Sword&Shield UI
    public void EquipMent(Item_SO item)
    {
        if (equipMentTransform != null)
        {
            characterAttack_SO = item.characterAttck_SO;
            InventoryManager.Instance.SetUpHealth_Attack(characterAttack_SO, characterData_SO);
            GameManager.Instance.playerCharacter.GetComponent<Animator>().runtimeAnimatorController = item.animator;
            Instantiate(item.itemPrefab, equipMentTransform);
        }
    }
    public void UnEquipMent()
    {
        if (equipMentTransform != null)
        {
            if (equipMentTransform.childCount > 0)
            {
                foreach (Transform item in equipMentTransform)
                {
                    Destroy(item.gameObject);
                }
            }
            characterAttack_SO = TempCharacterAttack_SO;
            InventoryManager.Instance.SetUpHealth_Attack(characterAttack_SO, characterData_SO);
        }

    }
    public void Un_EquipMent_Shield()
    {
        if (equipMent_Shield_Transform != null)
        {
            if (equipMent_Shield_Transform.childCount > 0)
            {
                foreach (Transform item in equipMent_Shield_Transform)
                {
                    Destroy(item.gameObject);
                }
            }
        }

    }

    public void EquipMent_Shield(Item_SO item)
    {
        if (equipMent_Shield_Transform != null)
        {
            GameManager.Instance.playerCharacter.GetComponent<Animator>().runtimeAnimatorController = item.animator;
            Instantiate(item.itemPrefab, equipMent_Shield_Transform);
        }
    }
    public void ChangeEquipMent_Shield(Item_SO item)
    {
        Un_EquipMent_Shield();
        EquipMent_Shield(item);
    }
    public void ChangeEquipMent(Item_SO item)
    {
        UnEquipMent();
        EquipMent(item);
    }
    public void ControlSword_Shield_Animation()
    {
        if (equipMentTransform.childCount == 0 && equipMent_Shield_Transform.childCount == 0)
        {
            GameManager.Instance.playerCharacter.GetComponent<Animator>().runtimeAnimatorController = baseAniator;
        }
    }
    #endregion

    public void Restore_Health(UsefulItem_SO usefulItem_SO)
    {
        if (CurrentHealth >= MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
        else
            CurrentHealth += usefulItem_SO.heal;

    }
}
