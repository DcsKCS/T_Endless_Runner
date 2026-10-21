using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    private TextMeshProUGUI coinText;
    private TextMeshProUGUI highScoreText;

    private int highScore;
    private int coins;


    public void SetCoinText(TextMeshProUGUI text)
    {
        coinText = text;
        UpdateCoinText();
    }

    public void SetHighScoreText(TextMeshProUGUI text)
    {
        highScoreText = text;

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        highScoreText.text = "High Score: " + highScore;
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateCoinText();
    }

    private void UpdateCoinText()
    {
        if (coinText == null)
            return;

        coinText.text = coins.ToString();
    }

    public void UpdateHighScore()
    {
        if (coins <= highScore)
            return;

        highScore = coins;

        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();

        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    public void ResetCoins()
    {
        coins = 0;
        UpdateCoinText();
    }
}