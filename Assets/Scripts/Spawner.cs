using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Префабы и Материалы")]
    public GameObject boxPrefab;
    public GameObject bombPrefab;
    public Material greenMat;
    public Material blueMat;

    [Header("Ссылки на дорожки")]
    public Transform laneGreen; // Передняя (куда падают ящики)
    public Transform laneBlue;  // Задняя (на нее падают только бомбы)

    [Header("Настройки")]
    public float boxSpawnInterval = 4f;
    public float bombSpawnInterval = 8f;
    public float spawnHeightY = 25f;

    private float boxTimer = 0f;
    private float bombTimer = 0f;
    private float roundTimer = 0f;

    void Update()
    {
        roundTimer += Time.deltaTime;

        // Спавн ящиков
        boxTimer += Time.deltaTime;
        if (boxTimer >= boxSpawnInterval)
        {
            SpawnBox();
            boxTimer = 0f;
        }

        // Спавн бомб (начинается через 5 секунд после старта)
        if (roundTimer > 5f)
        {
            bombTimer += Time.deltaTime;
            if (bombTimer >= bombSpawnInterval)
            {
                SpawnBomb();
                bombTimer = 0f;
            }
        }
    }

    void SpawnBox()
    {
        // Ящики ВСЕГДА падают на переднюю дорожку (laneGreen)
        Transform lane = laneGreen;

        // Случайная позиция по X
        float halfLength = lane.localScale.x * 0.5f;
        float x = Random.Range(lane.position.x - halfLength + 0.5f, lane.position.x + halfLength - 0.5f);

        Vector3 pos = new Vector3(x, spawnHeightY, lane.position.z);

        // Создаем ящик
        GameObject box = Instantiate(boxPrefab, pos, Quaternion.identity);

        // Настраиваем данные ящика
        var data = box.GetComponent<BoxData>();
        data.size = (BoxSize)Random.Range(0, 3);   // Случайный размер
        data.color = (BoxColor)Random.Range(0, 2); // Случайный цвет
        data.ApplyVisuals(greenMat, blueMat);
    }

    void SpawnBomb()
    {
        // Выбираем случайную дорожку (0 или 1)
        Transform lane = Random.Range(0, 2) == 0 ? laneGreen : laneBlue;

        // Случайная позиция по X в пределах длины дорожки
        float halfLength = lane.localScale.x * 0.5f;
        float x = Random.Range(lane.position.x - halfLength + 0.5f, lane.position.x + halfLength - 0.5f);

        // Спавним бомбу высоко над выбранной дорожкой
        Vector3 pos = new Vector3(x, spawnHeightY, lane.position.z);

        Instantiate(bombPrefab, pos, Quaternion.identity);
    }
}