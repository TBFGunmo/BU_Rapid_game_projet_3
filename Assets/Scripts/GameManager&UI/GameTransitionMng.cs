using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameTransitionMng : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage; 
    public float fadeDuration = 1.5f; 

    [Header("Camera Transition")]
    public Camera mainCamera;
    public float startZoomSize = 3f;
    public float targetZoomSize = 5f;
    public float zoomDuration = 2f;

    [Header("Audio Settings")]
    public bool playPipeSoundOnStart = true;
    public float pipeSoundDelay = 0.5f;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        bool isRespawning = GameManager.hasCheckpoint;

        if (mainCamera != null)
        {
            mainCamera.orthographicSize = isRespawning ? targetZoomSize : startZoomSize;
        }

        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 1f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(true);
        }

        if (playPipeSoundOnStart && !isRespawning)
        {
            StartCoroutine(PlayPipeSoundRoutine());
        }

        StartCoroutine(TransitionRoutine(isRespawning));
    }

    #region Audio
    private IEnumerator PlayPipeSoundRoutine()
    {
        if (pipeSoundDelay > 0f)
        {
            yield return new WaitForSeconds(pipeSoundDelay);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.pipeFallSFX);
        }
    }
    #endregion

    #region Transition Routine

    IEnumerator TransitionRoutine(bool isRespawning)
    {
        float elapsedTime = 0f;
        Color currentColor = fadeImage.color;

        float maxDuration = isRespawning ? fadeDuration : Mathf.Max(fadeDuration, zoomDuration);

        while (elapsedTime < maxDuration)
        {
            elapsedTime += Time.deltaTime;

            if (fadeImage != null && elapsedTime <= fadeDuration)
            {
                currentColor.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                fadeImage.color = currentColor;
            }

            if (!isRespawning && mainCamera != null && elapsedTime <= zoomDuration)
            {
                float t = Mathf.SmoothStep(0f, 1f, elapsedTime / zoomDuration);
                mainCamera.orthographicSize = Mathf.Lerp(startZoomSize, targetZoomSize, t);
            }

            yield return null;
        }

        if (fadeImage != null)
        {
            currentColor.a = 0f;
            fadeImage.color = currentColor;
            fadeImage.gameObject.SetActive(false); 
        }

        if (mainCamera != null)
        {
            mainCamera.orthographicSize = targetZoomSize;
        }
    }

    #endregion
}