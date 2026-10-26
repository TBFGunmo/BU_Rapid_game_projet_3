using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HydraulicMachine : ObstacleBase
{
    [Header("Pattern List")]
    public List<bool> patternMachine = new List<bool>();
    private List<bool> patternMachineCopy = new List<bool>();
    private bool isTriggerActive = true;

    [Header("Setting System")]
    public float delayTime = 0.5f;
    public float timer = 2f;
    public float returnSpeedMultiplier = 1.5f;

    public bool isEvent = false;

    public GameObject activePos;
    public GameObject selfObj;

    private Vector3 topPosition;
    public Vector3 bottomPosition;

    [Header("Crush Setting")]
    public float crushBounceDistance = 1f;
    public float strugglePushDistance = 0.25f;
    public float struggleDuration = 0.25f;
    public float crushSpeed = 0.15f; 
    private bool isCrushing = false;

    private Coroutine mainRoutine;
    private Coroutine returnRoutine;
    private bool isTurnedOff = false;

    [Header("Crab Setting")]
    public float crabBounce = 0.1f;
    public float crabDrag = 20f;

    [Header("DeathCrab Camera Settings")]
    public float zoomSize = 3f;
    public float shakeIntensity = 0.2f; 
    private Camera mainCam;
    private float originalCamSize;
    private Vector3 originalCamPos;

    [Header("Impact Shake Settings")]
    public float shakeRadius = 20f;
    public float impactMaxIntensity = 0.3f;
    public float impactShakeDuration = 0.15f;
    
    [Header("Audio")]
    public AudioSource crashAudioSource;
    public AudioClip crashClip;
    [Range(0f, 1f)] public float soundVolume = 1f;


    void Start()
    {
        topPosition = selfObj.transform.position;
        bottomPosition = activePos.transform.position;
        patternMachineCopy = new List<bool>(patternMachine);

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

        if (crashAudioSource != null && crashClip != null)
        {
            crashAudioSource.clip = crashClip;
            crashAudioSource.volume = soundVolume;
        }

        if (!isEvent)
        {
            mainRoutine = StartCoroutine(HydraulicRoutine());
        }
    }

    private void OnValidate()
    {
        if (crashAudioSource != null) crashAudioSource.volume = soundVolume;
    }


    #region IEnumerator Routines

    IEnumerator HydraulicRoutine()
    {
        while (true)
        {
            foreach (bool isActive in patternMachine)
            {
                if (isCrushing || isTurnedOff) yield break;

                float pastTime = 0f;
                Vector3 startPos = selfObj.transform.position;
                Vector3 targetPos = isActive ? bottomPosition : topPosition;

                while (pastTime < timer)
                {
                    if (isCrushing || isTurnedOff) yield break;

                    float t = Mathf.InverseLerp(0f, timer, pastTime);
                    t = Mathf.Clamp01(t);

                    selfObj.transform.position = Vector3.Lerp(startPos, targetPos, t);
                    pastTime += Time.deltaTime;

                    yield return null;
                }

                if (isActive)
                {
                    if (crashAudioSource != null)
                    {
                        crashAudioSource.Play();
                    }

                    if (CameraPan.instance != null)
                    {
                        CameraPan.instance.TriggerShakeAtPosition(
                            selfObj.transform.position,
                            shakeRadius,
                            impactShakeDuration,
                            impactMaxIntensity
                        );
                    }
                }

                float currentDelay = 0f;
                while (currentDelay < delayTime)
                {
                    if (isTurnedOff) yield break;
                    currentDelay += Time.deltaTime;
                    yield return null;
                }
            }
        }
    }

    IEnumerator CrushAndShakeRoutine(CrabHealth crab, Collider2D crabCol, Collider2D[] pressColliders)
    {
  
        Vector3 contactPos = selfObj.transform.position;
        Vector3 resistPos = contactPos - new Vector3(0, strugglePushDistance, 0);
        Vector3 bouncePos = contactPos + new Vector3(0, crushBounceDistance, 0);
        Vector3 finalCrushPos = new Vector3(selfObj.transform.position.x, bottomPosition.y, selfObj.transform.position.z);

        Rigidbody2D crabRb = crab.GetComponent<Rigidbody2D>();
        Vector3 originalCrabScale = crab.transform.localScale;

        float originalDamping = 0f;
        if (crabRb != null)
        {
            originalDamping = crabRb.linearDamping;
            crabRb.linearDamping = crabDrag;
        }

        for (int i = 0; i < 3; i++)
        {
            if (i < 2)
            {
               //Prees 1 and 2
                float t = 0;
                Vector3 startPos = selfObj.transform.position;

                //press down
                while (t < 1f)
                {
                    t += Time.deltaTime / struggleDuration;
                    selfObj.transform.position = Vector3.Lerp(startPos, resistPos, t);

                    if (crab != null)
                    {
                        //Beeb
                        float scaleY = Mathf.Lerp(originalCrabScale.y, originalCrabScale.y * 0.8f, t);
                        float scaleX = Mathf.Lerp(originalCrabScale.x, originalCrabScale.x * 1.15f, t);
                        crab.transform.localScale = new Vector3(scaleX, scaleY, originalCrabScale.z);
                    }

                    CameraEffects(shakeIntensity); 
                    yield return null;
                }

                if (crab != null)
                {
                    crab.transform.localScale = originalCrabScale;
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
                    CameraEffects(shakeIntensity * 0.5f);
                    yield return null;
                }

                yield return new WaitForSeconds(0.15f); 
            }
            else
            {
                // Press 3
                float t = 0;
                Vector3 startPos = selfObj.transform.position;

                while (t < 1f)
                {
                    t += Time.deltaTime / (crushSpeed * 0.5f);
                    selfObj.transform.position = Vector3.Lerp(startPos, finalCrushPos, t);

                    if (crab != null)
                    {
                        float scaleY = Mathf.Lerp(originalCrabScale.y, originalCrabScale.y * 0.4f, t);
                        float scaleX = Mathf.Lerp(originalCrabScale.x, originalCrabScale.x * 1.3f, t);
                        crab.transform.localScale = new Vector3(scaleX, scaleY, originalCrabScale.z);

                        if (crabRb != null)
                        {
                            crabRb.linearVelocity = new Vector2(0f, crabRb.linearVelocity.y);
                        }
                    }

                    CameraEffects(shakeIntensity * 2f);
                    yield return null;
                }

                if (crab != null)
                {
                    crab.transform.localScale = originalCrabScale;
                    crab.TakeDamage(1);

                    if (crabRb != null)
                    {
                        crabRb.linearVelocity = Vector2.zero;
                    }
                }
            }
        }

        //reset damping
        if (crabRb != null)
        {
            crabRb.linearDamping = originalDamping;
        }

        if (mainCam != null)
        {
            mainCam.transform.position = originalCamPos;
        }

        isCrushing = false;
    }

    IEnumerator ReturnToTopRoutine()
    {
        Vector3 startPos = selfObj.transform.position;

        float distanceRatio = Vector3.Distance(startPos, topPosition) / Vector3.Distance(bottomPosition, topPosition);
        float timeToReturn = timer * distanceRatio / returnSpeedMultiplier;

        float pastTime = 0f;

        while (pastTime < timeToReturn)
        {
            if (!isTurnedOff) yield break;

            float t = Mathf.InverseLerp(0f, timeToReturn, pastTime);
            selfObj.transform.position = Vector3.Lerp(startPos, topPosition, t);

            pastTime += Time.deltaTime;
            yield return null;
        }

        selfObj.transform.position = topPosition;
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

            if (mainRoutine != null) StopCoroutine(mainRoutine);
            if (returnRoutine != null) StopCoroutine(returnRoutine);

            StartCoroutine(CrushAndShakeRoutine(crab, crabCol, pressColliders));
        }
    }
    private void CameraEffects(float currentShake)
    {
        if (mainCam != null)
        {
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, zoomSize, Time.deltaTime * 5f);
            Vector3 shake = Random.insideUnitSphere * currentShake;
            mainCam.transform.position = new Vector3(originalCamPos.x + shake.x, originalCamPos.y + shake.y, originalCamPos.z);
        }
    }

    public override void ActivateObstacle()
    {
        isTurnedOff = !isTurnedOff; 

        if (isTurnedOff)
        {
            if (mainRoutine != null) StopCoroutine(mainRoutine);
            returnRoutine = StartCoroutine(ReturnToTopRoutine());
        }
        else
        {
            if (returnRoutine != null) StopCoroutine(returnRoutine);
            mainRoutine = StartCoroutine(HydraulicRoutine());
        }
    }

    public override void EventObstacleCall()
    {
        mainRoutine = StartCoroutine(HydraulicRoutine()); ;
    }

    #endregion


}
