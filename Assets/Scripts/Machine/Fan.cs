using UnityEngine;

public class Fan : ObstacleBase
{
    [Header("Setting")]
    public bool isPull = false;
    public float currentMagnitude;

    [Header("Active Mode | default close/open")]
    public bool switchForce = false;

    [Header("Audio")]
    public AudioSource machineAudio;
    public AudioClip machineClip;
    [Range(0f, 1f)] public float soundVolume = 1f;

    [Header("Words")]
    public GameObject fewwWordPrefab;
    public float wordSpawnRate = 1.5f;
    private float wordTimer = 0f;

    private bool isOpen = true;

    [Header("Other Object")]
    public GameObject[] arrow;
    public Color arrowColor;
    public AreaEffector2D effector;

    private bool isGhostMode = false;
    

    private void Start()
    {
        foreach(GameObject go in arrow) 
        {
            go.SetActive(false);
        }

        if (isPull) 
        {
            effector.forceMagnitude = -effector.forceMagnitude;
        }

        if (machineAudio != null && machineClip != null)
        {
            machineAudio.clip = machineClip;
            machineAudio.volume = soundVolume;

            if (isOpen)
            {
                machineAudio.Play();
            }
        }

        //currentMagnitude = effector.forceMagnitude;

    }

    private void Update()
    {
        if (GameManager.Instance.isGhostMode && !isGhostMode) 
        {
            isGhostMode = true;

            foreach (GameObject go in arrow)
            {
                go.SetActive(false);
            }
        }

        else if (!GameManager.Instance.isGhostMode && isGhostMode)
        {
            isGhostMode = false;
        }

        if (effector.forceMagnitude != 0 && fewwWordPrefab != null)
        {
            wordTimer += Time.deltaTime;
            if (wordTimer >= wordSpawnRate)
            {
                wordTimer = 0f;

                Collider2D windCol = effector.GetComponent<Collider2D>();

                if (windCol != null)
                {
                    Bounds bounds = windCol.bounds;

                    float randomX = Random.Range(bounds.min.x, bounds.max.x);
                    float randomY = Random.Range(bounds.min.y, bounds.max.y);

                    Vector3 spawnPosition = new Vector3(randomX, randomY, transform.position.z);

                    Instantiate(fewwWordPrefab, spawnPosition, Quaternion.identity);
                }
            }
        }
    }

    private void OnValidate()
    {

        foreach (GameObject go in arrow)
        {
            SpriteRenderer spriteRenderer = go.GetComponent<SpriteRenderer>();
            spriteRenderer.flipX = isPull;
            spriteRenderer.color = arrowColor;
        }

        effector.forceMagnitude = currentMagnitude;

    }

    public override void ActivateObstacle()
    {
        if (switchForce) 
        {
            effector.forceMagnitude = -effector.forceMagnitude;
        }
        else //default 
        {
            if (isOpen) 
            {
                isOpen = false;
                effector.forceMagnitude = 0;
            }
            else 
            {
                isOpen = true;
                effector.forceMagnitude = currentMagnitude;
            }
        }

        if (machineAudio != null)
        {
            if (isOpen && !machineAudio.isPlaying) machineAudio.Play();
            else if (!isOpen) machineAudio.Stop();
        }
    }

    public override void EventObstacleCall()
    {
        throw new System.NotImplementedException();
    }
}
