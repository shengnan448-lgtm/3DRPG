using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealtnBarUI : MonoBehaviour
{
    private Image healthChange;
    private Image expChange;
    public Text textLV;
    private void Start()
    {
        healthChange = transform.GetChild(0).GetChild(0).GetComponent<Image>();
        expChange = transform.GetChild(1).GetChild(0).GetComponent<Image>();
    }
    private void Update()
    {
        if (GameManager.Instance.playerCharacter != null)
        {
            healthChange.fillAmount = (float)GameManager.Instance.playerCharacter.CurrentHealth / GameManager.Instance.playerCharacter.MaxHealth;
            expChange.fillAmount = (float)GameManager.Instance.playerCharacter.characterData_SO.currentExp / GameManager.Instance.playerCharacter.characterData_SO.maxExp;
            textLV.text = "LV." + GameManager.Instance.playerCharacter.characterData_SO.currentLevel.ToString("00");

        }
    }
}
