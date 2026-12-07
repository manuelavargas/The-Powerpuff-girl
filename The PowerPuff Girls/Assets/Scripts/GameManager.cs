
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public TextMeshProUGUI counterText;
    public TextMeshProUGUI timerText;

    public GameObject panelVitoria;
    public GameObject panelDerrota;

    public string menuSceneName;
    public string nextLevelName = "Level02";

    public GameObject bobDoorOpen;
    public GameObject bobDoorClosed;
    public GameObject patrickDoorOpen;
    public GameObject patrickDoorClosed;

    public GameObject bobDoorBlock;
    public GameObject patrickDoorBlock;

    public int totalSpatulas = 3;
    public int totalBurgers = 3;

    private int spatulasCollected = 0;
    private int burgersCollected = 0;

    public float timeRemaining = 60f;
    public bool timerEnabled = false;

    private bool gameFinished = false;
    private bool doorsUnlocked = false;

    private bool bobReachedDoor = false;
    private bool patrickReachedDoor = false;

    private void Start()
    {
        Time.timeScale = 1f;

        UpdateCounter();
        UpdateTimer();

        if (panelVitoria != null)
            panelVitoria.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);
    }

    private void Update()
    {
        if (gameFinished || !timerEnabled)
            return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimer();
        }
        else
        {
            timeRemaining = 0;
            UpdateTimer();
            TimeUp();
        }
    }

    private void UpdateTimer()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text = $"{minutes:00}:{remainingSeconds:00}";
    }

    private void TimeUp()
    {
        ShowDefeatPanel();
    }

    public void FreezeOtherPlayer(PlayerMovement deadPlayer)
    {
        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>();

        foreach (PlayerMovement player in players)
        {
            if (player != deadPlayer)
                player.LockControls();
        }
    }

    public void ShowDefeatPanel()
    {
        if (gameFinished)
            return;

        gameFinished = true;
        timerEnabled = false;

        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>();

        foreach (PlayerMovement player in players)
            player.LockControls();

        Time.timeScale = 0f;

        if (panelDerrota != null)
            panelDerrota.SetActive(true);

        Debug.Log("JOGO PERDIDO!");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Debug.Log("BOTÃO MENU FOI CLICADO!");

        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(menuSceneName))
        {
            SceneManager.LoadScene(menuSceneName);
        }
        else
        {
            Debug.LogError("Defina o nome da cena do menu no GameManager.");
        }
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelName);
    }

    public void CollectSpatula()
    {
        if (gameFinished)
            return;

        spatulasCollected++;
        UpdateCounter();
        CheckAllCollected();
    }

    public void CollectBurger()
    {
        if (gameFinished)
            return;

        burgersCollected++;
        UpdateCounter();
        CheckAllCollected();
    }

    private void UpdateCounter()
    {
        if (counterText == null)
            return;

        counterText.text =
            "ESPATULAS: " + spatulasCollected + "/" + totalSpatulas +
            "        HAMBURGUERES: " + burgersCollected + "/" + totalBurgers;
    }

    private void CheckAllCollected()
    {
        if (!AllObjectsCollected() || doorsUnlocked)
            return;

        doorsUnlocked = true;

        if (bobDoorBlock != null)
            bobDoorBlock.SetActive(false);

        if (patrickDoorBlock != null)
            patrickDoorBlock.SetActive(false);
    }

    public bool AllObjectsCollected()
    {
        return spatulasCollected >= totalSpatulas &&
               burgersCollected >= totalBurgers;
    }

    public bool IsGameFinished()
    {
        return gameFinished;
    }

    public void BobReachedDoor()
    {
        if (bobReachedDoor || !AllObjectsCollected())
            return;

        bobReachedDoor = true;

        if (bobDoorOpen != null)
            bobDoorOpen.SetActive(false);

        if (bobDoorClosed != null)
            bobDoorClosed.SetActive(true);

        CheckLevelComplete();
    }

    public void PatrickReachedDoor()
    {
        if (patrickReachedDoor || !AllObjectsCollected())
            return;

        patrickReachedDoor = true;

        if (patrickDoorOpen != null)
            patrickDoorOpen.SetActive(false);

        if (patrickDoorClosed != null)
            patrickDoorClosed.SetActive(true);

        CheckLevelComplete();
    }

    private void CheckLevelComplete()
    {
        if (!AllObjectsCollected())
            return;

        if (!bobReachedDoor || !patrickReachedDoor)
            return;

        if (gameFinished)
            return;

        gameFinished = true;
        timerEnabled = false;

        Time.timeScale = 0f;

        if (panelVitoria != null)
            panelVitoria.SetActive(true);

        Debug.Log("FASE CONCLUÍDA!");
    }
}
