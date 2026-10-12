using UnityEngine;

public class Crab : MonoBehaviour
{
    [Header("Crab Settings")]
    //public float speed = 5f;
    //public float beltSpeed = 0f;
    private Rigidbody2D rb;

    public Vector3 startPosition;
    public Vector3 currentCheckPoint;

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
        //if (Input.GetKeyDown(KeyCode.P))
        //{
        //    GameManager.Instance.PlayerDied();
        //}
    }

    #region Death

    public void TriggerDeath() 
    {
        GameManager.Instance.PlayerDied();
    }




    #endregion


}
