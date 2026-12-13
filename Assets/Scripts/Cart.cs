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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SubmitBoxes();
        }
    }

    public void AddBox(BoxData box)
    {
        if (currentWeight + box.Weight > maxCapacity)
        {
            Debug.Log("ПЕРЕГРУЗ!");
            ClearCart();
            return;
        }

        currentWeight += box.Weight;
        collectedBoxes.Add(box);

        // 1. Отключаем падение
        box.GetComponent<FallingObject>().enabled = false;

        // 2. Отключаем физику (коллайдер и Rigidbody, если есть), чтобы ящик не выталкивал тележку
        box.GetComponent<Collider>().enabled = false;
        Rigidbody rb = box.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // 3. Делаем ящик ребенком тележки и ставим его внутрь
        box.transform.SetParent(transform);
        // Немного рандомим позицию внутри, чтобы ящики не стояли идеально друг в друге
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
        Debug.Log($"Сдано ящиков: {collectedBoxes.Count}. Получено монет: {earnedCoins}");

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