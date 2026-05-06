using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
public class SceneController : SingleTon<SceneController>
{
    GameObject player;
   public GameObject playerPrefab;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(Transition_Main());
        }
    }
    /// <summary>
    /// 分为 同场景  异场景
    /// </summary>
    public void Transition(Teleportion_To teleportion_to)
    {
        switch (teleportion_to.teleportion_type)
        {
            case Teleportion_Type.SameScene:
                StartCoroutine(Transition_ToPoint(teleportion_to.teleportion_TO));
                break;
            case Teleportion_Type.DifferectScene:
                StartCoroutine(Transition_ToPoint(teleportion_to.teleportion_TO, teleportion_to.stringName));
                break;
            default:
                break;
        }
    }
    IEnumerator Transition_ToPoint(Teleportion_Enum to_Enum, string sceneName = "")
    {
        SaveManager.Instance.SavePlayer();
        InventoryManager.Instance.SaveData();
        QuestController.Instance.SaveQuestManager();
        if (sceneName != "")
        {
            yield return StartCoroutine(FadeManager.Instance.FadeOut(1f));
            yield return SceneManager.LoadSceneAsync(sceneName);
            yield return Instantiate(playerPrefab, GetTeleportion_From(to_Enum).transform.position, GetTeleportion_From(to_Enum).transform.rotation);
            SaveManager.Instance.LoadPlayer();
            InventoryManager.Instance.LoadData();
            yield return StartCoroutine(FadeManager.Instance.FadeIn(1f));
        }
        else
        {

            player = GameManager.Instance.playerCharacter.gameObject;
            player.transform.GetComponent<NavMeshAgent>().enabled = false;
            player.transform.SetPositionAndRotation(GetTeleportion_From(to_Enum).transform.position, GetTeleportion_From(to_Enum).transform.rotation);
            player.transform.GetComponent<NavMeshAgent>().enabled = true;
            yield return null;
        }
    }
    private Teleportion_From GetTeleportion_From(Teleportion_Enum to_Enum)
    {
        Teleportion_From target;
        foreach (var item in FindObjectsOfType<Teleportion_From>())
        {
            if (item.teleportion_From == to_Enum)
            {
                target = item;
                return target;
            }
        }
        return null;
    }
   public IEnumerator Transition_Main()
    {
        SaveManager.Instance.SavePlayer();
        InventoryManager.Instance.SaveData();
        QuestController.Instance.SaveQuestManager();
        yield return StartCoroutine(FadeManager.Instance.FadeOut(1f));
        yield return  SceneManager.LoadSceneAsync("StartGame");
        yield return StartCoroutine(FadeManager.Instance.FadeIn(1f));
    }
    public void StartCoroutine_ToGame()
    {
        StartCoroutine(Transition_ToGame());
    }
    public void StartCoroutine_LoadLevel()
    {
        StartCoroutine(LoadLevel(SaveManager.Instance.StringName));
    }
    IEnumerator Transition_ToGame()
    {
        yield return StartCoroutine(FadeManager.Instance.FadeOut(1f));
        yield return SceneManager.LoadSceneAsync("Game");
        Instantiate(playerPrefab, GetTeleportion_From(Teleportion_Enum.ENTER).transform.position, GetTeleportion_From(Teleportion_Enum.ENTER).transform.rotation);
        yield return StartCoroutine(FadeManager.Instance.FadeIn(1f));
    }
    IEnumerator LoadLevel(string stringName)
    {
        yield return StartCoroutine(FadeManager.Instance.FadeOut(1f));
        yield return SceneManager.LoadSceneAsync(stringName);
        Instantiate(playerPrefab, GetTeleportion_From(Teleportion_Enum.ENTER).transform.position, GetTeleportion_From(Teleportion_Enum.ENTER).transform.rotation);
        SaveManager.Instance.LoadPlayer();
        InventoryManager.Instance.LoadData();
        yield return StartCoroutine(FadeManager.Instance.FadeIn(1f));
    }
}
