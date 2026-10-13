using UnityEngine;

public class FallDamage : MonoBehaviour
{
    [Header("Break Setting")]
    public float fatalFallHeight = 5f;
    private float breakVelocityThreshold = 15f;

    private Crab crab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        crab = gameObject.GetComponent<Crab>();
    }

    #region Calcurate
    private void OnValidate()
    {
        if (fatalFallHeight < 0) fatalFallHeight = 0;

        float gravity = Mathf.Abs(Physics2D.gravity.y);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            gravity *= rb.gravityScale;
        }

        breakVelocityThreshold = Mathf.Sqrt(2f * gravity * fatalFallHeight);
    }
    #endregion

    #region Trigger

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.magnitude >= breakVelocityThreshold)
        {
            crab.TriggerDeath();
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
    