using EasyTransition;
using UnityEngine;
using UnityEngine.UI;

public class LoseScene : MonoBehaviour
{
    [SerializeField] TransitionSettings transitionSettings;
    [SerializeField] Button retryButton;
    [SerializeField] Button mainMenuButton;

    private void Start()
    {
        retryButton.onClick.AddListener(OnRetryButtonClicked);
        mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
    }

    public void OnRetryButtonClicked()
    {
        TransitionManager.Instance().Transition("Game", transitionSettings, 0);
    }

    public void OnMainMenuButtonClicked()
    {
        TransitionManager.Instance().Transition("MainMenu", transitionSettings, 0);
    }

}
