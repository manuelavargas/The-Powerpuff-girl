
using UnityEngine;

public class AguaToxica : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
            player = other.GetComponentInParent<PlayerMovement>();

        if (player != null)
        {
            player.Die();
        }
    }
}
