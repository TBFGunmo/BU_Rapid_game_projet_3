using UnityEngine;

public class DangerZone : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeRadius = 15f;
    public float shakeDuration = 0.2f;
    public float shakeIntensity = 0.05f;

    [Header("Anim Setting")]
    public string isScared = "IsScared";


    #region OnTrigger Events

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (CameraPan.instance != null)
        {
            CameraPan.instance.TriggerShakeAtPosition(transform.position, shakeRadius, shakeDuration, shakeIntensity);
        }

        Animator crabAnim = collision.GetComponentInChildren<Animator>();
        if (crabAnim != null)
        {
            crabAnim.SetBool(isScared, true);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.crabDangerFearSFX);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
          
            Animator crabAnim = collision.GetComponentInChildren<Animator>();
            if (crabAnim != null)
            {
                crabAnim.SetBool(isScared, false);
            }
        }
    }

    #endregion

}
