using UnityEngine;

public class DangerZone : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeRadius = 15f;
    public float shakeDuration = 0.2f;
    public float shakeIntensity = 0.05f;

    [Header("Anim Setting")]
    public string isScared = "IsScared";

    [Header("Sound Settings")]
    public float soundInterval = 1.5f; 
    private float soundTimer = 0f;
    private bool isCrabInside = false;

    private void Update()
    {
        if (isCrabInside)
        {
            soundTimer -= Time.deltaTime;
            if (soundTimer <= 0f)
            {
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.crabDangerFearSFX);
                }
                soundTimer = soundInterval;
            }
        }
    }

    #region OnTrigger Events

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            if (CameraPan.instance != null)
            {
                CameraPan.instance.TriggerShakeAtPosition(transform.position, shakeRadius, shakeDuration, shakeIntensity);
            }

            Animator crabAnim = collision.GetComponentInChildren<Animator>();
            if (crabAnim != null)
            {
                crabAnim.SetBool(isScared, true);
            }

            isCrabInside = true;
            soundTimer = 0f;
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
            isCrabInside = false; 
        }
    }

    #endregion

}
