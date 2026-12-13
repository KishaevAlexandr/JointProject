using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Тексты HUD")]
    public TextMeshProUGUI textCoins;
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI textWeight;
    public TextMeshProUGUI textBombHits;
    public TextMeshProUGUI textRound;
    public TextMeshProUGUI textCenterMessage;
    public TextMeshProUGUI textShield;

    [Header("Стартовый экран")]
    public GameObject startPanel;

    [Header("Магазин (Панель)")]
    public GameObject shopPanel;
    public TextMeshProUGUI shopTitle;
    public TextMeshProUGUI shopCoinsText;
    public TextMeshProUGUI shieldLevelText;
    public TextMeshProUGUI capacityLevelText;
    public Button shieldButton;
    public Button capacityButton;
    public Button continueButton;

    [Header("Экраны Победы/Поражения")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI loseReasonText;

    private Cart playerCart;
    private ShieldController playerShield;

    void Start()
    {
        playerCart = FindFirstObjectByType<Cart>();
        playerShield = FindFirstObjectByType<ShieldController>();

        if (shopPanel != null) shopPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (textCenterMessage != null) textCenterMessage.gameObject.SetActive(false);
        // StartPanel не выключаем, им управляет GameManager
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        // --- Обновление HUD ---
        if (playerCart != null)
        {
            if (textCoins != null) textCoins.text = "Монеты: " + playerCart.totalCoins;
            if (textWeight != null) textWeight.text = "Груз: " + playerCart.currentWeight + " / " + playerCart.maxCapacity;
        }

        if (GameManager.Instance.isRoundActive && textTimer != null)
        {
            textTimer.text = "Время: " + Mathf.CeilToInt(GameManager.Instance.currentTime).ToString();
        }
        else if (textTimer != null)
        {
            textTimer.text = "Пауза";
        }

        // --- Обновление текста Щита ---
        if (textShield != null && UpgradeManager.Instance != null)
        {
            if (UpgradeManager.Instance.shieldLevel == 0)
            {
                textShield.text = "Щит: не куплен";
            }
            else if (playerShield != null)
            {
                if (playerShield.IsShieldActive)
                {
                    textShield.text = $"Щит активен: {Mathf.CeilToInt(playerShield.ActiveTimeRemaining)}с";
                }
                else if (playerShield.CurrentCharges <= 0)
                {
                    textShield.text = "Щит: зарядов больше нет";
                }
                else if (playerShield.CooldownTimer > 0)
                {
                    textShield.text = $"Щит: перезарядка {Mathf.CeilToInt(playerShield.CooldownTimer)}с";
                }
                else
                {
                    textShield.text = "Щит: готов к использованию";
                }
            }
        }
    }

    // --- Стартовый экран ---
    public void ShowStartScreen()
    {
        if (startPanel != null) startPanel.SetActive(true);
    }

    public void OnStartGameClicked()
    {
        if (startPanel != null) startPanel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.StartGame();
    }

    // --- HUD ---
    public void UpdateRoundText(int round)
    {
        if (textRound != null) textRound.text = "Раунд " + round;
    }

    public void UpdateBombHits(int current, int max)
    {
        if (textBombHits != null) textBombHits.text = "Бомбы: " + current + " / " + max;
    }

    public void ShowCenterMessage(string message, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(message, duration));
    }

    private IEnumerator ShowMessageRoutine(string message, float duration)
    {
        if (textCenterMessage != null)
        {
            textCenterMessage.text = message;
            textCenterMessage.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(duration);
            textCenterMessage.gameObject.SetActive(false);
        }
    }

    // --- Магазин ---
    public void OpenShop(int completedRound)
    {
        if (shopPanel != null) shopPanel.SetActive(true);
        if (shopTitle != null) shopTitle.text = $"Раунд {completedRound} пройден!";
        UpdateShopUI();
    }

    public void UpdateShopUI()
    {
        if (playerCart == null || UpgradeManager.Instance == null) return;

        if (shopCoinsText != null) shopCoinsText.text = "Монеты: " + playerCart.totalCoins;

        if (shieldLevelText != null) shieldLevelText.text = $"Щит (Ур. {UpgradeManager.Instance.shieldLevel}/3)";
        if (capacityLevelText != null) capacityLevelText.text = $"Вместимость (Ур. {UpgradeManager.Instance.capacityLevel}/3)";

        if (shieldButton != null)
        {
            bool canBuyShield = UpgradeManager.Instance.shieldLevel < 3 && playerCart.totalCoins >= UpgradeManager.Instance.shieldPrice;
            shieldButton.interactable = canBuyShield;
        }

        if (capacityButton != null)
        {
            bool canBuyCapacity = UpgradeManager.Instance.capacityLevel < 3 && playerCart.totalCoins >= UpgradeManager.Instance.capacityPrice;
            capacityButton.interactable = canBuyCapacity;
        }
    }

    public void OnBuyShieldClicked()
    {
        if (UpgradeManager.Instance.BuyShield(playerCart)) UpdateShopUI();
    }

    public void OnBuyCapacityClicked()
    {
        if (UpgradeManager.Instance.BuyCapacity(playerCart)) UpdateShopUI();
    }

    public void OnContinueClicked()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.ContinueToNextRound();
    }

    // --- Экраны победы/поражения ---
    public void ShowWinScreen()
    {
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void ShowLoseScreen(string reason)
    {
        if (losePanel != null) losePanel.SetActive(true);
        if (loseReasonText != null) loseReasonText.text = "Причина: " + reason;
    }

    public void OnRestartClicked()
    {
        // Сбрасываем улучшения перед перезагрузкой
        if (UpgradeManager.Instance != null)
        {
            Cart cart = FindFirstObjectByType<Cart>();
            if (cart != null) UpgradeManager.Instance.ResetUpgrades(cart);
        }

        // Перезагружаем сцену (начиная с 1-го раунда)
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}