using UnityEngine;
using System.Collections.Generic;

public class Button : MonoBehaviour
{
    [Header("Machine / Cable List")]
    public List<ObstacleBase> machinesList = new List<ObstacleBase>();
    public List<Cable> cablesList = new List<Cable>();
    private bool isCableGhost = false;

    [Header("Button Settings")]
    public SpriteRenderer buttonRenderer;
    private Color normalColor;
    private Color ghostColor;
    private bool isButtonOn = false;


    [Header("Button Hover Setting")]
    public float hoverBrightness = 0.8f; 

    [Header("Button Active Setting")]
    public float activeSaturationMultiplier = 1.5f; 
    public float activeBrightnessMultiplier = 0.9f; 


    [Header("Other Settings")]
    public bool isArrowButton = false;
    public bool startRight = true;
    public bool isMagnet = false;

    public bool ifInteractPuzzle = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (buttonRenderer != null)
        {
            normalColor = buttonRenderer.color;
            ghostColor = gameObject.GetComponent<GhostMode>().setGhostColor;
        }

        if (isArrowButton) 
        {
            if (!startRight) 
            {
                buttonRenderer.flipX = true;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isButtonOn)
        {
            if (Input.GetMouseButtonDown(0) || isMagnet)
            {
                if (buttonRenderer != null) SetActiveColor();

                if (isArrowButton) 
                {
                    buttonRenderer.flipX = !buttonRenderer.flipX;
                }

                foreach (ObstacleBase obstacle in machinesList)
                {
                    if (obstacle != null)
                    {
                        obstacle.ActivateObstacle();
                    }
                }

                foreach (Cable cable in cablesList) 
                {
                    if (cable != null) 
                    {
                        cable.isActive = true;
                    }
                }
            }
        }

        if (GameManager.Instance.isGhostMode && !isCableGhost) 
        {
            isCableGhost = true;

            foreach (Cable cable in cablesList)
            {
                if (cable != null)
                {
                    cable.sprite.color = ghostColor;
                }
            }
        }
        else if (!GameManager.Instance.isGhostMode && isCableGhost) 
        {
            isCableGhost = false;
        }

    }

    #region OnTrigger

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (!ifInteractPuzzle)
        {
            if (collision.gameObject.GetComponent<SoulCrab>())
            {
                isButtonOn = true;
                if (buttonRenderer != null) SetHoverColor();
            }
        }
        else 
        {
            if (collision.gameObject.CompareTag("InteractAblePuzzle"))
            {
                if (buttonRenderer != null) SetHoverColor();

                if (isArrowButton)
                {
                    buttonRenderer.flipX = !buttonRenderer.flipX;
                }

                foreach (ObstacleBase obstacle in machinesList)
                {
                    if (obstacle != null)
                    {
                        obstacle.ActivateObstacle();
                    }
                }

                foreach (Cable cable in cablesList)
                {
                    if (cable != null)
                    {
                        cable.isActive = true;
                    }
                }

            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!ifInteractPuzzle)
        {
            if (collision.gameObject.GetComponent<SoulCrab>())
            {
                isButtonOn = false;
                if (buttonRenderer != null) buttonRenderer.color = ghostColor;
            }
        }
        else 
        {
            if (collision.gameObject.CompareTag("InteractAblePuzzle"))
            {
                if (buttonRenderer != null) buttonRenderer.color = ghostColor;

                if (isArrowButton)
                {
                    buttonRenderer.flipX = !buttonRenderer.flipX;
                }

                foreach (ObstacleBase obstacle in machinesList)
                {
                    
                    if (obstacle != null)
                    {
                        obstacle.ActivateObstacle();
                    }
                }

                foreach (Cable cable in cablesList)
                {
                    if (cable != null)
                    {
                        cable.isActive = false;
                    }
                }
            }

        }
    }


    #endregion

    #region Set Color

    private void SetHoverColor()
    {
        Color newColor = new Color(
            normalColor.r * hoverBrightness,
            normalColor.g * hoverBrightness,
            normalColor.b * hoverBrightness,
            normalColor.a
        );
        buttonRenderer.color = newColor;
    }

    private void SetActiveColor()
    {
        Color.RGBToHSV(normalColor, out float h, out float s, out float v);

        s = Mathf.Clamp01(s * activeSaturationMultiplier);

        v = Mathf.Clamp01(v * activeBrightnessMultiplier);

        Color newColor = Color.HSVToRGB(h, s, v);
        newColor.a = normalColor.a;
        buttonRenderer.color = newColor;
    }

    #endregion

}
