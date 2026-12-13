using UnityEngine;
using System.Collections.Generic;

public class Cart : MonoBehaviour
{
    public int maxCapacity = 6;
    public int currentWeight = 0;
    public int totalCoins = 0;
    public int submittedBoxesCount = 0;

    private List<BoxData> collectedBoxes = new List<BoxData>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) SubmitBoxes();
    }

    public void AddBox(BoxData box)
    {
        if (collectedBoxes.Contains(box)) return;

        if (currentWeight + box.Weight > maxCapacity)
        {
            Debug.Log("ПЕРЕГРУЗ!");
            if (GameManager.Instance != null) GameManager.Instance.ShowMessage("ПЕРЕГРУЗ! Груз уничтожен.", 2f);
            ClearCart();
            return;
        }

        currentWeight += box.Weight;
        collectedBoxes.Add(box);

        var fallScript = box.GetComponent<FallingObject>();
        if (fallScript != null) fallScript.enabled = false;

        box.transform.SetParent(transform);
        box.transform.localPosition = new Vector3(Random.Range(-0.4f, 0.4f), 0.5f, Random.Range(-0.4f, 0.4f));
    }

    public void SubmitBoxes()
    {
        if (collectedBoxes.Count == 0) return;

        int earnedCoins = 0;
        foreach (var box in collectedBoxes) earnedCoins += box.RewardCoins;

        totalCoins += earnedCoins;
        submittedBoxesCount += collectedBoxes.Count;
        ClearCart();
    }

    public void ClearCart()
    {
        foreach (var box in collectedBoxes) Destroy(box.gameObject);
        collectedBoxes.Clear();
        currentWeight = 0;
    }
}