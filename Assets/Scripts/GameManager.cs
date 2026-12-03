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

    public void AddScore()
        {
            score++;
            scoreText.text = score.ToString();
        }

        public void AddCoin()
        {
            coins++;
            score++;
            scoreText.text = score.ToString();
            if (coinsText != null)
            {
                coinsText.text = coins.ToString();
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
    