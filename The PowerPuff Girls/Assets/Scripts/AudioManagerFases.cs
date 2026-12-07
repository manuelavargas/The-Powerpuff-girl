
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManagerFases : MonoBehaviour
{
    private static AudioManagerFases instance;

    [Header("Nome da cena do menu")]
    public string menuSceneName = "Menu";

    private AudioSource audioSource;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("AudioSource não encontrado!");
            return;
        }

        audioSource.playOnAwake = false;
        audioSource.loop = true;

        audioSource.Stop();
        audioSource.Play();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == menuSceneName)
        {
            Destroy(gameObject);
            return;
        }

        audioSource.Stop();
        audioSource.Play();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (instance == this)
            instance = null;
    }
}
