using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        inputActions = new PlayerInputActions();
    }
    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
    private void Start()
    {
        inputActions.Player.Enable();
        StartCoroutine(BGMDelay());
    }
    private IEnumerator BGMDelay()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        PlayBGM();
    }

    /*=======================================Game State Management=======================================*/
    private bool isGameOver;
    private bool isResuming;
    public bool IsPaused { get; private set; }
    public event Action PauseGame;
    public event Action ResumeGame;
    public event Action GameOver;
    public void OnGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        IsPaused = false;
        isResuming = false;
        GameOver?.Invoke();
        inputActions.Player.Disable();

        Time.timeScale = 0f;

        Debug.Log("GAME OVER");
    }
    public void Pause()
    {
        if (IsPaused || isResuming)
            return;

        IsPaused = true;

        inputActions.Player.Disable();
        Time.timeScale = 0f;

        PauseGame?.Invoke();
    }
    public void Resume()
    {
        if (!IsPaused || isResuming)
            return;

        StartCoroutine(ResumeDelay(0.5f));
    }
    private IEnumerator ResumeDelay(float delay)
    {
        isResuming = true;
        ResumeGame?.Invoke();
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 1f;
        inputActions.Player.Enable();
        IsPaused = false;
        isResuming = false;
        Debug.Log("GAME RESUMED");
    }
    public void Restart()
    {
        isGameOver = false;
        IsPaused = false;
        isResuming = false;
        LoadGameScene();
    }


    /*=======================================Player Management=======================================*/
    [Header("Player")]

    [Tooltip("Sound played when the player jumps.")]
    [SerializeField] private AudioClip jumpSound;

    [Tooltip("Upward force applied when the player jumps.")]
    [SerializeField, Min(0f)] private float jumpForce = 10f;

    [Tooltip("Maximum number of jumps the player can perform before landing.")]
    [SerializeField, Min(1)] private int maxJumpCount = 2;
    public PlayerStats GetPlayerStats()
    {
        return new PlayerStats(jumpSound, jumpForce, maxJumpCount);
    }

    /*=======================================Difficulty Management=======================================*/
    [Header("Difficulty")]
    [SerializeField] private DifficultyManager difficultyManager;
    [Tooltip("Obstacle speed when the game starts.")]
    [SerializeField, Min(0f)]
    private float startSpeed = 5f;

    [Tooltip("Maximum obstacle speed.")]
    [SerializeField, Min(0f)]
    private float maxSpeed = 15f;

    [Tooltip("Time in seconds to reach maximum speed.")]
    [SerializeField, Min(0f)]
    private float difficultyTime = 60f;


    public DifficultySettings GetDifficultySettings()
    {
        return new DifficultySettings(startSpeed, maxSpeed, difficultyTime);
    }
    public float GetObstacleSpeed()
    {
        return difficultyManager.GetObstacleSpeed();
    }


    /*=======================================Pattern Management=======================================*/
    [Header("Pattern")]

    [Tooltip("Pattern prefabs that can be spawned during GAME. Do not leave empty elements.")]
    [SerializeField] private GameObject[] patternPrefabs;

    [Tooltip("Number of instances created for each pattern type.")]
    [SerializeField, Min(1)] private int poolSizePerType = 3;

    [Tooltip("X position where the first pattern start from PatternPool pivot.")]
    [SerializeField] private float firstSpawnX = 12f;

    [Tooltip("X position that triggers spawning the next pattern.")]
    [SerializeField] private float spawnTriggerX = 8f;

    [Tooltip("Horizontal distance between consecutive patterns.")]
    [SerializeField, Min(0f)] private float patternGap = 2f;
    [Tooltip("X position where the pattern reset from PatternPool pivot.")]
    [SerializeField] private float endPointX = -10f;

    public PatternSettings GetPatternSettings()
    {
        return new PatternSettings(
            patternPrefabs,
            poolSizePerType,
            firstSpawnX,
            spawnTriggerX,
            patternGap
        );
    }
    public float GetEndPoint()
    {
        return endPointX;
    }
    /*=======================================Audio Management=======================================*/
    [Header("Audio")]
    [SerializeField] private AudioManager audioManager;
    [Tooltip("Sound played when the player loses the game.")]
    [SerializeField] private AudioClip gameOverSFX;

    [Tooltip("How the background music is played.")]
    [SerializeField] private BGMPlayMode bgmPlayMode;

    [Tooltip("List of background music tracks used during GAME.")]
    [SerializeField] private AudioClip[] bgmPlaylist;

    public AudioSettings GetAudioSettings()
    {
        return new AudioSettings(
            gameOverSFX,
            bgmPlayMode,
            bgmPlaylist
        );
    }
    public void SetAudioManager(AudioManager audioManager)
    {
        this.audioManager = audioManager;
    }
    public void PlaySFX(AudioClip clip)
    {
        audioManager.PlaySFX(clip);
    }
    public void PlayBGM()
    {
        audioManager.PlayBGM();
    }
    public void StopMusic()
    {
        audioManager.StopMusic();
    }
    public void SetMasterVolume(float value)
    {
        audioManager.SetMasterVolume(value);
    }
    public void SetBGMVolume(float value)
    {
        audioManager.SetBGMVolume(value);
    }
    public void SetSFXVolume(float value)
    {
        audioManager.SetSFXVolume(value);
    }


    /*=======================================Load Management=======================================*/
    [Header("Load")]
    [SerializeField] private LoadManager loadManager;
    public event Action OnGameLoaded;

    public void LoadMenuScene()
    {
        IsPaused = false;
        isResuming = false;
        loadManager.LoadMenuScene();      
    }
    public void LoadGameScene()
    {
        if (isGameOver)
        {
            isGameOver = false;
        }
        loadManager.LoadGameScene();
    }
    public void Loaded()
    {
        loadManager.turnOffLoadingScene();
        OnGameLoaded?.Invoke();
    }
    public void QuitGame()
    {
        Application.Quit();
    }


    /*=======================================Coin Management=======================================*/
    [Header("Coins")]
    [SerializeField] private CoinManager coinManager;
    public void SetCoinManager(CoinManager coinManager)
    {
        this.coinManager = coinManager;
    }
    public void SetCoinText(TextMeshProUGUI text)
    {
        coinManager.SetCoinText(text);
    }
    public void SetHighScoreText(TextMeshProUGUI text)
    {
        coinManager.SetHighScoreText(text);
    }
    public void AddCoin(int value)
    {
        coinManager.AddCoin(value);
    }
    public void ResetCoins()
    {
        coinManager.ResetCoins();
    }

    /*=======================================InputAction Management=======================================*/
    private PlayerInputActions inputActions;
    public PlayerInputActions InputActions => inputActions;
}
public class PlayerStats
{
    public AudioClip jumpSound;
    public float jumpForce;
    public int maxJumpCount;

    public PlayerStats(
        AudioClip jumpSound,
        float jumpForce,
        int maxJumpCount)
    {
        this.jumpSound = jumpSound;
        this.jumpForce = jumpForce;
        this.maxJumpCount = maxJumpCount;
    }
}
public class DifficultySettings
{
    public float startSpeed;
    public float maxSpeed;
    public float difficultyTime;
    public DifficultySettings
    (
         float startSpeed,
         float maxSpeed,
         float difficultyTime
    )
    {
        this.startSpeed = startSpeed;
        this.maxSpeed = maxSpeed;
        this.difficultyTime = difficultyTime;
    }
}
public class AudioSettings
{
    public AudioClip gameOverSFX;
    public BGMPlayMode bgmPlayMode;
    public AudioClip[] bgmPlaylist;
    public AudioSettings(
         AudioClip gameOverSFX,
         BGMPlayMode bgmPlayMode,
         AudioClip[] bgmPlaylist
    )
    {
        this.gameOverSFX = gameOverSFX;
        this.bgmPlayMode = bgmPlayMode;
        this.bgmPlaylist = bgmPlaylist;
    }
}
public class PatternSettings
{
    public GameObject[] patternPrefabs;
    public int poolSizePerType;
    public float firstSpawnX;
    public float spawnTriggerX;
    public float patternGap;
    public PatternSettings(
         GameObject[] patternPrefabs,
         int poolSizePerType,
         float firstSpawnX,
         float spawnTriggerX,
         float patternGap
    )
    {
        this.patternPrefabs = patternPrefabs;
        this.poolSizePerType = poolSizePerType;
        this.firstSpawnX = firstSpawnX;
        this.spawnTriggerX = spawnTriggerX;
        this.patternGap = patternGap;
    }
}