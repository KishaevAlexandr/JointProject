using UnityEngine;

public class Bomb : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Если бомба коснулась игрока
        if (other.CompareTag("Player"))
        {
            // Ищем скрипт тележки на игроке
            Cart cart = other.GetComponent<Cart>();

            if (cart != null)
            {
                // Уничтожаем весь груз в тележке
                cart.ClearCart();
                Debug.Log("Бомба попала! Груз уничтожен.");

                // (Опционально) Здесь можно добавить эффект взрыва, звук или 
                // засчитывание попадания для системы поражения (3 бомбы = проигрыш)
            }

            // Уничтожаем саму бомбу после столкновения
            Destroy(gameObject);
        }
    }
}