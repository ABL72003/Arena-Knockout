
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

// OpenAI Credit
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float survivalTime = 30f;

    [Header("UI")]
    public TMP_Text livesText;
    public TMP_Text statusText;
    public TMP_Text timerText;
    public TMP_Text coinsText;

    [Header("Level Settings")]
    public float transitionDelay = 2f;
    public string mainMenuScene = "MainMenu";

    [Header("Level Introduction")]
    public float countdownDuration = 5f;
    public GameObject introPanel;
    public TMP_Text countdownText;
    public TMP_Text instructionsText;

    [TextArea(2, 5)]
    public string levelInstructions =
        "WASD to move | F to push enemies\n" +
        "Collect all coins or survive the timer!\n" +
        "Avoid falling off the arena!";

    private int coinsCollected;
    private int totalCoins;

    private float timeRemaining;

    public bool isPlaying = false;

    void Start()
    {
        // Create LivesManager if testing a level directly
        if (LivesManager.Instance == null)
        {
            GameObject livesObject =
                new GameObject("LivesManager");

            livesObject.AddComponent<LivesManager>();
        }

        coinsCollected = 0;
        timeRemaining = survivalTime;

        isPlaying = false;

        // Count the coins in this level
        totalCoins =
            FindObjectsByType<Collectible>(
                FindObjectsSortMode.None
            ).Length;

        if (statusText != null)
            statusText.text = "";

        UpdateUI();

        StartCoroutine(LevelIntroduction());
    }

    IEnumerator LevelIntroduction()
    {
        // Pause gameplay during introduction
        Time.timeScale = 0f;

        if (introPanel != null)
            introPanel.SetActive(true);

        if (instructionsText != null)
            instructionsText.text = levelInstructions;

        float remaining = countdownDuration;

        while (remaining > 0f)
        {
            if (countdownText != null)
            {
                countdownText.text =
                    Mathf.CeilToInt(remaining).ToString();
            }

            yield return null;

            remaining -= Time.unscaledDeltaTime;
        }

        if (countdownText != null)
            countdownText.text = "GO!";

        yield return new WaitForSecondsRealtime(0.5f);

        if (introPanel != null)
            introPanel.SetActive(false);

        Time.timeScale = 1f;

        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            WinGame();
        }

        UpdateUI();
    }

    public void CollectCoin()
    {
        if (!isPlaying)
            return;

        coinsCollected++;

        UpdateUI();

        // Win by collecting every coin
        if (totalCoins > 0 &&
            coinsCollected >= totalCoins)
        {
            WinGame();
        }
    }

    // Kept for compatibility with enemy scripts
    public void EnemyEliminated()
    {
        // Enemies spawn indefinitely.
        // No remaining-enemy counter is needed.
    }

    // Kept for compatibility with HazardZone
    public void LoseAttempt()
    {
        if (!isPlaying)
            return;

        LivesManager.Instance.LoseLife();

        UpdateUI();

        if (LivesManager.Instance.currentLives <= 0)
        {
            LoseGame();
        }
    }

    void UpdateUI()
    {
        if (livesText != null)
        {
            livesText.text =
                "Lives: " +
                LivesManager.Instance.currentLives;
        }

        if (coinsText != null)
        {
            coinsText.text =
                "Coins Collected: " +
                coinsCollected + "/" + totalCoins;
        }

        if (timerText != null)
        {
            timerText.text =
                "Survive: " +
                Mathf.CeilToInt(
                    Mathf.Max(0f, timeRemaining)
                ) + "s";
        }
    }

    public void WinGame()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (statusText != null)
            statusText.text = "LEVEL COMPLETE!";

        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(
            transitionDelay
        );

        int nextIndex =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex <
            SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene(mainMenuScene);
        }
    }

    public void LoseGame()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (statusText != null)
            statusText.text = "GAME OVER";

        StartCoroutine(ReturnToMenu());
    }

    IEnumerator ReturnToMenu()
    {
        yield return new WaitForSecondsRealtime(
            transitionDelay
        );

        SceneManager.LoadScene(mainMenuScene);
    }

    void OnDestroy()
    {
        // Ensure the next scene isn't left paused
        Time.timeScale = 1f;
    }
}