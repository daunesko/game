using UnityEngine;

// Один метеорит. Летит вниз, крутится для красоты, сам себя удаляет внизу.
public class Meteor : MonoBehaviour
{
    public float fallSpeed = 4f;
    private float rotationSpeed;
    private float killY;   // ниже этой точки метеорит удаляем

    private void Start()
    {
        rotationSpeed = Random.Range(-120f, 120f);

        Camera cam = Camera.main;
        float z = Mathf.Abs(cam.transform.position.z);
        Vector3 bottom = cam.ViewportToWorldPoint(new Vector3(0, 0, z));
        killY = bottom.y - 1f;
    }

    private void Update()
    {
        // двигаем через transform - объект Dynamic, поэтому триггеры всё равно срабатывают
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        if (transform.position.y < killY)
            Destroy(gameObject);
    }
}
