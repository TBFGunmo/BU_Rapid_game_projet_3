using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainmenuManager : MonoBehaviour
{
    private bool pressStart = false;
    public Rigidbody2D cutSceneRB;
    public Camera mainCamera;
    public Camera cutSceneCamera;
    public float transitionDuration = 2f;
    public GameObject pauseMenuPanel;

    [Header("Fade Settings")]
    public Image fadeImage;
    public float fadeTextDuration = 1f;
    public float fadeDuration = 1f;
    public float lateChangeScene = 1f;

    public GameObject[] UIFade;

    public bool isEnd = false;


    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.menuBGM);
        }
    }

    private void Update()
    {
        if (!pressStart && !isEnd) 
        {
            if (Input.GetKeyDown(KeyCode.Space)) 
            {
                StartCoroutine(PlayPipeSoundWithDelay());

                pressStart = true;
                StartTransition();
            }
        }
    }

    #region transitionCamera
    public void StartTransition()
    {
        StartCoroutine(FadeUI());
        StartCoroutine(MoveCameraSmoothly());
    }

    private IEnumerator MoveCameraSmoothly()
    {
        float elapsedTime = 0f;

        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;

        Vector3 targetPos = cutSceneCamera.transform.position;
        Quaternion targetRot = cutSceneCamera.transform.rotation;

        while (elapsedTime < transitionDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / transitionDuration;

            t = Mathf.SmoothStep(0f, 1f, t);

            mainCamera.transform.position = Vector3.Lerp(startPos, targetPos, t);
            mainCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

            yield return null; 
        }

        mainCamera.transform.position = targetPos;
        mainCamera.transform.rotation = targetRot;

        mainCamera.gameObject.SetActive(false);
        cutSceneCamera.gameObject.SetActive(true);

        CrabFall();
        


    }

    IEnumerator FadeUI()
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
            float currentAlpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTextDuration);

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
                c.a = 0f; 
                txt.color = c;
            }
        }
    }

    #endregion

    #region cutScene
    private void CrabFall()
    {
        if (!isEnd) 
        { 
            cutSceneRB.gravityScale = 1f; 
        }
        StartCoroutine(FadeScrene());
    }

    IEnumerator FadeScrene() 
    {
        float elapsedTime = 0f;
        fadeImage.gameObject.SetActive(true);
        Color currentColor = fadeImage.color;
        currentColor.a = 0f;
        fadeImage.color = currentColor;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            currentColor.a = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            fadeImage.color = currentColor;

            yield return null;
        }

        currentColor.a = 1f;
        fadeImage.color = currentColor;

        yield return new WaitForSeconds(lateChangeScene);

        if (!isEnd)
        {
            SceneManager.LoadSceneAsync("GamePlay");
        }
        else 
        {
            SceneManager.LoadScene("Ending");
        }

    }

    #endregion


    #region Endgame

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) 
        {
            if (isEnd) 
            {
                StartCoroutine(FadeScrene());
            }
        }
    }

    #endregion

    #region
    private IEnumerator PlayPipeSoundWithDelay()
    {
        yield return new WaitForSeconds(3.1f); 

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.pipeFallSFX);
        }
    }
    #endregion

    #region Setting Menu

    public void OpenSettings()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
    }

    #endregion

    #region Exit Game

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    #endregion

}
