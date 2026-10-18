using UnityEngine;

public class FallDamage : MonoBehaviour
{
    [Header("Fall Damage Settings")]
    public float damageFallHeight = 5f;
    public int damageAmount = 1; 
    private float breakVelocityThreshold = 15f;

    [Header("Spawn Settings")]
    public bool ignoreFirstFall = true;
    private bool hasLandedOnce = false;

    private CrabHealth CrabHealth;
    private Rigidbody2D rb;
    private float currentFallSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CrabHealth = GetComponent<CrabHealth>();
        rb = GetComponent<Rigidbody2D>();
        Calculate();

    }

    private void OnValidate()
    {
        Calculate();
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            currentFallSpeed = rb.linearVelocity.y;
        }
    }

    #region Calcurate
    private void Calculate()
    {
        if (damageFallHeight < 0) damageFallHeight = 0;

        float gravity = Mathf.Abs(Physics2D.gravity.y);

        Rigidbody2D tempRb = GetComponent<Rigidbody2D>();
        if (tempRb != null)
        {
            gravity *= tempRb.gravityScale;
        }

        breakVelocityThreshold = Mathf.Sqrt(2f * gravity * damageFallHeight);
    }
    #endregion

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
            if (ignoreFirstFall && !hasLandedOnce)
            {
                hasLandedOnce = true; 
                return; 
            }

            hasLandedOnce = true;

            if (currentFallSpeed <= -breakVelocityThreshold)
            {
                print($"Fall damage applied! Fall speed: {currentFallSpeed}, Threshold: {-breakVelocityThreshold}");
                CrabHealth.TakeDamage(damageAmount);
            }
        }
    }
    #endregion

        #region GizmoVisual
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + (Vector3.down * damageFallHeight);

        Gizmos.DrawLine(startPosition, endPosition);

        Gizmos.DrawLine(endPosition + Vector3.left * 0.5f, endPosition + Vector3.right * 0.5f);
    }
    #endregion
}
    