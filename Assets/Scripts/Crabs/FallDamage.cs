using UnityEngine;

public class FallDamage : MonoBehaviour
{
    [Header("Fall Damage Settings")]
    public float fallHeight = 5f;
    public int damageAmount = 1;

    [Header("Spawn Settings")]
    public float spawnImmunityTime = 2f;

    [Header("Menus")]
    public int deathMenuIndex = 0;

    [Header("Zone Immune")]
    public bool isImmuneZone = false;

    private float currentImmunityTimer;
    private CrabHealth CrabHealth;
    private Rigidbody2D rb;

    private float fallStartY;
    private bool isFalling = false;

    void Start()
    {
        CrabHealth = GetComponent<CrabHealth>();
        rb = GetComponent<Rigidbody2D>();

        currentImmunityTimer = spawnImmunityTime;
    }

    void Update()
    {
        if (currentImmunityTimer > 0)
        {
            currentImmunityTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            if (rb.linearVelocity.y < -0.1f)
            {
                if (!isFalling)
                {
                    fallStartY = transform.position.y;
                    isFalling = true;
                }
            }
            else if (rb.linearVelocity.y >= 0f)
            {
                isFalling = false;
            }
        }
    }

    #region Trigger
    private void OnCollisionEnter2D(Collision2D collision)
    {
        bool hitGround = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                hitGround = true;
                break;
            }
        }

        if (hitGround)
        {
            if (currentImmunityTimer > 0 || isImmuneZone)
            {
                isFalling = false;
                return;
            }

            if (isFalling)
            {
                float actualFallDistance = fallStartY - transform.position.y;

                if (actualFallDistance >= fallHeight)
                {
                    if (CrabHealth != null)
                    {
                        CrabHealth.TakeDamage(damageAmount, deathMenuIndex);
                    }
                }

                isFalling = false;
            }
        }
    }
    #endregion

    #region GizmoVisual
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + (Vector3.down * fallHeight);

        Gizmos.DrawLine(startPosition, endPosition);
        Gizmos.DrawLine(endPosition + Vector3.left * 0.5f, endPosition + Vector3.right * 0.5f);
    }
    #endregion
}