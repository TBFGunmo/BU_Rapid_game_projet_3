using UnityEngine;

public class PopupWord : MonoBehaviour
{

    [Header("Popup Word Settings")]
    public float popupSpeed = 1f; 
    public float destroyTime = 1.5f;
    public float fadeSpeed = 2f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float fadeTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            originalColor = spriteRenderer.color;
        }

        Destroy(gameObject, destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * popupSpeed * Time.deltaTime);

        fadeTimer += Time.deltaTime;
        if (fadeTimer > (destroyTime / 2f) && spriteRenderer != null)
        {
            float alpha = Mathf.Lerp(originalColor.a, 0f, (fadeTimer - (destroyTime / 2f)) / (destroyTime / 2f));
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
        }
    }
}
