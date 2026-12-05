
using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public PlayerMovement.CharacterType characterAllowed;

    private bool alreadyTriggered = false;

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

        if (!GameManager.Instance.AllObjectsCollected())
            return;

        alreadyTriggered = true;

        if (characterAllowed == PlayerMovement.CharacterType.Bob)
        {
            GameManager.Instance.BobReachedDoor();
        }
        else if (characterAllowed == PlayerMovement.CharacterType.Patrick)
        {
            GameManager.Instance.PatrickReachedDoor();
        }

        player.gameObject.SetActive(false);
    }
}
