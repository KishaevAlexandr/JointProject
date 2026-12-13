using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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
    public bool isInShop = false;
    public bool isGameStarted = false; // <-- НОВЫЙ ФЛАГ: игра еще не началась

    private Cart playerCart;
    private ShieldController playerShield;
    private Spawner spawner;

    public UIManager uiManager;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        playerCart = FindFirstObjectByType<Cart>();
        playerShield = FindFirstObjectByType<ShieldController>();
        spawner = FindFirstObjectByType<Spawner>();

        if (uiManager != null) uiManager.ShowStartScreen(); // <-- ЭТО ВКЛЮЧАЕТ ПАНЕЛЬ
    }

    void Update()
    {
        // Если игра не началась или пауза - не тикаем таймер
        if (!isGameStarted || !isRoundActive || isInShop) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            EndRound();
        }
    }

    public void StartGame()
    {
        isGameStarted = true;
        currentRound = 1;
        StartRound();
    }

    public void StartRound()
    {
        isInShop = false;
        currentTime = roundDuration;
        bombHits = 0;
        isRoundActive = true;

        if (playerCart != null)
        {
            playerCart.ClearCart();
            playerCart.submittedBoxesCount = 0;
        }
        if (playerShield != null) playerShield.ResetShield();

        // Настраиваем частоту бомб в зависимости от уровня
        if (spawner != null)
        {
            float bombInterval = 8f;
            if (currentRound == 2 || currentRound == 3) bombInterval = 7f;
            else if (currentRound == 4) bombInterval = 6f;
            else if (currentRound == 5) bombInterval = 5f;

            spawner.bombSpawnInterval = bombInterval;
        }

        if (uiManager != null) uiManager.UpdateRoundText(currentRound);
        ShowMessage($"Раунд {currentRound} начался!", 2f);
    }

    public void AddBombHit()
    {
        if (!isRoundActive || isInShop) return;

        bombHits++;
        if (uiManager != null) uiManager.UpdateBombHits(bombHits, maxBombHits);

        if (bombHits >= maxBombHits) LoseGame("3 попадания бомбами!");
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
            if (uiManager != null) uiManager.ShowWinScreen();
            return;
        }

        isInShop = true;
        if (uiManager != null) uiManager.OpenShop(currentRound);
    }

    public void ContinueToNextRound()
    {
        isInShop = false;
        currentRound++;
        StartRound();
    }

    void LoseGame(string reason)
    {
        isRoundActive = false;

        if (UpgradeManager.Instance != null) UpgradeManager.Instance.ResetUpgrades(playerCart);
        if (playerCart != null) playerCart.totalCoins = 0;

        if (uiManager != null) uiManager.ShowLoseScreen(reason);
    }

    public void ShowMessage(string message, float duration)
    {
        if (uiManager != null) uiManager.ShowCenterMessage(message, duration);
    }
}