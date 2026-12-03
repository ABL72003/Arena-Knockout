
using UnityEngine;

public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUp powerUp =
                other.GetComponent<PlayerPowerUp>();

            if (powerUp != null)
            {
                powerUp.CollectCoin();
                Debug.Log("Coin collected! Player upgraded.");

                gameObject.SetActive(false);
            }
        }
    }
}