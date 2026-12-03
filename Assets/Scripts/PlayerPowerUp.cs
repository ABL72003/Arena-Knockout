using UnityEngine;

// OpenAI Credit
public class PlayerPowerUp : MonoBehaviour
{
    public float growthPerCoin = 0.15f;
    public float pushIncreasePerCoin = 2f;

    public float maxScaleMultiplier = 2f;

    private Vector3 originalScale;
    private int coinsCollected = 0;

    private PlayerPush playerPush;

    void Start()
    {
        originalScale = transform.localScale;
        playerPush = GetComponent<PlayerPush>();
    }

    public void CollectCoin()
    {
        coinsCollected++;

        // Increase player size
        float multiplier = Mathf.Min(
            1f + coinsCollected * growthPerCoin,
            maxScaleMultiplier
        );

        transform.localScale =
            originalScale * multiplier;

        // Increase push strength
        if (playerPush != null)
        {
            playerPush.pushForce += pushIncreasePerCoin;
        }

        Debug.Log("Coins collected: " + coinsCollected);
    }
}