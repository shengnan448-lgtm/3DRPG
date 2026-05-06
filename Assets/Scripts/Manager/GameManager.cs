using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
public class GameManager : SingleTon<GameManager>,IEndGameObserver
{
    public Character playerCharacter;
    private CinemachineFreeLook cinemachineFreeLook;
    List<IEndGameObserver> endGameObservers = new List<IEndGameObserver>();
    private bool isOver; 
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
        AddGameObserver(this);
    }
    private void Update()
    {
        if(playerCharacter!=null)
        playerCharacter.ControlSword_Shield_Animation();
    }
    public void RegisterCharacter(Character character)
    { 
        playerCharacter = character;
        cinemachineFreeLook = FindObjectOfType<CinemachineFreeLook>();
        if (cinemachineFreeLook != null)
        {
            cinemachineFreeLook.LookAt = playerCharacter.gameObject.transform.GetChild(2);
            cinemachineFreeLook.Follow = playerCharacter.gameObject.transform.GetChild(2);

        }
    }
    public void AddGameObserver(IEndGameObserver endGameObserver)
    {
        endGameObservers.Add(endGameObserver);
    }
    public void RemoveGameObserver(IEndGameObserver endGameObserver)
    {
        endGameObservers.Remove(endGameObserver);
    }
    public void AllEndNotify()
    {
        foreach (var item in endGameObservers)
        {
            item.EndNotify();
        }
    }
    /// <summary>
    /// 加载场景  加载人物
    /// </summary>
    public void NewGameLoad()
    {
        SceneController.Instance.StartCoroutine_ToGame();
    }

    public void EndNotify()
    {
        if (!isOver)
        {
            isOver = true;
            StartCoroutine(SceneController.Instance.Transition_Main());
        }
    }
}
