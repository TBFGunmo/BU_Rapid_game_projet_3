using System.Collections;
using UnityEngine;

public class MagnetMachine : ObstacleBase
{
    [Header("Phamor Setting")]
    public GameObject dropPhaMorPos;
    public float dropTimer = 0.3f;
    public float pullUpTimer = 2f;
    public float closePotTimer = 2f;

    private Vector3 topPosition;
    private Vector3 bottomPosition;
    private bool isMagnetOn = true;


    void Start()
    {
        topPosition = transform.position;
        if (dropPhaMorPos != null)
        {
            bottomPosition = dropPhaMorPos.transform.position;
            dropPhaMorPos.SetActive(false);
        }
       

    }

    public override void ActivateObstacle()
    {
        if (isMagnetOn) 
        {
            StartCoroutine(MagnetRoutine());
        }
    }

    #region Active Megnet

    IEnumerator MagnetRoutine()
    {
        isMagnetOn = false;

        float pastTime = 0f;
        Vector3 startPos = transform.position;

        while (pastTime < dropTimer)
        {

            float t = Mathf.Clamp01(pastTime / dropTimer);
            t = Mathf.Clamp01(t);

            transform.position = Vector3.Lerp(startPos, bottomPosition, t);
            pastTime += Time.deltaTime;
            yield return null;
        }

        transform.position = bottomPosition;

        yield return new WaitForSeconds(closePotTimer);

        pastTime = 0f;
        startPos = transform.position;

        while (pastTime < pullUpTimer)
        {
            float t = Mathf.InverseLerp(0f, pullUpTimer, pastTime);
            t = Mathf.Clamp01(t);

            transform.position = Vector3.Lerp(startPos, topPosition, t);
            pastTime += Time.deltaTime;

            yield return null;
        }

        transform.position = topPosition;

        isMagnetOn = true;

    }

    #endregion
}