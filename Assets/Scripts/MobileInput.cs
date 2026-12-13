using UnityEngine;

public class MobileInput : MonoBehaviour
{
    private PlayerController player;

    void Start()
    {
        // Находим игрока на сцене
        player = FindFirstObjectByType<PlayerController>();
    }

    // Эти методы мы привяжем к кнопкам на экране
    public void MoveLeft()
    {
        if (player != null) player.SetDirection(-1);
    }

    public void MoveRight()
    {
        if (player != null) player.SetDirection(1);
    }

    public void StopMoving()
    {
        if (player != null) player.SetDirection(0);
    }

    public void MoveUp()
    {
        if (player != null) player.SwitchLane(true); // true = на заднюю (синюю)
    }

    public void MoveDown()
    {
        if (player != null) player.SwitchLane(false); // false = на переднюю (зеленую)
    }
}