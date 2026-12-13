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
    public bool isInShop = false; // Флаг для паузы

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
        playerCart = FindObjectOfType<Cart>();
        playerShield = FindObjectOfType<ShieldController>();
        spawner = FindObjectOfType<Spawner>();

        StartRound();
    }

    void Update()
    {
        if (!isRoundActive || isInShop) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            EndRound();
        }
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
            float bombInterval = 8f; // Уровень 1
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
            ShowMessage("ПОБЕДА В ИГРЕ!", 5f);
            // Здесь можно показать экран победы с кнопкой перезапуска
            return;
        }

        // Открываем магазин
        isInShop = true;
        if (uiManager != null) uiManager.OpenShop(currentRound);
    }

    // Вызывается кнопкой "Продолжить" в магазине
    public void ContinueToNextRound()
    {
        isInShop = false;
        currentRound++;
        StartRound();
    }

    IEnumerator WaitForShopAndStartNextRound()
    {
        yield return new WaitForSeconds(5f); // Время на магазин
        currentRound++;
        StartRound();
    }

    void LoseGame(string reason)
    {
        isRoundActive = false;

        // Обнуляем прогресс (улучшения и монеты)
        if (UpgradeManager.Instance != null) UpgradeManager.Instance.ResetUpgrades(playerCart);
        if (playerCart != null) playerCart.totalCoins = 0;

        ShowMessage($"ПОРАЖЕНИЕ: {reason}", 5f);
    }

    public void ShowMessage(string message, float duration)
    {
        if (uiManager != null) uiManager.ShowCenterMessage(message, duration);
    }
}