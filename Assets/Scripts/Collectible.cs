
using UnityEngine;
//OPENAI credit
public class Collectible : MonoBehaviour
{
    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerPowerUp powerUp =
            other.GetComponentInParent<PlayerPowerUp>();

        if (powerUp == null)
            return;

        GameManager gameManager =
            FindFirstObjectByType<GameManager>();

        if (gameManager == null || !gameManager.isPlaying)
            return;

        collected = true;

        // Upgrade the player
        powerUp.CollectCoin();

        // Update the coin scoreboard
        gameManager.CollectCoin();

        Debug.Log("Coin collected! Player upgraded and UI updated.");

        // Remove the coin
        gameObject.SetActive(false);
    }
}