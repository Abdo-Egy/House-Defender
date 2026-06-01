using EasyTransition;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MainmenuScene : MonoBehaviour
{
    [SerializeField] TransitionSettings transitionSettings;

    [SerializeField] Button startGame;
    [SerializeField] Button quitGame;

    private void Start()
    {
        Application.targetFrameRate = 60;

        startGame.onClick.AddListener(OnStartGameButtonClicked);
        quitGame.onClick.AddListener(OnQuitGameButtonClicked);
    }

    public void OnStartGameButtonClicked()
    {
        TransitionManager.Instance().Transition("Game", transitionSettings, 0);
    }

    private void OnQuitGameButtonClicked()
    {
        Application.Quit();
    }
}
