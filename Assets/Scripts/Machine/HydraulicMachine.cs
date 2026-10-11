using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HydraulicMachine : MonoBehaviour
{
    [Header("Pattern List")]
    public List<bool> patternMachine = new List<bool>();

    [Header("Setting System")]
    public float delayTime = 0.5f;
    private float timer = 2f;

    public GameObject activePos;
    public GameObject selfObj;

    private Vector3 topPosition;
    public Vector3 bottomPosition;

    void Start()
    {
        topPosition = selfObj.transform.position;
        bottomPosition = activePos.transform.position;

        if (activePos != null)
        {
            activePos.SetActive(false);
        }

        StartCoroutine(HydraulicRoutine());
    }

    IEnumerator HydraulicRoutine()
    {
        while (true)
        {
            //print("Starting Hydraulic Routine");

            foreach (bool isActive in patternMachine)
            {
                //print("Current Pattern: " + isActive);

                if (isActive)
                {
                    float pastTime = 0f;
                    Vector3 startPos = selfObj.transform.position;

                    while (pastTime < timer)
                    {
                        float t = Mathf.InverseLerp (0f, timer, pastTime);
                        t = Mathf.Clamp01(t);

                        selfObj.transform.position = Vector3.Lerp(startPos, bottomPosition,t);
                        pastTime += Time.deltaTime;

                        yield return null;

                    }
                }

                else
                {

                    float pastTime = 0f;
                    Vector3 startPos = selfObj.transform.position;

                    while (pastTime < timer)
                    {
                        float t = Mathf.InverseLerp(0f, timer, pastTime);
                        t = Mathf.Clamp01(t);

                        selfObj.transform.position = Vector3.Lerp(startPos, topPosition, t);
                        pastTime += Time.deltaTime;

                        yield return null;

                    }
                }

                yield return new WaitForSeconds(delayTime);
            }

        }
    }
}
