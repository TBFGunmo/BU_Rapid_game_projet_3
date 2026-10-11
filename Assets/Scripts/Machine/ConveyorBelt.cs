using UnityEngine;

public class ConveyorBelt : ObstacleBase
{
    private SurfaceEffector2D effector;
    
    void Start()
    {
        effector = GetComponent<SurfaceEffector2D>();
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
