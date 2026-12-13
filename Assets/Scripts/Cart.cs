using UnityEngine;
using System.Collections.Generic;

public class Cart : MonoBehaviour
{
    public int maxCapacity = 6;
    public int currentWeight = 0;
    public int totalCoins = 0;

    private List<BoxData> collectedBoxes = new List<BoxData>();

    void Update()
    {
        // Сдача груза по пробелу
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SubmitBoxes();
        }
    }

    public void AddBox(BoxData box)
    {
        // Защита от дублей (если ящик уже добавлен)
        if (collectedBoxes.Contains(box)) return;

        // Проверка на перегруз
        if (currentWeight + box.Weight > maxCapacity)
        {
            Debug.Log("ПЕРЕГРУЗ! Груз уничтожен.");
            ClearCart();
            return;
        }

        currentWeight += box.Weight;
        collectedBoxes.Add(box);

        // 1. Отключаем падение ящика
        var fallScript = box.GetComponent<FallingObject>();
        if (fallScript != null) fallScript.enabled = false;

        // 2. Отключаем физику (если есть коллайдер или Rigidbody)
        var col = box.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        var rb = box.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // 3. Привязываем ящик к тележке и ставим его внутрь
        box.transform.SetParent(transform);
        box.transform.localPosition = new Vector3(Random.Range(-0.4f, 0.4f), 0.5f, Random.Range(-0.4f, 0.4f));
    }

    public void SubmitBoxes()
    {
        if (collectedBoxes.Count == 0) return;

        int earnedCoins = 0;
        foreach (var box in collectedBoxes)
        {
            earnedCoins += box.RewardCoins;
        }

        totalCoins += earnedCoins;
        Debug.Log($"Сдано: {collectedBoxes.Count}. Монет: {earnedCoins}");

        ClearCart();
    }

    public void ClearCart()
    {
        foreach (var box in collectedBoxes)
        {
            Destroy(box.gameObject);
        }
        collectedBoxes.Clear();
        currentWeight = 0;
    }
}