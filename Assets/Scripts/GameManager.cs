
using UnityEngine;
using TMPro;

// OpenAI Credit
public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingAttempts = 3;
    public float survivalTime = 60f;

    [Header("UI")]
    public TMP_Text attemptsText;
    public TMP_Text statusText;
    public TMP_Text timerText;
    public TMP_Text coinsText;
    public TMP_Text enemiesText;

    [Header("Enemy Settings")]
    public int totalEnemies = 10;

    private int currentAttempts;
    private int coinsCollected = 0;
    private int enemiesRemaining = 10;
    private float timeRemaining;

    public bool isPlaying = true;

    void Start()
    {
        currentAttempts = startingAttempts;
        timeRemaining = survivalTime;
        enemiesRemaining = totalEnemies;
        coinsCollected = 0;
        isPlaying = true;

        if (statusText != null)
            statusText.text = "";

        UpdateUI();
    }

    void Update()
    {
        if (!isPlaying)
            return;

        timeRemaining -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text =
                "Survive: " +
                Mathf.CeilToInt(
                    Mathf.Max(0f, timeRemaining)
                ) + "s";
        }

        if (timeRemaining <= 0f)
        {
            WinGame();
        }
    }

    public void CollectCoin()
    {
        if (!isPlaying)
            return;

        coinsCollected++;
        UpdateUI();
    }

    public void EnemyEliminated()
    {
        if (!isPlaying)
            return;

        enemiesRemaining =
            Mathf.Max(0, enemiesRemaining - 1);

        UpdateUI();

        if (enemiesRemaining == 0)
        {
            WinGame();
        }
    }

    public void LoseAttempt()
    {
        if (!isPlaying)
            return;

        currentAttempts--;
        UpdateUI();

        if (currentAttempts <= 0)
        {
            LoseGame();
        }
    }

    void UpdateUI()
    {
        if (attemptsText != null)
        {
            attemptsText.text =
                "Attempts: " + currentAttempts;
        }

        if (coinsText != null)
        {
            coinsText.text =
                "Coins Collected: " + coinsCollected;
        }

        if (enemiesText != null)
        {
            enemiesText.text =
                "Enemies Remaining: " + enemiesRemaining;
        }

        if (timerText != null)
        {
            timerText.text =
                "Survive: " +
                Mathf.CeilToInt(timeRemaining) + "s";
        }
    }

    public void WinGame()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (statusText != null)
            statusText.text = "YOU WIN!";
    }

    public void LoseGame()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (statusText != null)
            statusText.text = "GAME OVER";
    }
}