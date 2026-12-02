
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    // UI
    public TextMeshProUGUI counterText;
    public TextMeshProUGUI timerText;
    public GameObject panelVitoria;

    // PORTAS
    public GameObject bobDoorOpen;
    public GameObject bobDoorClosed;
    public GameObject patrickDoorOpen;
    public GameObject patrickDoorClosed;

    // OBJETOS DA FASE
    public int totalSpatulas = 3;
    public int totalBurgers = 3;

    private int spatulasCollected = 0;
    private int burgersCollected = 0;

    // TEMPO
    public float timeRemaining = 60f;
    public bool timerEnabled = false;

    private bool gameFinished = false;

    // PORTAS
    private bool bobReachedDoor = false;
    private bool patrickReachedDoor = false;

    private void Start()
    {
        UpdateCounter();
        UpdateTimer();
    }

    private void Update()
    {
        if (gameFinished)
            return;

        if (!timerEnabled)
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
        timerText.text = "TEMPO: " + seconds;
    }

    private void TimeUp()
    {
        gameFinished = true;
        Debug.Log("TEMPO ESGOTADO!");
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
        if (spatulasCollected >= totalSpatulas &&
            burgersCollected >= totalBurgers)
        {
            Debug.Log("TODOS OS OBJETOS FORAM COLETADOS!");
        }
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
        if (bobReachedDoor)
            return;

        bobReachedDoor = true;

        Debug.Log("BOB CHEGOU NA PORTA DELE!");

        if (bobDoorOpen != null)
            bobDoorOpen.SetActive(false);

        if (bobDoorClosed != null)
            bobDoorClosed.SetActive(true);

        CheckLevelComplete();
    }

    public void PatrickReachedDoor()
    {
        if (patrickReachedDoor)
            return;

        patrickReachedDoor = true;

        Debug.Log("PATRICK CHEGOU NA PORTA DELE!");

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

        Debug.Log("================================");
        Debug.Log("FASE 1 CONCLUÍDA!");
        Debug.Log("================================");

        gameFinished = true;

        if (panelVitoria != null)
            panelVitoria.SetActive(true);
    }
}
