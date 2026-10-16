using UnityEngine;

public class Crab : MonoBehaviour
{
    [Header("Crab Settings")]
    //public float speed = 5f;
    //public float beltSpeed = 0f;
    private Rigidbody2D rb;

    public Vector3 startPosition;
    public Vector3 currentCheckPoint;

    private bool holdSpace = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (GameManager.hasCheckpoint)
        {
            transform.position = GameManager.lastCheckpointPos;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.PlayerDied();
        }

        if (Input.GetKey(KeyCode.Space))
        {
            if (!holdSpace)
            {
                holdSpace = true;
                GameManager.Instance.CallGhostMode();
                //print("on Ghost mode");
            }
        }
        else 
        {
            if (holdSpace)
            {
                holdSpace = false;
                GameManager.Instance.CallGhostMode();
                CameraPan.instance.ResetCameraCenter();
                //print("off Ghost mode");
            }
        }

    }

    #region Death

    public void TriggerDeath() 
    {
        GameManager.Instance.PlayerDied();
    }


    #endregion


}
