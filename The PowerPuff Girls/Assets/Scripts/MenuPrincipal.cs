
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Jogar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Instructions");
    }
}
