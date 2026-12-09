
using UnityEngine;
//openia
public class ForceBumper : MonoBehaviour
{
    public float launchForce = 20f;
    public float upwardForce = 2f;

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Pylon collided with: " + collision.gameObject.name);

        PlayerController player =
            collision.collider.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();

        if (playerRb == null || playerRb.isKinematic)
            return;

        Vector3 direction =
            playerRb.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        direction.Normalize();

        player.ApplyKnockback(direction, launchForce);

        playerRb.AddForce(
            Vector3.up * upwardForce,
            ForceMode.Impulse
        );

        Debug.Log("Pylon successfully pushed player!");
    }
}