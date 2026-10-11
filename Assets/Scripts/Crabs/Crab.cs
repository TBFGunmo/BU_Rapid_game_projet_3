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

        startPosition = transform.position;
        currentCheckPoint = startPosition;
    }

    // Update is called once per frame
    void Update()
    {
        //float totalSpeed = speed + beltSpeed;
        //rb.linearVelocity = new Vector2(totalSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.P))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        transform.position = currentCheckPoint;
    }

    public void UpdateCheckpoint(Vector3 newPos)
    {
        currentCheckPoint = newPos;
    }
}
