using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject shopPanel;
    public GameObject pauseMenuPanel;
    public GameObject gameplayHUD;

    void Start()
    {
        Time.timeScale = 0f;

        mainMenuPanel.SetActive(true);
        shopPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameplayHUD.SetActive(false);
    }

    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);
        gameplayHUD.SetActive(true);
        Time.timeScale = 1f;
    }

    public void OpenShop()
    {
        mainMenuPanel.SetActive(false);
        shopPanel.SetActive(true);
    }

    
    public void CloseShop()
    {
        shopPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}