
using UnityEngine;
using UnityEngine.SceneManagement;

// OpenAI Credit
public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject howToPlayPanel;

    void Start()
    {
        Time.timeScale = 1f;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    public void StartGame()
    {
        // Start every new game with 3 lives
        if (LivesManager.Instance == null)
        {
            GameObject livesObject =
                new GameObject("LivesManager");

            livesObject.AddComponent<LivesManager>();
        }

        LivesManager.Instance.ResetLives();

        SceneManager.LoadScene("MainScene");
    }

    public void ShowInstructions()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    public void HideInstructions()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Astro Knockout");

        Application.Quit();
    }
}