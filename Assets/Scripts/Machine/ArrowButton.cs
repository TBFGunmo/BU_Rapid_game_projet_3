using UnityEngine;

public class ArrowButton : MonoBehaviour
{
    [Header("Setting System")]
    public Crab crab;      
    public float beltForce = -5f;

    [Header("Color Settings")]
    public Color pressedColor = Color.green;
    public Color hoverColor = Color.yellow;
    private Color normalColor;
    private SpriteRenderer sr;

    private bool isButtonOn = false;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) normalColor = sr.color;
    }

    void Update()
    {
        if (isButtonOn)
        {
            if (Input.GetMouseButton(0))
            {
                if (sr != null) sr.color = pressedColor;
                if (crab != null) crab.beltSpeed = beltForce;
            }
            else
            {
                if (sr != null) sr.color = hoverColor;
                if (crab != null) crab.beltSpeed = 0f;
            }
        }
    }

    #region OnTrigger Events
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<SoulCrab>())
        {
           isButtonOn = true;
           if (sr != null) sr.color = hoverColor;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<SoulCrab>())
        {
            isButtonOn = false;

            if (sr != null) sr.color = normalColor;
            if (crab != null) crab.beltSpeed = 0f;
        }
    }

    #endregion
}