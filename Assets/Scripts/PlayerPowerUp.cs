using UnityEngine;

// OpenAI Credit
public class PlayerPowerUp : MonoBehaviour
{
    [Header("Growth Settings")]
    public float growthPerCoin = 0.15f;
    public int maxGrowthCoins = 3;

    [Header("Push Settings")]
    public float pushIncreasePerCoin = 2f;

    private Vector3 originalScale;
    private int coinsCollected = 0;

    private PlayerPush playerPush;

    void Start()
    {
        // Save the player's original size
        originalScale = transform.localScale;

        // Get the player's push component
        playerPush = GetComponent<PlayerPush>();
    }

    public void CollectCoin()
    {
        // Count every coin collected
        coinsCollected++;

        // Only the first 3 coins increase player size
        int growthCoins = Mathf.Min(
            coinsCollected,
            maxGrowthCoins
        );

        // Calculate the capped size multiplier
        float multiplier =
            1f + growthCoins * growthPerCoin;

        // Apply the capped growth
        transform.localScale =
            originalScale * multiplier;

        // Every coin still increases pushing strength
        if (playerPush != null)
        {
            playerPush.pushForce += pushIncreasePerCoin;
        }

        Debug.Log(
            "Coins collected: " + coinsCollected +
            " | Growth multiplier: " + multiplier
        );
    }
}