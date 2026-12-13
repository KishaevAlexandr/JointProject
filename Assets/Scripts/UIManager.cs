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

    [Header("Магазин (Панель)")]
    public GameObject shopPanel;
    public TextMeshProUGUI shopTitle;
    public TextMeshProUGUI shopCoinsText;
    public TextMeshProUGUI shieldLevelText;
    public TextMeshProUGUI capacityLevelText;
    public Button shieldButton;
    public Button capacityButton;
    public Button continueButton;

    private Cart playerCart;

    void Start()
    {
        playerCart = FindObjectOfType<Cart>();
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (playerCart != null)
        {
            textCoins.text = "Монеты: " + playerCart.totalCoins;
            textWeight.text = "Груз: " + playerCart.currentWeight + " / " + playerCart.maxCapacity;
        }

        if (GameManager.Instance.isRoundActive)
        {
            textTimer.text = "Время: " + Mathf.CeilToInt(GameManager.Instance.currentTime).ToString();
        }
        else
        {
            textTimer.text = "Пауза";
        }
    }

    public void UpdateRoundText(int round) => textRound.text = "Раунд " + round;
    public void UpdateBombHits(int current, int max) => textBombHits.text = "Бомбы: " + current + " / " + max;

    public void ShowCenterMessage(string message, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(message, duration));
    }

    private IEnumerator ShowMessageRoutine(string message, float duration)
    {
        textCenterMessage.text = message;
        textCenterMessage.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        textCenterMessage.gameObject.SetActive(false);
    }

    // --- МАГАЗИН ---
    public void OpenShop(int completedRound)
    {
        shopPanel.SetActive(true);
        shopTitle.text = $"Раунд {completedRound} пройден!";
        UpdateShopUI();
    }

    public void UpdateShopUI()
    {
        if (playerCart == null) return;

        shopCoinsText.text = "Монеты: " + playerCart.totalCoins;

        // Обновляем текст уровней
        shieldLevelText.text = $"Щит (Ур. {UpgradeManager.Instance.shieldLevel}/3)";
        capacityLevelText.text = $"Вместимость (Ур. {UpgradeManager.Instance.capacityLevel}/3)";

        // Делаем кнопки неактивными, если максимум или нет денег
        bool canBuyShield = UpgradeManager.Instance.shieldLevel < 3 && playerCart.totalCoins >= UpgradeManager.Instance.shieldPrice;
        shieldButton.interactable = canBuyShield;

        bool canBuyCapacity = UpgradeManager.Instance.capacityLevel < 3 && playerCart.totalCoins >= UpgradeManager.Instance.capacityPrice;
        capacityButton.interactable = canBuyCapacity;
    }

    // Вызывается кнопкой "Купить щит"
    public void OnBuyShieldClicked()
    {
        if (UpgradeManager.Instance.BuyShield(playerCart))
        {
            UpdateShopUI();
        }
    }

    // Вызывается кнопкой "Купить вместимость"
    public void OnBuyCapacityClicked()
    {
        if (UpgradeManager.Instance.BuyCapacity(playerCart))
        {
            UpdateShopUI();
        }
    }

    // Вызывается кнопкой "Продолжить"
    public void OnContinueClicked()
    {
        shopPanel.SetActive(false);
        GameManager.Instance.ContinueToNextRound();
    }
}