using UnityEngine;
using UnityEngine.InputSystem;   // новая Input System

// Кораблик игрока. Двигается влево/вправо, не вылезает за экран.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerShip : MonoBehaviour
{
    public float speed = 8f;

    private float minX, maxX;
    private float halfWidth;
    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;   // запоминаем стартовую точку

        // считаем границы экрана в мировых координатах
        Camera cam = Camera.main;
        float z = Mathf.Abs(cam.transform.position.z);
        Vector3 left = cam.ViewportToWorldPoint(new Vector3(0, 0, z));
        Vector3 right = cam.ViewportToWorldPoint(new Vector3(1, 0, z));

        halfWidth = transform.localScale.x * 0.5f;
        minX = left.x + halfWidth;
        maxX = right.x - halfWidth;
    }

    // вернуть корабль в центр (при старте новой игры)
    public void ResetPosition()
    {
        transform.position = startPos;
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        // стрелки или A/D через новую Input System
        float input = 0f;
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) input -= 1f;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) input += 1f;
        }

        Vector3 pos = transform.position;
        pos.x += input * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // проверяем по компоненту, чтобы не зависеть от настройки тегов
        if (other.GetComponent<Meteor>() != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
