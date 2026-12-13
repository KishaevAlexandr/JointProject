using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Текущие уровни (0 = не куплено)")]
    public int shieldLevel = 0;       // Максимум 3
    public int capacityLevel = 0;     // Максимум 3

    [Header("Цены")]
    public int shieldPrice = 20;      // Цена за 1 уровень щита
    public int capacityPrice = 15;    // Цена за 1 уровень вместимости

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Попытка купить щит
    public bool BuyShield(Cart cart)
    {
        if (shieldLevel >= 3) return false; // Максимум
        if (cart.totalCoins < shieldPrice) return false; // Не хватает денег

        cart.totalCoins -= shieldPrice;
        shieldLevel++;
        return true;
    }

    // Попытка купить вместимость
    public bool BuyCapacity(Cart cart)
    {
        if (capacityLevel >= 3) return false; // Максимум
        if (cart.totalCoins < capacityPrice) return false;

        cart.totalCoins -= capacityPrice;
        capacityLevel++;
        cart.maxCapacity += 1; // Увеличиваем лимит тележки
        return true;
    }

    // Сброс улучшений (при поражении)
    public void ResetUpgrades(Cart cart)
    {
        shieldLevel = 0;
        capacityLevel = 0;
        cart.maxCapacity = 6; // Возвращаем базовое значение
    }

    // Получаем длительность щита в секундах (0, 2, 4, 6)
    public float GetShieldDuration()
    {
        return shieldLevel * 2f;
    }
}