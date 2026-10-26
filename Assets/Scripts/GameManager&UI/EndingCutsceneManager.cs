using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public float splashSoundDelay = 0.8f;

    [Header("End Scene Settings")]
    public float waitTimetoEnd = 2f;
    public float fadeTextDuration = 1f;
    public GameObject[] UIFade;
    public Image fadeImage;

    private bool canExit = false;
    private bool isExiting = false;

    private void Start()
    {
        if (fadeCanvasGroup != null) fadeCanvasGroup.alpha = 1f;

        if (crabRb != null) crabRb.bodyType = RigidbodyType2D.Kinematic;

        if (mainCamera == null) mainCamera = Camera.main;
        if (mainCamera != null) mainCamera.orthographicSize = startZoomSize;

        if (UIFade != null)
        {
            foreach (GameObject obj in UIFade)
            {
                if (obj != null)
                {
                    TextMeshProUGUI txt = obj.GetComponent<TextMeshProUGUI>();
                    if (txt != null)
                    {
                        Color c = txt.color;
                        c.a = 0f;
                        txt.color = c;
                    }
                }
            }
        }

        StartCoroutine(VisualEffectsRoutine());
        StartCoroutine(CrabLaunchRoutine());
    }

    private void Update()
    {
        if (canExit && !isExiting && Input.GetKeyDown(KeyCode.Space))
        {
            isExiting = true;
            StartCoroutine(FadeAndLoadMainMenu());
        }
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

        yield return new WaitForSeconds(waitTimetoEnd);
        StartCoroutine(EndGameRoutine());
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

        yield return new WaitForSeconds(splashSoundDelay);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.endingSplashSFX);
    }

 
    private IEnumerator EndGameRoutine() 
    {
        float elapsedTime = 0f;


        TextMeshProUGUI[] texts = new TextMeshProUGUI[UIFade.Length];
        for (int i = 0; i < UIFade.Length; i++)
        {
            texts[i] = UIFade[i].GetComponent<TextMeshProUGUI>();
        }

        while (elapsedTime < fadeTextDuration)
        {
            elapsedTime += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeTextDuration);

            foreach (TextMeshProUGUI txt in texts)
            {
                if (txt != null)
                {
                    Color c = txt.color;
                    c.a = currentAlpha;
                    txt.color = c;
                }
            }

            yield return null;
        }

        foreach (TextMeshProUGUI txt in texts)
        {
            if (txt != null)
            {
                Color c = txt.color;
                c.a = 1f;
                txt.color = c;
            }
        }

        canExit = true;
    }

    private IEnumerator FadeAndLoadMainMenu()
    {
        float elapsedTime = 0f;

        if (fadeCanvasGroup != null)
        {
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;

                fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);

                float currentTextAlpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                foreach (GameObject obj in UIFade)
                {
                    if (obj != null)
                    {
                        TextMeshProUGUI txt = obj.GetComponent<TextMeshProUGUI>();
                        if (txt != null)
                        {
                            Color c = txt.color;
                            c.a = currentTextAlpha;
                            txt.color = c;
                        }
                    }
                }

                yield return null;
            }
            fadeCanvasGroup.alpha = 1f;
        }
        else
        {
            yield return new WaitForSeconds(fadeDuration);
        }

        SceneManager.LoadScene("MainMenu");
    }
}