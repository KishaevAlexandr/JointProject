using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Настройки раунда")]
    public float roundDuration = 40f;
    public int minBoxesToWin = 5;
    public int maxBombHits = 3;

    // Состояние
    public float currentTime;
    public int currentRound = 1;
    public int bombHits = 0;
    public bool isRoundActive = false;

    private Cart playerCart;

    // Ссылка на UI для показа сообщений
    public UIManager uiManager;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        playerCart = FindObjectOfType<Cart>();
        StartRound();
    }

    void Update()
    {
        if (!isRoundActive) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            EndRound();
        }
    }

    public void StartRound()
    {
        currentTime = roundDuration;
        bombHits = 0;
        isRoundActive = true;

        if (playerCart != null)
        {
            playerCart.ClearCart();
            playerCart.submittedBoxesCount = 0;
        }

        if (uiManager != null) uiManager.UpdateRoundText(currentRound);
        ShowMessage($"Раунд {currentRound} начался!", 2f);
    }

    public void AddBombHit()
    {
        if (!isRoundActive) return;

        bombHits++;
        if (uiManager != null) uiManager.UpdateBombHits(bombHits, maxBombHits);

        if (bombHits >= maxBombHits)
        {
            LoseGame("3 попадания бомбами!");
        }
    }

    void EndRound()
    {
        isRoundActive = false;

        if (playerCart != null && playerCart.submittedBoxesCount < minBoxesToWin)
        {
            LoseGame($"Собрано меньше {minBoxesToWin} ящиков!");
        }
        else
        {
            WinRound();
        }
    }

    void WinRound()
    {
        if (currentRound >= 5)
        {
            ShowMessage("ПОБЕДА В ИГРЕ!", 5f);
            Debug.Log("Победа! Игра пройдена.");
        }
        else
        {
            ShowMessage($"Раунд {currentRound} пройден!", 3f);
            currentRound++;
            // Здесь в будущем будет пауза и экран магазина
            Invoke(nameof(StartRound), 3f); // Автоматический старт следующего раунда через 3 секунды
        }
    }

    void LoseGame(string reason)
    {
        isRoundActive = false;
        ShowMessage($"ПОРАЖЕНИЕ: {reason}", 5f);
        Debug.Log("Игра проиграна.");
    }

    public void ShowMessage(string message, float duration)
    {
        if (uiManager != null) uiManager.ShowCenterMessage(message, duration);
    }
}