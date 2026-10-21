using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;

public class Scene_Game : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(loading());
    }
    private void OnEnable()
    {
        GameManager.Instance.InputActions.UI.ESC.performed += OnPressESC;
        GameManager.Instance.PauseGame += OnPauseGame;
        GameManager.Instance.ResumeGame += OnResumeGame;
        GameManager.Instance.GameOver += OnGameOver;
        RestartButton.onClick.AddListener(OnClickRestart);
        settingsButton.onClick.AddListener(OnClickSettings);
        ResumeButton.onClick.AddListener(OnClickResume);
        BackHomeButton.onClick.AddListener(OnClickBackHome);
    }

    private void OnDisable()
    {
        GameManager.Instance.InputActions.UI.ESC.performed -= OnPressESC;
        GameManager.Instance.PauseGame -= OnPauseGame;
        GameManager.Instance.ResumeGame -= OnResumeGame;
        GameManager.Instance.GameOver -= OnGameOver;
        RestartButton.onClick.RemoveListener(OnClickRestart);
        settingsButton.onClick.RemoveListener(OnClickSettings);
        ResumeButton.onClick.RemoveListener(OnClickResume);
        BackHomeButton.onClick.RemoveListener(OnClickBackHome);
    }
    //=======================================GamePlay=======================================
    [Header("GamePlay")]

    [Tooltip("Pattern pool used to create and manage obstacle patterns.")]
    [SerializeField] private PatternPool PatternPool;

    [Tooltip("UI text displaying the current coin count.")]
    [SerializeField] private TextMeshProUGUI coinText;

    [Tooltip("UI text displaying the player's high score.")]
    [SerializeField] private TextMeshProUGUI highScoreText;
    private IEnumerator loading()
    {
        GameManager.Instance.InputActions.Player.Disable();
        GameManager.Instance.InputActions.UI.Disable();
        StartCountPanel.SetActive(false);
        yield return null;
        OverPanelPrepare();
        GameManager.Instance.SetCoinText(coinText);
        yield return null;
        GameManager.Instance.SetHighScoreText(highScoreText);
        yield return null;
        yield return StartCoroutine(PatternPool.InitializePool());
        GameManager.Instance.Loaded();
        yield return null;
        yield return StartCoroutine(Countdown());
        GameManager.Instance.InputActions.Player.Enable();
        GameManager.Instance.InputActions.UI.Enable();
        PatternPool.SpawnFirstPattern();
    }


    //=======================================UI=======================================
    [Header("UI")]

    [Tooltip("Animator controlling pause and resume UI animations.")]
    [SerializeField] private Animator gameUIAnimator;

    [Tooltip("Button used to restart the current game.")]
    [SerializeField] private Button RestartButton;

    [Tooltip("Panel containing audio and gameplay settings.")]
    [SerializeField] private GameObject settingsPanel;

    [Tooltip("Button used to open the settings panel.")]
    [SerializeField] private Button settingsButton;

    [Tooltip("Button used to resume the game.")]
    [SerializeField] private Button ResumeButton;

    [Tooltip("Button used to return to the main menu.")]
    [SerializeField] private Button BackHomeButton;

    public void OnClickRestart()
    {
        GameManager.Instance.Restart();
    }
    public void OnClickSettings()
    {
        settingsPanel.SetActive(true);
    }
    public void OnClickResume()
    {
        OnOffGame();
    }

    public void OnClickBackHome()
    {
        GameManager.Instance.LoadMenuScene();
    }
    private void OnPressESC(InputAction.CallbackContext context)
    {
        OnOffGame();
    }
    private void OnOffGame()
    {
        if (GameManager.Instance.IsPaused)
        {
            GameManager.Instance.Resume();
        }
        else
        {
            GameManager.Instance.Pause();
        }
    }
    private void OnPauseGame()
    {
        gameUIAnimator.SetTrigger("Pause");
    }
    private void OnResumeGame()
    {
        gameUIAnimator.SetTrigger("Resume");
    }


    /*=======================================Game Start=======================================*/
    [Header("Game Start")]

    [Tooltip("Panel displaying the countdown before gameplay starts.")]
    [SerializeField] private GameObject StartCountPanel;
    private IEnumerator Countdown()
    {
        StartCountPanel.SetActive(true);
        yield return new WaitForSecondsRealtime(3.1f);
        StartCountPanel.SetActive(false);
    }


    /*=======================================Game Over=======================================*/
    [Header("Game Over")]

    [Tooltip("Panel displayed when the player loses.")]
    [SerializeField] private GameObject GameOverPanel;
    private void OverPanelPrepare()
    {
        GameOverPanel.SetActive(false);
        GameOverPanel.transform.localScale = Vector3.zero;
    }
    public void OnGameOver()
    {
        GameOverPanel.SetActive(true);
        OnPauseGame();
        StartCoroutine(ScaleInOverPanelCoroutine(0.5f));
    }
    private IEnumerator ScaleInOverPanelCoroutine(float duration)
    {
        float time = 0f;

        GameOverPanel.transform.localScale = Vector3.zero;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float t = time / duration;
            t = 1f - Mathf.Pow(1f - t, 3f);

            GameOverPanel.transform.localScale = Vector3.Lerp(
                Vector3.zero,
                Vector3.one,
                t
            );

            yield return null;
        }

        GameOverPanel.transform.localScale = Vector3.one;
    }
}
