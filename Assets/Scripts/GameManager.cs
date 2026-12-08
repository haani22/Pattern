using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int score = 0;
    public int coins = 0;
    public TMP_Text scoreText;
    public TMP_Text coinsText;
    public GameObject gameOverPanel;

    private const string COIN_KEY = "TotalCoins";
    void Start()
    {
        coins = PlayerPrefs.GetInt(COIN_KEY, 0);
        UpdateCoinUI();

        if (DifficultyManager.Instance != null)
        {
            DifficultyManager.Instance.ResetDifficulty();
        }
    }

    public void AddScore()
        {
            score++;
            scoreText.text = score.ToString();

            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.UpdateDifficulty(score);
            }
        }

        public void AddCoin()
        {
            coins++;
            PlayerPrefs.SetInt(COIN_KEY, coins);
            PlayerPrefs.Save();
            UpdateCoinUI();
        }
        public bool SpendCoins(int cost)
        {
            if (coins>= cost)
            {
                coins -= cost;
                PlayerPrefs.SetInt(COIN_KEY, coins);
                PlayerPrefs.Save();
                UpdateCoinUI();
                return true;
            }
            return false;
        }
            void UpdateCoinUI()
        {
            if (coinsText != null)
            {
                coinsText.text = "COINS: " + coins;
            }
        }

        public void GameOver()
        {
            gameOverPanel.SetActive (true);
            Time.timeScale = 0f;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
} 