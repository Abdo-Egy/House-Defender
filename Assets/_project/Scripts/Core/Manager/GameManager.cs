using EasyTransition;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] TransitionSettings transitionSettings;

    bool isGameOver;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideMouse(true);
    }
    public void GameOver()
    {
        if(isGameOver) return;
        isGameOver = true;

        TransitionManager.Instance().Transition("Lose", transitionSettings, 0);
        HideMouse(false);
    }

    public void GameWin()
    {
        TransitionManager.Instance().Transition("Win", transitionSettings, 0);
        HideMouse(false);
    }

    void HideMouse(bool hide)
    {
        Cursor.lockState = hide ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !hide;
    }
}
