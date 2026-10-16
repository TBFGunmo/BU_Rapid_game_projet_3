using UnityEngine;

public class BeltDirection : MonoBehaviour
{
    private SurfaceEffector2D surfaceBelt;
    public GameObject circleIndicator;

    public float spinSpeedMultiplier = 50f; 

    void Start()
    {
        if (surfaceBelt == null)
        {
            surfaceBelt = GetComponent<SurfaceEffector2D>();
        }
    }

    void Update()
    {

        if (surfaceBelt != null && circleIndicator != null)
        {
            float currentSpeed = surfaceBelt.speed;
            float spinAmount = -currentSpeed * spinSpeedMultiplier * Time.deltaTime;

            circleIndicator.transform.Rotate(0f, 0f, spinAmount);
        }
    }
}