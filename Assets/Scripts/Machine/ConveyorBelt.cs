using UnityEngine;

public class ConveyorBelt : ObstacleBase
{
    private SurfaceEffector2D effector;

    [Header("Setting")]
    public bool leftWay = false;
    public bool haveMiddle = false;
    public GameObject[] middle;
    public Collider2D middleCollider;

    [Header("Audio")]
    public AudioSource machineAudio;
    public AudioClip machineClip;
    [Range(0f, 1f)] public float soundVolume = 1f;

    void Start()
    {
        effector = GetComponent<SurfaceEffector2D>();

        if (leftWay) 
        {
            effector.speed = -effector.speed;
        }

        if (machineAudio != null && machineClip != null)
        {
            machineAudio.clip = machineClip;
            machineAudio.volume = soundVolume;
        }

        UpdateAudioState();

    }

    private void OnValidate()
    {
        foreach (GameObject go in middle)
        {
            if (go == null) { continue; }
            go.SetActive(haveMiddle);
            //print("check");
        }

        if (middleCollider)
        {
            middleCollider.enabled = haveMiddle;
        }
    }




    public override void ActivateObstacle()
    {
        ReverseDirection();

    }

    public void ReverseDirection()
    {
        effector.speed = -effector.speed;
    }

    public void SetSpeed(float newSpeed)
    {
        effector.speed = newSpeed;  
    }

    public override void EventObstacleCall()
    {
        throw new System.NotImplementedException();
    }

    #region Sound

    private void UpdateAudioState()
    {
        if (machineAudio != null)
        {
            if (Mathf.Abs(effector.speed) > 0.1f)
            {
                if (!machineAudio.isPlaying) machineAudio.Play();
            }
            else machineAudio.Stop();
        }
    }

    #endregion
}
