using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Префабы и Материалы")]
    public GameObject boxPrefab;
    public GameObject bombPrefab;
    public Material greenMat;
    public Material blueMat;

    [Header("Ссылки на дорожки")]
    public Transform laneGreen; // Передняя дорожка (для ящиков)
    public Transform laneBlue;  // Задняя дорожка (для бомб)

    [Header("Настройки спавна")]
    public float boxSpawnInterval = 4f;
    public float bombSpawnInterval = 8f;
    public float spawnHeightY = 25f;
    public float bombStartDelay = 5f;

    [Header("Зона появления (отступ от краев)")]
    [Tooltip("Чем больше значение, тем меньше зона спавна (ближе к центру)")]
    public float spawnPadding = 2f;

    private float boxTimer = 0f;
    private float bombTimer = 0f;
    private float roundTimer = 0f;

    void Update()
    {
        // ГЛАВНАЯ ПРОВЕРКА: Если игра на паузе, в магазине или еще не началась — не спавним
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isGameStarted || !GameManager.Instance.isRoundActive || GameManager.Instance.isInShop)
        {
            return;
        }

        roundTimer += Time.deltaTime;

        // 1. Спавн ящиков
        boxTimer += Time.deltaTime;
        if (boxTimer >= boxSpawnInterval)
        {
            SpawnBox();
            boxTimer = 0f;
        }

        // 2. Спавн бомб (начинается через 5 секунд после старта раунда)
        if (roundTimer > bombStartDelay)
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
        BoxColor randomColor = (BoxColor)Random.Range(0, 2);
        BoxSize randomSize = (BoxSize)Random.Range(0, 3);

        // ЯЩИКИ ВСЕГДА ПАДАЮТ НА ПЕРЕДНЮЮ ДОРОЖКУ (laneGreen)
        Transform spawnLane = laneGreen;

        // Вычисляем зону спавна с учетом отступа
        float halfLength = spawnLane.localScale.x * 0.5f;
        float minX = spawnLane.position.x - halfLength + spawnPadding;
        float maxX = spawnLane.position.x + halfLength - spawnPadding;

        // Защита от ошибки, если отступ больше половины длины дорожки
        if (minX >= maxX)
        {
            minX = spawnLane.position.x - halfLength + 0.5f;
            maxX = spawnLane.position.x + halfLength - 0.5f;
        }

        float x = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(x, spawnHeightY, spawnLane.position.z);

        GameObject box = Instantiate(boxPrefab, pos, Quaternion.identity);
        var data = box.GetComponent<BoxData>();

        data.size = randomSize;
        data.color = randomColor;
        data.ApplyVisuals(greenMat, blueMat);
    }

    void SpawnBomb()
    {
        // Бомбы падают на обе дорожки
        Transform lane = Random.Range(0, 2) == 0 ? laneGreen : laneBlue;

        float halfLength = lane.localScale.x * 0.5f;
        float minX = lane.position.x - halfLength + spawnPadding;
        float maxX = lane.position.x + halfLength - spawnPadding;

        if (minX >= maxX)
        {
            minX = lane.position.x - halfLength + 0.5f;
            maxX = lane.position.x + halfLength - 0.5f;
        }

        float x = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(x, spawnHeightY, lane.position.z);

        Instantiate(bombPrefab, pos, Quaternion.identity);
    }

    // Метод для сброса таймеров при старте нового раунда (если нужно)
    public void ResetTimers()
    {
        boxTimer = 0f;
        bombTimer = 0f;
        roundTimer = 0f;
    }
}