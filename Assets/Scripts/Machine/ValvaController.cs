using System.Collections.Generic;
using UnityEngine;

public class ValveController : MonoBehaviour
{
    [Header("Spatula List")]
    public List<Rigidbody2D> spatulaPivots = new List<Rigidbody2D>();

    private bool isSoulCrabHovering = false;
    private bool isGrabbing = false;
    private float previousMouseAngle;

    public float limitClamp = 12f;

    public float valveResistance = 0.3f;

    void Update()
    {
        if (isSoulCrabHovering && Input.GetMouseButtonDown(0))
        {
            isGrabbing = true;
            previousMouseAngle = GetMouseAngle();
        }

        if (Input.GetMouseButtonUp(0))
        {
            isGrabbing = false;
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
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<SoulCrab>() != null)
        {
            isSoulCrabHovering = false;
            //isGrabbing = false;
        }
    }
    #endregion
}