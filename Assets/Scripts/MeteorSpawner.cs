using UnityEngine;

// Создаёт метеориты сверху. Со временем делает игру сложнее.
public class MeteorSpawner : MonoBehaviour
{
    [Header("Спавн")]
    public float startInterval = 1.2f;   // как часто появляются вначале
    public float minInterval = 0.35f;    // минимальный интервал (предел сложности)

    [Header("Скорость метеоритов")]
    public float startSpeed = 3.5f;
    public float maxSpeed = 9f;

    [Header("Размер метеоритов")]
    public float minSize = 0.5f;
    public float maxSize = 1.2f;

    private float timer;
    private float spawnX_min, spawnX_max, spawnY;
    private Sprite[] meteorSprites;   // несколько вариантов для разнообразия

    private void Start()
    {
        Camera cam = Camera.main;
        float z = Mathf.Abs(cam.transform.position.z);
        Vector3 topLeft = cam.ViewportToWorldPoint(new Vector3(0, 1, z));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, z));

        spawnX_min = topLeft.x + 0.5f;
        spawnX_max = topRight.x - 0.5f;
        spawnY = topLeft.y + 1f;   // чуть выше экрана

        // 4 разных камня (разные кратеры) - выбираем случайно при спавне
        meteorSprites = new Sprite[4];
        for (int i = 0; i < meteorSprites.Length; i++)
            meteorSprites[i] = SpriteFactory.CreateMeteor(96, i * 1000 + 7);
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnMeteor();
            timer = CurrentInterval();
        }
    }

    // чем дольше играем, тем меньше интервал между метеоритами
    private float CurrentInterval()
    {
        float t = GameManager.Instance.SurvivalTime;
        // за ~40 секунд выходим на максимальную сложность
        float k = Mathf.Clamp01(t / 40f);
        return Mathf.Lerp(startInterval, minInterval, k);
    }

    private float CurrentSpeed()
    {
        float t = GameManager.Instance.SurvivalTime;
        float k = Mathf.Clamp01(t / 40f);
        return Mathf.Lerp(startSpeed, maxSpeed, k);
    }

    private void SpawnMeteor()
    {
        float size = Random.Range(minSize, maxSize);
        float x = Random.Range(spawnX_min, spawnX_max);

        GameObject go = new GameObject("Meteor");
        go.transform.position = new Vector3(x, spawnY, 0);
        go.transform.localScale = Vector3.one * size;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = meteorSprites[Random.Range(0, meteorSprites.Length)];
        sr.sortingOrder = 5;

        // Dynamic + без гравитации: двигаем сами, но триггеры работают
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        Meteor m = go.AddComponent<Meteor>();
        // большие метеориты летят чуть медленнее - так честнее
        m.fallSpeed = CurrentSpeed() * Mathf.Lerp(1.1f, 0.8f, (size - minSize) / (maxSize - minSize));
    }
}
