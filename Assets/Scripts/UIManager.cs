using UnityEngine;
using UnityEngine.UI;
using TMPro; // Подключаем TextMeshPro
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Тексты HUD (TextMeshPro)")]
    public TextMeshProUGUI textCoins;
    public TextMeshProUGUI textTimer;
    public TextMeshProUGUI textWeight;
    public TextMeshProUGUI textBombHits;

    [Header("Текст Раунда и Сообщений")]
    public TextMeshProUGUI textRound;
    public TextMeshProUGUI textCenterMessage;

    void Update()
    {
        if (GameManager.Instance == null) return;

        Cart cart = FindObjectOfType<Cart>();

        if (cart != null)
        {
            textCoins.text = "Монеты: " + cart.totalCoins;
            textWeight.text = "Груз: " + cart.currentWeight + " / " + cart.maxCapacity;
        }

        if (GameManager.Instance.isRoundActive)
        {
            textTimer.text = "Время: " + Mathf.CeilToInt(GameManager.Instance.currentTime).ToString();
        }
    }

    public void UpdateRoundText(int round)
    {
        textRound.text = "Раунд " + round;
    }

    public void UpdateBombHits(int current, int max)
    {
        textBombHits.text = "Бомбы: " + current + " / " + max;
    }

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
}