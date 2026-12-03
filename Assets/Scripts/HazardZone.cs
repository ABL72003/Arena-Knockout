using UnityEngine;

// OpenAI Credit
public class HazardZone : MonoBehaviour
{
    public GameManager gameManager;
    public Transform resetPoint;

    void OnTriggerEnter(Collider other)
    {
        if (gameManager == null || !gameManager.isPlaying)
            return;

        // PLAYER FALLS OFF
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Fell Off!");

            gameManager.LoseAttempt();

            if (gameManager.isPlaying && resetPoint != null)
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                    rb.position = resetPoint.position;
                }
                else
                {
                    other.transform.position = resetPoint.position;
                }
            }
        }

        // ENEMY FALLS OFF
        else if (other.CompareTag("Enemy"))
        {
            Debug.Log("Enemy Eliminated!");

            // Update enemy counter
            gameManager.EnemyEliminated();

            // Remove enemy from scene
            Destroy(other.gameObject);
        }
    }
}