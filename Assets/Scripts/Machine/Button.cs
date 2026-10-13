using UnityEngine;
using System.Collections.Generic;

public class Button : MonoBehaviour
{
    [Header("Machine List")]
    public List<ObstacleBase> machinesList = new List<ObstacleBase>();

    [Header("Button Settings")]
    public SpriteRenderer buttonRenderer;
    private Color normalColor;
    public Color hoverColor = Color.gray;
    public Color pressedColor = Color.red;

    private bool isButtonOn = false;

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
                if (buttonRenderer != null) buttonRenderer.color = pressedColor;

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
            }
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
                if (buttonRenderer != null) buttonRenderer.color = hoverColor;
            }
        }
        else 
        {
            if (collision.gameObject.CompareTag("InteractAblePuzzle"))
            {
                if (buttonRenderer != null) buttonRenderer.color = pressedColor;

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
                if (buttonRenderer != null) buttonRenderer.color = normalColor;
            }
        }
        else 
        {
            if (collision.gameObject.CompareTag("InteractAblePuzzle"))
            {
                if (buttonRenderer != null) buttonRenderer.color = normalColor;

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
            }
        }
    }
    

    #endregion
}
