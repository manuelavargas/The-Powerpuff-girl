
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
            return;

        if (player.characterType == PlayerMovement.CharacterType.Patrick &&
            player.IsAttacking)
        {
            Destroy(gameObject);
        }
        else
        {
            player.Die();
        }
    }
}
