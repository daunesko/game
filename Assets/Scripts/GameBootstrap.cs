using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;   // модуль ввода UI для новой Input System

// Единственный скрипт, который нужно положить в сцену.
// Он сам собирает всю игру: камеру, корабль, спавнер, менеджер и интерфейс.
// Повесь его на пустой GameObject и нажми Play.
public class GameBootstrap : MonoBehaviour
{
    // Автозапуск: игра соберётся сама после загрузки сцены,
    // даже если в сцене нет ни одного объекта со скриптом.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoStart()
    {
        if (FindObjectOfType<GameBootstrap>() == null)
            new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
    }

    private void Awake()
    {
        SetupCamera();
        SetupBackground();
        SetupAudio();
        SetupEventSystem();
        SetupManagers();
        SetupPlayer();
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f); // тёмный космос
        cam.clearFlags = CameraClearFlags.SolidColor;
    }

    private void SetupBackground()
    {
        Camera cam = Camera.main;
        GameObject bg = new GameObject("Background");
        SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.CreateStarfield(512, 288);
        sr.sortingOrder = -100;   // позади всего

        // растягиваем фон на весь экран
        float worldH = cam.orthographicSize * 2f;
        float aspect = cam.aspect > 0.01f ? cam.aspect : (float)Screen.width / Screen.height;
        float worldW = worldH * aspect;
        Vector2 sp = sr.sprite.bounds.size;
        bg.transform.localScale = new Vector3(worldW / sp.x, worldH / sp.y, 1f);
        bg.transform.position = new Vector3(0, 0, 0);
    }

    private void SetupAudio()
    {
        new GameObject("AudioManager").AddComponent<AudioManager>();
    }

    private void SetupEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
    }

    private void SetupManagers()
    {
        GameObject managers = new GameObject("GameManager");
        managers.AddComponent<GameManager>();
        managers.AddComponent<MeteorSpawner>();
        managers.AddComponent<UIController>();
    }

    private void SetupPlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";

        // ставим в нижней части экрана
        player.transform.position = new Vector3(0, -3.8f, 0);
        player.transform.localScale = Vector3.one * 0.8f;

        SpriteRenderer sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.CreateShip(96);
        sr.sortingOrder = 10;

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col = player.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.7f, 0.7f); // чуть меньше спрайта - честнее по столкновениям

        player.AddComponent<PlayerShip>();
    }
}
