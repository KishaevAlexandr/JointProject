using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float minX = -10f;
    public float maxX = 10f;

    [Header("Позиции рельс (Z)")]
    public float greenLaneZ = 0f;
    public float blueLaneZ = 4f;

    public int CurrentLane { get; private set; } = 0;

    private float moveInput = 0f; // Текущее направление движения по X

    void Start()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, greenLaneZ);
    }

    void Update()
    {
        // Движение по X (клавиатура)
        float keyboardInput = Input.GetAxisRaw("Horizontal");

        // Если нажата клавиатура, используем её, иначе используем данные от кнопок
        float finalInput = (keyboardInput != 0) ? keyboardInput : moveInput;

        if (finalInput != 0)
        {
            Vector3 movement = new Vector3(finalInput * moveSpeed * Time.deltaTime, 0f, 0f);
            transform.Translate(movement);

            float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
            transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
        }

        // Переключение рядов (клавиатура)
        if (Input.GetKeyDown(KeyCode.W) && CurrentLane == 0) SwitchLane(true);
        else if (Input.GetKeyDown(KeyCode.S) && CurrentLane == 1) SwitchLane(false);
    }

    // --- МЕТОДЫ ДЛЯ МОБИЛЬНЫХ КНОПОК ---

    // Установить направление движения (-1 влево, 1 вправо, 0 стоп)
    public void SetDirection(float direction)
    {
        moveInput = direction;
    }

    // Переключить ряд (true = назад/синий, false = вперед/зеленый)
    public void SwitchLane(bool goBack)
    {
        if (goBack && CurrentLane == 0)
        {
            CurrentLane = 1;
            transform.position = new Vector3(transform.position.x, transform.position.y, blueLaneZ);
        }
        else if (!goBack && CurrentLane == 1)
        {
            CurrentLane = 0;
            transform.position = new Vector3(transform.position.x, transform.position.y, greenLaneZ);
        }
    }
}