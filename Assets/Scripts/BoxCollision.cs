using UnityEngine;

public class BoxCollision : MonoBehaviour
{
    private bool isCaught = false; // Флаг: пойман ли уже этот ящик

    void Update()
    {
        // Если ящик уже пойман или удален - ничего не делаем
        if (isCaught || transform.parent != null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            Cart cart = player.GetComponent<Cart>();
            BoxData myData = GetComponent<BoxData>();

            if (pc != null && cart != null && myData != null)
            {
                // Определяем нужную дорожку (Синий = 1, Зеленый = 0)
                int requiredLane = (myData.color == BoxColor.Blue) ? 1 : 0;

                if (pc.CurrentLane == requiredLane)
                {
                    // Проверяем расстояние по X и Y
                    float distX = Mathf.Abs(transform.position.x - player.transform.position.x);
                    float distY = Mathf.Abs(transform.position.y - player.transform.position.y);

                    // Если ящик в зоне захвата
                    if (distX < 1.2f && distY < 1.5f)
                    {
                        // СТАВИМ ЗАМОК, чтобы ящик не поймался повторно
                        isCaught = true;

                        cart.AddBox(myData);
                    }
                }
            }
        }
    }
}