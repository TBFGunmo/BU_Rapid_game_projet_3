using UnityEngine;

public class FallDamage : MonoBehaviour
{
    [Header("Break Setting")]
    public float fatalFallHeight = 5f;
    private float breakVelocityThreshold = 15f;

    private Crab crab;
    private Rigidbody2D rb;
    private float currentFallSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        crab = GetComponent<Crab>();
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
        if (fatalFallHeight < 0) fatalFallHeight = 0;

        float gravity = Mathf.Abs(Physics2D.gravity.y);

        Rigidbody2D tempRb = GetComponent<Rigidbody2D>();
        if (tempRb != null)
        {
            gravity *= tempRb.gravityScale;
        }

        breakVelocityThreshold = Mathf.Sqrt(2f * gravity * fatalFallHeight);
    }
    #endregion

    #region Trigger

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentFallSpeed <= -breakVelocityThreshold)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    crab.TriggerDeath();
                    break;
                }
            }
        }
    }
    #endregion

    #region GizmoVisual
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Vector3 startPosition = transform.position;
        Vector3 endPosition = startPosition + (Vector3.down * fatalFallHeight);

        Gizmos.DrawLine(startPosition, endPosition);

        Gizmos.DrawLine(endPosition + Vector3.left * 0.5f, endPosition + Vector3.right * 0.5f);
    }
    #endregion
}
    