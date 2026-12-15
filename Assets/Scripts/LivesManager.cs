
using UnityEngine;

// OpenAI Credit
public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance { get; private set; }

    [Header("Lives Settings")]
    public int startingLives = 3;
    public int currentLives;

    void Awake()
    {
        // Prevent duplicate LivesManagers
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep this object between scenes
        DontDestroyOnLoad(gameObject);

        currentLives = startingLives;
    }

    public void LoseLife()
    {
        currentLives = Mathf.Max(0, currentLives - 1);

        Debug.Log("Lives remaining: " + currentLives);
    }

    public void ResetLives()
    {
        currentLives = startingLives;

        Debug.Log("Lives reset to: " + currentLives);
    }
}