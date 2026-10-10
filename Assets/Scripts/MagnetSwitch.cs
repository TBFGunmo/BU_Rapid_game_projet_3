using System.Collections;
using UnityEngine;

public class MagnetSwitch : MonoBehaviour
{
    public Rigidbody2D phaMorRb;
    public SpriteRenderer buttonRenderer;

    private bool isOnButton = false;

    [Header("Color")]
    public Color magnetOnColor = Color.green;
    public Color magnetOffColor = Color.gray;
    public Color magnetHover = Color.gray;

    public float pullUpSpeed = 5f; 

    private bool isMagnetOn = true;
    private Vector2 phaMorStartPos;


    [Header("Timer")]
    public float ActiveTime = 1f;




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

    private void Update()
    {
        if (isOnButton) 
        {
            if (Input.GetMouseButtonDown(0) && isMagnetOn)
            {
                TurnOffMagnet();
            }

            if (isMagnetOn)
            {
                buttonRenderer.color = magnetHover;
            }
        }
    }

    #region OnTrigger

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<SoulCrab>())
        {
            isOnButton = true;
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<SoulCrab>())
        {
            isOnButton = false;
            if (isMagnetOn)
            {
                buttonRenderer.color = magnetOnColor;
            }
        }
    }

    #endregion

    #region Active Megnet

    void TurnOffMagnet()
    {
        isMagnetOn = false;
        if (buttonRenderer != null) buttonRenderer.color = magnetOffColor;

        if (phaMorRb != null)
        {
            phaMorRb.gravityScale = 1f;
        }

        StartCoroutine("MagnetTimer");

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


    IEnumerator MagnetTimer() 
    {
        yield return new WaitForSeconds(ActiveTime);
        TurnOnMagnet();
    }

    #endregion
}