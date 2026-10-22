using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndingCutsceneManager : MonoBehaviour
{
    [Header("Fade Settings")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 2f;

    [Header("Camera Zoom Settings")]
    public Camera mainCamera;
    public float startZoomSize = 3f;  
    public float normalZoomSize = 5f; 
    public float zoomDuration = 3f;

    [Header("Crab Settings")]
    public Rigidbody2D crabRb;
    public float delayBeforeLaunch = 1.5f;
    public Vector2 launchForce = new Vector2(10f, 8f); 
    private float spinTorque = -1f; 

    private void Start()
    {
        if (fadeCanvasGroup != null) fadeCanvasGroup.alpha = 1f;

        if (crabRb != null) crabRb.bodyType = RigidbodyType2D.Kinematic;

        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera != null) mainCamera.orthographicSize = startZoomSize;

        StartCoroutine(VisualEffectsRoutine());
        StartCoroutine(CrabLaunchRoutine());
    }

    private IEnumerator VisualEffectsRoutine()
    {
        float elapsedTime = 0f;
        float maxDuration = Mathf.Max(fadeDuration, zoomDuration);

        while (elapsedTime < maxDuration)
        {
            elapsedTime += Time.deltaTime;

            if (fadeCanvasGroup != null && elapsedTime <= fadeDuration)
            {
                fadeCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            }

            if (mainCamera != null && elapsedTime <= zoomDuration)
            {
                mainCamera.orthographicSize = Mathf.Lerp(startZoomSize, normalZoomSize, elapsedTime / zoomDuration);
            }

            yield return null;
        }

        if (fadeCanvasGroup != null) fadeCanvasGroup.alpha = 0f;
        if (mainCamera != null) mainCamera.orthographicSize = normalZoomSize;
    }

    private IEnumerator CrabLaunchRoutine()
    {
        yield return new WaitForSeconds(delayBeforeLaunch);

        if (crabRb != null)
        {
            crabRb.bodyType = RigidbodyType2D.Dynamic;
            crabRb.AddForce(launchForce, ForceMode2D.Impulse);
            crabRb.AddTorque(spinTorque);

            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.endingLaunchSFX);
        }

        yield return new WaitForSeconds(1.2f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.endingSplashSFX);
    }
}