using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Префабы и Материалы")]
    public GameObject boxPrefab;
    public GameObject bombPrefab; // Добавили бомбу
    public Material greenMat;
    public Material blueMat;

    [Header("Ссылки на дорожки")]
    public Transform laneGreen;
    public Transform laneBlue;

    [Header("Настройки")]
    public float boxSpawnInterval = 4f;
    public float bombSpawnInterval = 8f; // Для 1 уровня - 8 секунд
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
            SpawnObject(boxPrefab, true);
            boxTimer = 0f;
        }

        // Спавн бомб (начинается через 5 секунд после старта)
        if (roundTimer > 5f)
        {
            bombTimer += Time.deltaTime;
            if (bombTimer >= bombSpawnInterval)
            {
                SpawnObject(bombPrefab, false);
                bombTimer = 0f;
            }
        }
    }

    void SpawnObject(GameObject prefab, bool isBox)
    {
        Transform lane = Random.Range(0, 2) == 0 ? laneGreen : laneBlue;

        float halfLength = lane.localScale.x * 0.5f;
        float x = Random.Range(lane.position.x - halfLength + 0.5f, lane.position.x + halfLength - 0.5f);

        Vector3 pos = new Vector3(x, spawnHeightY, lane.position.z);
        GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

        if (isBox)
        {
            var data = obj.GetComponent<BoxData>();
            data.size = (BoxSize)Random.Range(0, 3);
            data.color = (BoxColor)Random.Range(0, 2);
            data.ApplyVisuals(greenMat, blueMat);
        }
    }
}