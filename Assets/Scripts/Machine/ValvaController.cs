using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ValveController : MonoBehaviour
{
    [Header("Spatula List")]
    public List<Rigidbody2D> spatulaPivots = new List<Rigidbody2D>();

    private bool isSoulCrabHovering = false;
    private bool isGrabbing = false;
    private float previousMouseAngle;
    private float grabRadius;

    [Header("Valve Settings")]
    public float limitClamp = 12f;
    public float valveResistance = 0.3f;
    public float returnSpeed = 100f;

    private float initialValveAngle;
    private List<float> initialSpatulaAngles = new List<float>();

    [Header("Cable List")]
    public List<Cable> cablesList = new List<Cable>();
    private bool isCableGhost = false;
    private Color ghostColor;

    private Color normalColor;


    private void Start()
    {
        initialValveAngle = transform.eulerAngles.z;

        normalColor = GetComponent<SpriteRenderer>().color;

        ghostColor = gameObject.GetComponent<GhostMode>().setGhostColor;

        foreach (Rigidbody2D rb in spatulaPivots)
        {
            if (rb != null)
            {
                initialSpatulaAngles.Add(rb.rotation);
            }
            else
            {
                initialSpatulaAngles.Add(0f); 
            }
        }
    }

    void Update()
    {
        if (isSoulCrabHovering && Input.GetMouseButtonDown(0))
        {
            isGrabbing = true;
            previousMouseAngle = GetMouseAngle();

            if (CameraPan.instance != null) CameraPan.instance.isCameraLocked = true;

            Vector3 mouseScreenPos = Input.mousePosition;
            Vector3 valveScreenPos = Camera.main.WorldToScreenPoint(transform.position);
            grabRadius = Vector2.Distance(mouseScreenPos, valveScreenPos);
        }

        if (Input.GetMouseButtonUp(0))
        {
            isGrabbing = false;
            if (CameraPan.instance != null) CameraPan.instance.isCameraLocked = false;
        }

        if (isGrabbing && !GameManager.Instance.isGhostMode)
        {
            isGrabbing = false;
            if (CameraPan.instance != null) CameraPan.instance.isCameraLocked = false;
        }

        if (GameManager.Instance.isGhostMode && !isCableGhost)
        {
            isCableGhost = true;

            foreach (Cable cable in cablesList)
            {
                if (cable != null)
                {
                    cable.sprite.color = ghostColor;
                }
            }
        }
        else if (!GameManager.Instance.isGhostMode && isCableGhost)
        {
            isCableGhost = false;
        }
    }

    void FixedUpdate()
    {
        if (isGrabbing)
        {
            float currentMouseAngle = GetMouseAngle();
            float deltaAngle = Mathf.DeltaAngle(previousMouseAngle, currentMouseAngle);

            deltaAngle *= valveResistance;
            deltaAngle = Mathf.Clamp(deltaAngle, -12f, limitClamp);
            transform.Rotate(0f, 0f, deltaAngle);

            foreach (Rigidbody2D rb in spatulaPivots)
            {
                if (rb != null)
                {
                    float newAngle = rb.rotation + deltaAngle;
                    rb.MoveRotation(newAngle);
                }
            }

            previousMouseAngle = currentMouseAngle;

            if (Camera.main != null && Mouse.current != null)
            {
                Vector3 valveScreenPos = Camera.main.WorldToScreenPoint(transform.position);
                Vector2 currentMousePos = Mouse.current.position.ReadValue();

                // หาว่าเมาส์ชี้ไปทางทิศไหน
                Vector2 direction = (currentMousePos - (Vector2)valveScreenPos).normalized;

                // คำนวณตำแหน่งใหม่ โดยเอาทิศทางมาคูณกับระยะห่างตอนที่กดคลิกครั้งแรก
                Vector2 lockedPos = (Vector2)valveScreenPos + (direction * grabRadius);

                // สั่งวาร์ปเมาส์ไปเกาะที่ขอบ
                Mouse.current.WarpCursorPosition(lockedPos);
            }
        }
        else
        {
            float currentValveZ = transform.eulerAngles.z;
            float newValveZ = Mathf.MoveTowardsAngle(currentValveZ, initialValveAngle, returnSpeed * Time.fixedDeltaTime);
            transform.rotation = Quaternion.Euler(0, 0, newValveZ);

            for (int i = 0; i < spatulaPivots.Count; i++)
            {
                Rigidbody2D rb = spatulaPivots[i];
                if (rb != null)
                {
                    float currentSpatulaAngle = rb.rotation;
                    float newSpatulaAngle = Mathf.MoveTowardsAngle(currentSpatulaAngle, initialSpatulaAngles[i], returnSpeed * Time.fixedDeltaTime);
                    rb.MoveRotation(newSpatulaAngle);
                }
            }
        }
    }

    private float GetMouseAngle()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 valveScreenPos = Camera.main.WorldToScreenPoint(transform.position);

        float dx = mouseScreenPos.x - valveScreenPos.x;
        float dy = mouseScreenPos.y - valveScreenPos.y;

        return Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
    }

    #region OnTrigger Events
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<SoulCrab>() != null)
        {
            isSoulCrabHovering = true;

            foreach (Cable cable in cablesList)
            {
                if (cable != null)
                {
                    cable.isActive = true;
                }
            }

        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<SoulCrab>() != null)
        {
            isSoulCrabHovering = false;
            //isGrabbing = false;
            foreach (Cable cable in cablesList)
            {
                if (cable != null)
                {
                    cable.isActive = false;
                }
            }
        }
    }
    #endregion
}