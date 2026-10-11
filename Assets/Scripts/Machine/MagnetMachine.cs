using System.Collections;
using UnityEngine;

public class MagnetObstacle : ObstacleBase
{
    [Header("Phamor Setting")]
    public Rigidbody2D phaMorRb;
    public float pullUpSpeed = 5f;
    public float ActiveTime = 1f;

    private bool isMagnetOn = true;
    private Vector2 phaMorStartPos;

    void Start()
    {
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

    public override void ActivateObstacle()
    {
        if (isMagnetOn) 
        {
            TurnOffMagnet();
        }
    }

    #region Active Megnet

    void TurnOffMagnet()
    {
        isMagnetOn = false;

        if (phaMorRb != null)
        {
            phaMorRb.gravityScale = 1f;
        }

        StartCoroutine(MagnetTimer());
    }

    void TurnOnMagnet()
    {
        isMagnetOn = true;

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