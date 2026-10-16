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

                Color newColor = objSprite.color;
                newColor.a = GameManager.Instance.ghostAlpha.a;
                objSprite.color = newColor;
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
                    objSprite.color = newColor;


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
                Color newColor = objSprite.color;
                newColor.a = 1;
                objSprite.color = newColor;
            }

            if (showOnGhostMode)
            {
                GhostGroup.SetActive(false);
            }

        }
    }

    #endregion
}
