using UnityEngine;

public class Fan : ObstacleBase
{
    [Header("Setting")]
    public bool isPull = false;
    public float currentMagnitude;

    [Header("Active Mode | default close/open")]
    public bool switchForce = false;

    private bool isOpen = true;

    [Header("Other Object")]
    public GameObject[] arrow;
    public Color arrowColor;
    public AreaEffector2D effector;

    private bool isGhostMode = false;
    

    private void Start()
    {
        foreach(GameObject go in arrow) 
        {
            go.SetActive(false);
        }

        if (isPull) 
        {
            effector.forceMagnitude = -effector.forceMagnitude;
        }

        //currentMagnitude = effector.forceMagnitude;

    }

    private void Update()
    {
        if (GameManager.Instance.isGhostMode && !isGhostMode) 
        {
            isGhostMode = true;

            foreach (GameObject go in arrow)
            {
                go.SetActive(false);
            }
        }
    }

    private void OnValidate()
    {

        foreach (GameObject go in arrow)
        {
            SpriteRenderer spriteRenderer = go.GetComponent<SpriteRenderer>();
            spriteRenderer.flipX = isPull;
            spriteRenderer.color = arrowColor;
        }

        effector.forceMagnitude = currentMagnitude;

    }

    public override void ActivateObstacle()
    {
        if (switchForce) 
        {
            effector.forceMagnitude = -effector.forceMagnitude;
        }
        else //default 
        {
            if (isOpen) 
            {
                isOpen = false;
                effector.forceMagnitude = 0;
            }
            else 
            {
                isOpen = true;
                effector.forceMagnitude = currentMagnitude;
            }
        }
    }


    
}
