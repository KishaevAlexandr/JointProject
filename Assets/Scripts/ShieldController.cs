using UnityEngine;
using System.Collections;

public class ShieldController : MonoBehaviour
{
    [Header("Настройки щита")]
    public int maxCharges = 2;          // 2 заряда за раунд
    public float cooldownTime = 5f;     // Перезарядка 5 секунд
    public GameObject shieldVisual;     // Ссылка на визуальный эффект (сфера вокруг игрока)

    private int currentCharges;
    private float cooldownTimer = 0f;
    private bool isShieldActive = false;
    public bool IsActive() { return isShieldActive; }
    void Start()
    {
        currentCharges = maxCharges;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        // Активация по нажатию (например, клавиша E)
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryActivateShield();
        }
    }

    public void TryActivateShield()
    {
        if (isShieldActive) return;
        if (currentCharges <= 0) return;
        if (cooldownTimer > 0) return;

        // Если улучшение не куплено (уровень 0), щит не работает
        if (UpgradeManager.Instance == null || UpgradeManager.Instance.shieldLevel == 0) return;

        StartCoroutine(ActivateShieldRoutine());
    }

    private IEnumerator ActivateShieldRoutine()
    {
        isShieldActive = true;
        currentCharges--;
        cooldownTimer = cooldownTime;

        if (shieldVisual != null) shieldVisual.SetActive(true);

        float duration = UpgradeManager.Instance.GetShieldDuration();
        yield return new WaitForSeconds(duration);

        if (shieldVisual != null) shieldVisual.SetActive(false);
        isShieldActive = false;
    }

    // Сброс зарядов в начале нового раунда
    public void ResetShield()
    {
        currentCharges = maxCharges;
        cooldownTimer = 0;
    }
}