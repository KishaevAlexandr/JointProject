using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float minX = -10f;
    public float maxX = 10f;

    [Header("Позиции рельс (Z)")]
    public float greenLaneZ = 0f;
    public float blueLaneZ = 4f;

    // 0 = на зеленой, 1 = на синей
    public int CurrentLane { get; private set; } = 0;

    void Start()
    {
        // Стартуем на зеленой
        transform.position = new Vector3(transform.position.x, transform.position.y, greenLaneZ);
    }

    void Update()
    {
        // Движение влево-вправо (A/D)
        float moveX = Input.GetAxisRaw("Horizontal");
        if (moveX != 0)
        {
            Vector3 movement = new Vector3(moveX * moveSpeed * Time.deltaTime, 0f, 0f);
            transform.Translate(movement);

            // Ограничиваем по краям
            float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
        }

        // Телепортация между рядами (W/S)
        if (Input.GetKeyDown(KeyCode.W) && CurrentLane == 0)
        {
            CurrentLane = 1;
            TeleportToLane(blueLaneZ);
        }
        else if (Input.GetKeyDown(KeyCode.S) && CurrentLane == 1)
        {
            CurrentLane = 0;
            TeleportToLane(greenLaneZ);
        }
    }

    void TeleportToLane(float targetZ)
    {
        // Мгновенно меняем только Z, оставляя X и Y без изменений
        transform.position = new Vector3(transform.position.x, transform.position.y, targetZ);
    }
}