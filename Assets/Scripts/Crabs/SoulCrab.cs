using UnityEngine;
using UnityEngine.InputSystem;

public class SoulCrab : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    public float screenMargin = 50f;
    public Vector3 headOffset = new Vector3(0f, 0.8f, 0f);
    private float warpCooldown = 0f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined; //lock cursor in frame
    }

    void FixedUpdate()
    {
        if (warpCooldown > 0f)
        {
            warpCooldown -= Time.fixedDeltaTime;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            return;
        }

        if (Camera.main == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();

        float clampedX = Mathf.Clamp(mousePos.x, screenMargin, Screen.width - screenMargin);
        float clampedY = Mathf.Clamp(mousePos.y, screenMargin, Screen.height - screenMargin);

        Vector3 mouseScreenPos = new Vector3(clampedX, clampedY, Mathf.Abs(Camera.main.transform.position.z));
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
            rb.position = targetPos;
        }
    }

    #region ResetToCrab
    public void ResetToCrab(Transform crabTransform, bool pullMouse = false)
    {
        if (crabTransform == null) return;

        Vector3 spawnPos = crabTransform.position + headOffset;
        spawnPos.z = 0f;

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = spawnPos;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            transform.position = spawnPos;
        }

        if (pullMouse && Camera.main != null && Mouse.current != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(spawnPos);
            Mouse.current.WarpCursorPosition(new Vector2(screenPos.x, screenPos.y));

            warpCooldown = 0.1f;
        }
    }

    #endregion

    #region SnapToMouse
    public void SnapToMouse()
    {
        if (Camera.main == null || Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        float clampedX = Mathf.Clamp(mousePos.x, screenMargin, Screen.width - screenMargin);
        float clampedY = Mathf.Clamp(mousePos.y, screenMargin, Screen.height - screenMargin);

        Vector3 mouseScreenPos = new Vector3(clampedX, clampedY, Mathf.Abs(Camera.main.transform.position.z));
        Vector3 targetPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        targetPos.z = 0f;

        if (rb == null) rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = targetPos;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            transform.position = targetPos;
        }
    }
    #endregion

}