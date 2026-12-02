
using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public PlayerMovement.CharacterType characterAllowed;

    private bool alreadyTriggered = false;
    private bool patrickStopped = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (alreadyTriggered)
            return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();

        if (player == null)
            player = other.GetComponentInParent<PlayerMovement>();

        if (player == null)
            return;

        if (player.characterType != characterAllowed)
            return;

        if (GameManager.Instance == null)
            return;

        // Somente Patrick para ao encostar na porta rosa.
        if (characterAllowed == PlayerMovement.CharacterType.Patrick
            && !patrickStopped)
        {
            patrickStopped = true;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
            }

            Animator animator = player.GetComponent<Animator>();

            if (animator != null)
            {
                animator.speed = 0f;
            }
        }

        // Aguarda todos os objetos serem coletados.
        if (!GameManager.Instance.AllObjectsCollected())
            return;

        alreadyTriggered = true;

        if (characterAllowed == PlayerMovement.CharacterType.Bob)
        {
            GameManager.Instance.BobReachedDoor();
        }
        else
        {
            GameManager.Instance.PatrickReachedDoor();
        }

        player.gameObject.SetActive(false);
    }
}
