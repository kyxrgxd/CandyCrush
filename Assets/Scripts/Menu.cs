using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pauseMenuUI; // Link to pause menu
    public GameObject gameUI; // Gaming UI
    public GameObject settingsMenuUI; // Settings window
    public GameManager gameManager; // Link to GameManager
    
    private bool isPaused = false; // Checking if the game is paused

    // Starting the game
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene"); // Loading a game scene
    }
    
    

    // Game pause
    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        gameUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
    }

    // Resume the game
    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        gameUI.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
    }

    // Opening settings from the main menu
    public void OpenSettings()
    {
        settingsMenuUI.SetActive(true);
    }

    // Closing settings
    public void CloseSettings()
    {
        settingsMenuUI.SetActive(false);
    }
    

    // Exit to main menu
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Quitting the game
    public void ExitGame()
    {
        Debug.Log("Game Exited");
        Application.Quit();
    }
}
