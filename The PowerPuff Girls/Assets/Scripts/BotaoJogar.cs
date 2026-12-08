
using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoJogar : MonoBehaviour
{
    public void Jogar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level01");
    }
}
