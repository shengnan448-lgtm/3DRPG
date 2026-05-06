using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SaveManager : SingleTon<SaveManager>
{
    private string stringName;
    public string StringName
    {
        get
        {
            return PlayerPrefs.GetString(stringName);
        }
    }
    private void Update()
    {
        
        if(Input.GetKeyDown(KeyCode.S))
        {
            SavePlayer();
        }
        if(Input.GetKeyDown(KeyCode.L))
        {
            LoadPlayer();
        }
    }
    public void SavePlayer()
    {
        Save(GameManager.Instance.playerCharacter.characterData_SO, GameManager.Instance.playerCharacter.characterData_SO.name);
    }
    public void LoadPlayer()
    {
        Load(GameManager.Instance.playerCharacter.characterData_SO, GameManager.Instance.playerCharacter.characterData_SO.name);
    }
     public void Save(object data ,string key)
    {
        var jsonData = JsonUtility.ToJson(data, true);
        PlayerPrefs.SetString(key, jsonData);
        PlayerPrefs.SetString(stringName, SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
    }
    public void Load(object data,string key)
    {
        if(PlayerPrefs.HasKey(key))
        {
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(key), data);
        }
    }
}
