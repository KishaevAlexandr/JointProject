using UnityEngine;

public class Bomb : MonoBehaviour
{
    private bool hasExploded = false;

    void Update()
    {
        // Если бомба уже взорвалась, ничего не делаем
        if (hasExploded || transform.parent != null) return;

        // Ищем игрока на сцене
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            Cart cart = player.GetComponent<Cart>();

            if (cart != null)
            {
                // Проверяем расстояние по X и Y (игнорируем Z)
                float distX = Mathf.Abs(transform.position.x - player.transform.position.x);
                float distY = Mathf.Abs(transform.position.y - player.transform.position.y);

                // Если бомба пролетает над тележкой (по X и Y близко)
                if (distX < 1.2f && distY < 1.5f)
                {
                    hasExploded = true;

                    // Уничтожаем груз
                    cart.ClearCart();
                    Debug.Log("Бомба попала! Груз уничтожен.");

                    // Уничтожаем саму бомбу
                    Destroy(gameObject);
                }
            }
        }
    }
}