using UnityEngine;

public class ConveyorBelt : ObstacleBase
{
    private SurfaceEffector2D effector;

    [Header("Setting")]
    public bool leftWay = false;
    
    void Start()
    {
        effector = GetComponent<SurfaceEffector2D>();

        if (leftWay) 
        {
            effector.speed = -effector.speed;
        }

    }

    public override void ActivateObstacle()
    {
        ReverseDirection();
    }

    public void ReverseDirection()
    {
        effector.speed = -effector.speed;
    }

    public void SetSpeed(float newSpeed)
    {
        effector.speed = newSpeed;
    }

    
}
