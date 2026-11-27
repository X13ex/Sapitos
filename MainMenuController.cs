
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Painéis")]
    public GameObject mainMenuPanel;
    public GameObject creditsPanel;
    public GameObject gameOverPanel;

    [Header("Configurações")]
    public string firstLevelScene = "Cenario01";

    void Start()
    {
        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(firstLevelScene);
    }

    public void OpenCredits()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void OpenGameOver()
    {
        mainMenuPanel.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    public void CloseGameOver()
    {
        gameOverPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
