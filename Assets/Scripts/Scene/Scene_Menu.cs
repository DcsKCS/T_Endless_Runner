using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Scene_Menu : MonoBehaviour
{
    [Header("Menu UI")]

    [Tooltip("Button used to start the game.")]
    [SerializeField] private Button startButton;

    [Tooltip("Button used to open the settings panel.")]
    [SerializeField] private Button settingsButton;

    [Tooltip("Button used to exit the game.")]
    [SerializeField] private Button exitButton;

    [Tooltip("Panel containing the game settings.")]
    [SerializeField] private GameObject settingsPanel;

    private void OnEnable()
    {
        startButton.onClick.AddListener(OnClickStart);
        settingsButton.onClick.AddListener(OnClickSettings);
        exitButton.onClick.AddListener(OnClickExit);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(OnClickStart);
        settingsButton.onClick.RemoveListener(OnClickSettings);
        exitButton.onClick.RemoveListener(OnClickExit);
    }

    private void Start()
    {
        StartCoroutine(Loading());
    }

    private IEnumerator Loading()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        GameManager.Instance.Loaded();
    }

    private void OnClickStart()
    {
        GameManager.Instance.LoadGameScene();
    }

    private void OnClickSettings()
    {
        settingsPanel.SetActive(true);
    }

    private void OnClickExit()
    {
        GameManager.Instance.QuitGame();
    }
}