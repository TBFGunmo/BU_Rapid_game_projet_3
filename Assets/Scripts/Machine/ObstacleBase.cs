using UnityEngine;

public abstract class ObstacleBase : MonoBehaviour
{
    [Header("Self OBJ")]
    public GameObject[] Normal_gameObjectsViSual;
    public GameObject[] Ghost_gameObjectsViSual;

    [Header("Ghost Mode")]
    private bool isGhostMode = false;

    public bool showOnGhostMode = false;

    public abstract void ActivateObstacle();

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
                SpriteRenderer objSprite = gameOBJ.GetComponent<SpriteRenderer>();
                Color newColor = objSprite.color;
                newColor.a = 10f;
                objSprite.color = newColor;
            }

            if (showOnGhostMode)
            {
                foreach (GameObject gameOBJ in Ghost_gameObjectsViSual)
                {
                    gameOBJ.SetActive(true);
                }
            }
        }

        if (!GameManager.Instance.isGhostMode && isGhostMode)
        {
            isGhostMode = false ;


            foreach (GameObject gameOBJ in Normal_gameObjectsViSual)
            {
                SpriteRenderer objSprite = gameOBJ.GetComponent<SpriteRenderer>();
                Color newColor = objSprite.color;
                newColor.a = 100f;
                objSprite.color = newColor;
            }

            if (showOnGhostMode)
            {
                foreach (GameObject gameOBJ in Ghost_gameObjectsViSual)
                {
                    gameOBJ.SetActive(false);
                }
            }

        }
    }

    #endregion

}