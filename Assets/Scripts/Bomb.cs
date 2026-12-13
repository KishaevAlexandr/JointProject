using UnityEngine;

public class Bomb : MonoBehaviour
{
    private bool hasExploded = false;

    void Update()
    {
        if (hasExploded || transform.parent != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Cart cart = player.GetComponent<Cart>();
            ShieldController shield = player.GetComponent<ShieldController>(); // Ищем щит

            if (cart != null)
            {
                float distX = Mathf.Abs(transform.position.x - player.transform.position.x);
                float distY = Mathf.Abs(transform.position.y - player.transform.position.y);

                if (distX < 1.2f && distY < 1.5f)
                {
                    hasExploded = true;

                    // Если щит НЕ активен, то уничтожаем груз
                    if (shield == null || !shield.IsActive())
                    {
                        cart.ClearCart();
                        if (GameManager.Instance != null) GameManager.Instance.AddBombHit();
                    }
                    else
                    {
                        // Если щит активен - бомба просто исчезает без урона
                        Debug.Log("Щит поглотил бомбу!");
                    }

                    Destroy(gameObject);
                }
            }
        }
    }
}