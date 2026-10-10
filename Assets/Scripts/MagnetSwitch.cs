using UnityEngine;

public class MagnetSwitch : MonoBehaviour
{
    public Rigidbody2D phaMorRb;
    public SpriteRenderer buttonRenderer;

    public Color magnetOnColor = Color.green;
    public Color magnetOffColor = Color.gray;

    public float pullUpSpeed = 5f; 

    private bool isMagnetOn = true;
    private Vector2 phaMorStartPos; 

    void Start()
    {
        if (buttonRenderer != null)
        {
            buttonRenderer.color = magnetOnColor;
        }

        if (phaMorRb != null)
        {
            phaMorStartPos = phaMorRb.position;
            phaMorRb.gravityScale = 0f;
        }
    }

    void FixedUpdate()
    {
        if (isMagnetOn && phaMorRb != null)
        {
            if (Vector2.Distance(phaMorRb.position, phaMorStartPos) > 0.01f)
            {
                Vector2 nextPos = Vector2.MoveTowards(phaMorRb.position, phaMorStartPos, pullUpSpeed * Time.fixedDeltaTime);
                phaMorRb.MovePosition(nextPos);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMagnetOn && collision.gameObject.GetComponent<SoulCrab>() != null)
        {
            TurnOffMagnet();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (!isMagnetOn && collision.gameObject.GetComponent<SoulCrab>() != null)
        {
            TurnOnMagnet();
        }
    }

    void TurnOffMagnet()
    {
        isMagnetOn = false;
        if (buttonRenderer != null) buttonRenderer.color = magnetOffColor;

        if (phaMorRb != null)
        {
            phaMorRb.gravityScale = 1f;
        }
    }

    void TurnOnMagnet()
    {
        isMagnetOn = true;
        if (buttonRenderer != null) buttonRenderer.color = magnetOnColor;

        if (phaMorRb != null)
        {
            phaMorRb.gravityScale = 0f;
            phaMorRb.linearVelocity = Vector2.zero;
        }
    }
}