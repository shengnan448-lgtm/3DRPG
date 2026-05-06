using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class MainCanvas : MonoBehaviour
{
    private Button startButton;
    private Button continueButton;
    private Button exitButton;
    private PlayableDirector director;
    private void Awake()
    {
        director = FindObjectOfType<PlayableDirector>();
        startButton = transform.GetChild(1).GetComponent<Button>();
        continueButton = transform.GetChild(2).GetComponent<Button>();
        exitButton = transform.GetChild(3).GetComponent<Button>();
        director.stopped += StartGame;
    }
    private void Start()
    {
        startButton.onClick.AddListener(Director_TimeLine);
        continueButton.onClick.AddListener(ContinueGame);
        exitButton.onClick.AddListener(ExitGame);
    }

    private void ContinueGame()
    {
        SceneController.Instance.StartCoroutine_LoadLevel();
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void Director_TimeLine()
    {
        director.Play();
    }
    private void StartGame(PlayableDirector obj)
    {
        PlayerPrefs.DeleteAll();
        GameManager.Instance.NewGameLoad();
    }
}
