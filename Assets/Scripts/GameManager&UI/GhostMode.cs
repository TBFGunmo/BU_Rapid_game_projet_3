using System.Collections;
using UnityEngine;

public class GhostMode : MonoBehaviour
{
    [Header("Self OBJ")]
    public GameObject[] Normal_gameObjectsViSual;
    public GameObject[] Ghost_gameObjectsViSual;
    public GameObject GhostGroup;

    [Header("Ghost Mode")]
    private bool isGhostMode = false;

    public Color setGhostColor;
    public bool showOnGhostMode = false;

    private float fadeDuration = 0.2f;



    private void Update()
    {
        ChangeMode();
    }


    #region VisualMode
    private void ChangeMode()
    {
        if (GameManager.Instance.isGhostMode && !isGhostMode)
        {
            isGhostMode = true;

            foreach (GameObject gameOBJ in Normal_gameObjectsViSual)
            {
                if (!gameOBJ) { continue; }
                SpriteRenderer objSprite = gameOBJ.GetComponent<SpriteRenderer>();

                if (!objSprite) { continue; }


                StartCoroutine(FadeAlpha(GameManager.Instance.ghostAlpha.a, fadeDuration, objSprite));
                //Color newColor = objSprite.color;
                //newColor.a = GameManager.Instance.ghostAlpha.a;
                //objSprite.color = newColor;
            }

            if (showOnGhostMode)
            {
                GhostGroup.SetActive(true);
                foreach (GameObject gameOBJ in Ghost_gameObjectsViSual)
                {
                    if (!gameOBJ) { continue; }

                    SpriteRenderer objSprite = gameOBJ.GetComponent<SpriteRenderer>();

                    if (!objSprite) { continue; }

                    Color newColor = objSprite.color;
                    newColor = setGhostColor;
                    newColor.a = 0;
                    objSprite.color = newColor;

                    StartCoroutine(FadeAlpha(1, fadeDuration+1, objSprite));


                }
            }
        }

        if (!GameManager.Instance.isGhostMode && isGhostMode)
        {
            isGhostMode = false;

            foreach (GameObject gameOBJ in Normal_gameObjectsViSual)
            {
                if (!gameOBJ) { continue; }
                SpriteRenderer objSprite = gameOBJ.GetComponent<SpriteRenderer>();
                if (!objSprite) { continue; }

                StartCoroutine(FadeAlpha(1, fadeDuration, objSprite));
            }

            if (showOnGhostMode)
            {
                GhostGroup.SetActive(false);
            }

        }
    }

    #endregion

    #region Lerb Fade in/Out

    private IEnumerator FadeAlpha(float targetA, float duration, SpriteRenderer objSprite)
    {
        Color startColor = objSprite.color;
        float startA = startColor.a;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            // คำนวณเวลาที่ผ่านไป
            elapsedTime += Time.deltaTime;

            // ค่อยๆ เปลี่ยนค่าจากจุดเริ่มต้น ไปหาเป้าหมาย
            float newAlpha = Mathf.Lerp(startA, targetA, elapsedTime / duration);

            // อัปเดตสี
            objSprite.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);

            // รอเฟรมถัดไป
            yield return null;
        }

    }
    #endregion
}
