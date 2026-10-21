using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    private DifficultySettings difficultySettings;
    private float currentSpeed;
    private float difficultyTimer;

    private void Start()
    {
        difficultySettings = GameManager.Instance.GetDifficultySettings();

        currentSpeed = difficultySettings.startSpeed;

        GameManager.Instance.GameOver += ResetDifficulty;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver -= ResetDifficulty;
        }
    }

    private void Update()
    {
        difficultyTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(
            difficultyTimer / difficultySettings.difficultyTime
        );

        currentSpeed = Mathf.Lerp(
            difficultySettings.startSpeed,
            difficultySettings.maxSpeed,
            progress
        );
    }

    private void ResetDifficulty()
    {
        difficultyTimer = 0f;
        currentSpeed = difficultySettings.startSpeed;
    }

    public float GetObstacleSpeed()
    {
        return currentSpeed;
    }
}