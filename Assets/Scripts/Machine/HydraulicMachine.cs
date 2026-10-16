using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HydraulicMachine : ObstacleBase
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

    [Header("Crush Setting")]
    public float crushBounceDistance = 1f; 
    public float crushSpeed = 0.15f; 
    public float crabBounce = 0.1f;
    private bool isCrushing = false;
    private Coroutine crushRoutine;

    [Header("Camera Settings")]
    public float zoomSize = 3f;
    public float shakeIntensity = 0.2f; 
    private Camera mainCam;
    private float originalCamSize;
    private Vector3 originalCamPos;

    void Start()
    {
        topPosition = selfObj.transform.position;
        bottomPosition = activePos.transform.position;

        if (activePos != null)
        {
            activePos.SetActive(false);
        }

        mainCam = Camera.main;
        if (mainCam != null)
        {
            originalCamSize = mainCam.orthographicSize;
            originalCamPos = mainCam.transform.position;
        }

        crushRoutine = StartCoroutine(HydraulicRoutine());
    }


    #region IEnumerator Routines

    IEnumerator HydraulicRoutine()
    {
        while (true)
        {
            foreach (bool isActive in patternMachine)
            {
                if (isCrushing) yield break;

                float pastTime = 0f;
                Vector3 startPos = selfObj.transform.position;
                Vector3 targetPos = isActive ? bottomPosition : topPosition;

                while (pastTime < timer)
                {
                    if (isCrushing) yield break;

                    float t = Mathf.InverseLerp(0f, timer, pastTime);
                    t = Mathf.Clamp01(t);

                    selfObj.transform.position = Vector3.Lerp(startPos, targetPos, t);
                    pastTime += Time.deltaTime;

                    yield return null;
                }
                yield return new WaitForSeconds(delayTime);
            }
        }
    }

    IEnumerator CrushAndShakeRoutine(CrabHealth crab, Collider2D crabCol, Collider2D[] pressColliders)
    {
        Vector3 targetCrushPos = new Vector3(selfObj.transform.position.x, crab.transform.position.y + 0.3f, selfObj.transform.position.z);
        Vector3 bouncePos = targetCrushPos + new Vector3(0, crushBounceDistance, 0);

        Rigidbody2D crabRb = crab.GetComponent<Rigidbody2D>();

        for (int i = 0; i < 3; i++)
        {
            float t = 0;
            Vector3 startPos = selfObj.transform.position;
            while (t < 1f)
            {
                t += Time.deltaTime / crushSpeed;
                selfObj.transform.position = Vector3.Lerp(startPos, targetCrushPos, t);
                CameraEffects();
                yield return null;
            }

            if (crab != null)
            {
                crab.TakeDamage(1);
                if (crabRb != null)
                {
                    crabRb.linearVelocity = new Vector2(crabRb.linearVelocity.x, crabBounce);
                }
            }

            t = 0;
            startPos = selfObj.transform.position;
            while (t < 1f)
            {
                t += Time.deltaTime / crushSpeed;
                selfObj.transform.position = Vector3.Lerp(startPos, bouncePos, t);
                CameraEffects();
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
        }

        if (mainCam != null)
        {
            //mainCam.orthographicSize = originalCamSize;
            mainCam.transform.position = originalCamPos;
        }

        if (crabCol != null && pressColliders != null)
        {
            foreach (Collider2D col in pressColliders)
            {
                if (col != null && !col.isTrigger)
                {
                    Physics2D.IgnoreCollision(crabCol, col, false);
                }
            }
        }

        isCrushing = false; 
    }
    #endregion


    #region Other Methods
    public void StartCrush(CrabHealth crab)
    {
        if (crab != null && !isCrushing)
        {
            isCrushing = true;
            Collider2D crabCol = crab.GetComponent<Collider2D>();

            Collider2D[] pressColliders = selfObj.GetComponentsInChildren<Collider2D>();

            if (crabCol != null)
            {
                foreach (Collider2D col in pressColliders)
                {
                    if (!col.isTrigger)
                    {
                        Physics2D.IgnoreCollision(crabCol, col, true);
                    }
                }
            }

            if (crushRoutine != null) StopCoroutine(crushRoutine);
            StartCoroutine(CrushAndShakeRoutine(crab, crabCol, pressColliders));
        }
    }
    private void CameraEffects()
    {
        if (mainCam != null)
        {
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, zoomSize, Time.deltaTime * 5f);
            Vector3 shake = Random.insideUnitSphere * shakeIntensity;
            mainCam.transform.position = new Vector3(originalCamPos.x + shake.x, originalCamPos.y + shake.y, originalCamPos.z);
        }
    }

    public override void ActivateObstacle()
    {
        throw new System.NotImplementedException();
    }

    #endregion


}
