using UnityEngine;
using System.Collections;

public class HydraulicMachine : MonoBehaviour
{
    [Header("Setting System")]
    public float distanceToDrop = 2f; 
    public float moveSpeed = 5f;
    public float minWaitTime = 1f;
    public float maxWaitTime = 3f;

    private Vector3 topPosition;
    private Vector3 bottomPosition;

    void Start()
    {
        topPosition = transform.position;
        bottomPosition = new Vector3(transform.position.x, transform.position.y - distanceToDrop, transform.position.z);

        StartCoroutine(HydraulicRoutine());
    }

    IEnumerator HydraulicRoutine()
    {
        while (true)
        {
            float randomWait = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(randomWait);

            //Move Down
            while (transform.position != bottomPosition)
            {
                transform.position = Vector3.MoveTowards(transform.position, bottomPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            // Move Back Up
            while (transform.position != topPosition)
            {
                transform.position = Vector3.MoveTowards(transform.position, topPosition, moveSpeed * Time.deltaTime);
                yield return null;
            }
        }
    }
}
