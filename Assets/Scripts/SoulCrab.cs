using UnityEngine;
using UnityEngine.InputSystem;

public class SoulCrab : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;

    void Start()
    {
        Cursor.visible = false;
        rb = GetComponent<Rigidbody2D>();
        Cursor.lockState = CursorLockMode.Confined; //lock cursor in frame

        if (Camera.main != null && Mouse.current != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
            Mouse.current.WarpCursorPosition(new Vector2(screenPos.x, screenPos.y));
        }
    }
    void FixedUpdate()
    {
        if (Camera.main == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 mouseScreenPos = new Vector3(mousePos.x, mousePos.y, Mathf.Abs(Camera.main.transform.position.z));

        Vector3 targetPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        targetPos.z = 0f;

        Vector2 currentPos = transform.position;
        Vector2 direction = (Vector2)targetPos - currentPos;

        if (direction.magnitude > 0.1f)
        {
            rb.linearVelocity = direction * speed; 
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
