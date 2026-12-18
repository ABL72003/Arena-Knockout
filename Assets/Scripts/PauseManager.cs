
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// OpenAI Credit
public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Game Manager")]
    public GameManager gameManager;

    private bool isPaused = false;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else if (gameManager != null &&
                     gameManager.isPlaying)
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isPaused ||
            gameManager == null ||
            !gameManager.isPlaying)
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    // Return to the Main Menu
    public void ReturnToMainMenu()
    {
        // Unpause before switching scenes
        Time.timeScale = 1f;
        isPaused = false;

        // Hide the pause menu
        if (pausePanel != null)
            pausePanel.SetActive(false);

        // Load the Main Menu scene
        SceneManager.LoadScene("MainMenu");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}