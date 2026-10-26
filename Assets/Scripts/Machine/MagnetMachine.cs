using System.Collections;
using UnityEngine;

public class MagnetMachine : ObstacleBase
{
    [Header("Phamor Setting")]
    public GameObject dropPhaMorPos;
    public GameObject phamorObj;
    public float dropTimer = 0.3f;
    public float pullUpTimer = 2f;
    public float closePotTimer = 2f;

    private Vector3 topPosition;
    private Vector3 bottomPosition;
    private bool isMagnetOn = true;

    public bool sentRight = true;
    public SurfaceEffector2D effector;

    [Header("Audio Settings")]
    public AudioSource lidAudioSource;
    public AudioClip lidClip;
    [Range(0f, 1f)] public float soundVolume = 1f;

    void Start()
    {


        if (phamorObj != null)
        {
            topPosition = phamorObj.transform.position;
        }

        if (dropPhaMorPos != null)
        {
            bottomPosition = dropPhaMorPos.transform.position;
            dropPhaMorPos.SetActive(false);
        }

        if (!sentRight) 
        {
            effector.speed = -effector.speed;
        }

        if (lidAudioSource != null && lidClip != null)
        {
            lidAudioSource.clip = lidClip;
            lidAudioSource.volume = soundVolume;
        }


    }

    public override void ActivateObstacle()
    {
        if (isMagnetOn && phamorObj != null) 
        {
            StartCoroutine(MagnetRoutine());
        }
    }

    #region Active Megnet

    IEnumerator MagnetRoutine()
    {
        isMagnetOn = false;

        float pastTime = 0f;
        Vector3 startPos = phamorObj.transform.position;

        while (pastTime < dropTimer)
        {
            float t = Mathf.InverseLerp(0f, dropTimer, pastTime);
            t = Mathf.Clamp01(t);

            phamorObj.transform.position = Vector3.Lerp(startPos, bottomPosition, t);
            pastTime += Time.deltaTime;
            yield return null;
        }

        phamorObj.transform.position = bottomPosition;

        if (lidAudioSource != null) lidAudioSource.Play();

        yield return new WaitForSeconds(closePotTimer);

        pastTime = 0f;
        startPos = phamorObj.transform.position;

        while (pastTime < pullUpTimer)
        {
            float t = Mathf.InverseLerp(0f, pullUpTimer, pastTime);
            t = Mathf.Clamp01(t);

            phamorObj.transform.position = Vector3.Lerp(startPos, topPosition, t);
            pastTime += Time.deltaTime;

            yield return null;
        }

        phamorObj.transform.position = topPosition;

        isMagnetOn = true;

    }

    public override void EventObstacleCall()
    {
        throw new System.NotImplementedException();
    }

    #endregion
}