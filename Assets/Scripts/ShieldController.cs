using UnityEngine;
using System.Collections;

public class ShieldController : MonoBehaviour
{
    [Header("Настройки щита")]
    public int maxCharges = 1;          // ТЕПЕРЬ 1 ЗАРЯД ЗА РАУНД
    public float cooldownTime = 5f;

    public int CurrentCharges { get; private set; }
    public float CooldownTimer { get; private set; } = 0f;
    public bool IsShieldActive { get; private set; } = false;
    public float ActiveTimeRemaining { get; private set; } = 0f;

    void Start()
    {
        CurrentCharges = maxCharges;
    }

    void Update()
    {
        if (CooldownTimer > 0) CooldownTimer -= Time.deltaTime;

        if (IsShieldActive)
        {
            ActiveTimeRemaining -= Time.deltaTime;
            if (ActiveTimeRemaining <= 0)
            {
                IsShieldActive = false;
            }
        }

        // ПКМ управление (клавиша E)
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryActivateShield();
        }
    }

    public void TryActivateShield()
    {
        if (IsShieldActive) return;
        if (CurrentCharges <= 0) return;
        if (CooldownTimer > 0) return;

        if (UpgradeManager.Instance == null || UpgradeManager.Instance.shieldLevel == 0) return;

        StartCoroutine(ActivateShieldRoutine());
    }

    private IEnumerator ActivateShieldRoutine()
    {
        IsShieldActive = true;
        CurrentCharges--;
        CooldownTimer = cooldownTime;
        ActiveTimeRemaining = UpgradeManager.Instance.GetShieldDuration();

        yield return new WaitForSeconds(ActiveTimeRemaining);

        IsShieldActive = false;
    }

    public void ResetShield()
    {
        CurrentCharges = maxCharges;
        CooldownTimer = 0;
        IsShieldActive = false;
    }

    public bool IsActive() { return IsShieldActive; }
}