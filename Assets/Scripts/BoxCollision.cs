using UnityEngine;

public class BoxCollision : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Cart cart = other.GetComponent<Cart>();
            PlayerController player = other.GetComponent<PlayerController>();
            BoxData myData = GetComponent<BoxData>();

            if (cart != null && player != null && myData != null)
            {
                // Проверяем: цвет ящика (0 = Green, 1 = Blue) должен совпадать с текущей дорожкой игрока (0 = Green, 1 = Blue)
                int boxLaneColor = (myData.color == BoxColor.Green) ? 0 : 1;

                if (boxLaneColor == player.CurrentLane)
                {
                    // Дорожки совпали - собираем!
                    cart.AddBox(myData);
                }
                else
                {
                    // Игрок не на той дорожке - ящик пролетает мимо
                    // (Ничего не делаем, ящик просто упадет дальше)
                }
            }
        }
    }
}