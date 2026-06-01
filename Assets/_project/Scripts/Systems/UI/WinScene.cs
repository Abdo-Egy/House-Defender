using EasyTransition;
using UnityEngine;
using UnityEngine.UI;

public class WinScene : MonoBehaviour
{
    [SerializeField] TransitionSettings transitionSettings;
    [SerializeField] Button mainMenuButton;

    private void Start()
    {
        mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
    }

    public void OnMainMenuButtonClicked()
    {
        TransitionManager.Instance().Transition("MainMenu", transitionSettings, 0);
    }
}
