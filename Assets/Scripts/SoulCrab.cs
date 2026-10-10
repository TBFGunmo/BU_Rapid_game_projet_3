using UnityEngine;

public class SoulCrab : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        Cursor.visible = false;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;

        rb.MovePosition(worldPos);
    }
}
