using UnityEngine;

public class SteamZone : MonoBehaviour
{
    [Header("Cooking Settings")]
    public float timeToCook = 10f; 
    public float coolDownRate = 2f;
    public Gradient cookColorGradient;

    [Header("Audio Settings")]
    public AudioSource steamAudioSource;
    public AudioClip steamClip;
    [Range(0f, 1f)] public float soundVolume = 1f;
    public float soundInterval = 2f;
    private float soundTimer = 0f;

    private float currentCookTimer = 0f;
    private bool isCrabInside = false;
    private bool isCookedDead = false;

    private Crab targetCrab;
    private SpriteRenderer[] crabSprites;

    private void Start()
    {
        if (steamAudioSource != null && steamClip != null)
        {
            steamAudioSource.clip = steamClip;
            steamAudioSource.volume = soundVolume;
        }
    }

    private void Reset()
    {
        cookColorGradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[3];
        colorKeys[0] = new GradientColorKey(Color.white, 0.0f);
        colorKeys[1] = new GradientColorKey(new Color(1f, 0.55f, 0.1f), 0.5f);
        colorKeys[2] = new GradientColorKey(new Color(1f, 0.15f, 0.15f), 1.0f);

        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(1.0f, 0.0f);
        alphaKeys[1] = new GradientAlphaKey(1.0f, 1.0f);

        cookColorGradient.SetKeys(colorKeys, alphaKeys);
    }

    private void Update()
    {
        if (targetCrab == null || isCookedDead) return;

        if (isCrabInside)
        {
            soundTimer -= Time.deltaTime;
            if (soundTimer <= 0f)
            {
                if (steamAudioSource != null) steamAudioSource.Play();
                soundTimer = soundInterval;
            }

            currentCookTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(currentCookTimer / timeToCook);
            UpdateCrabColor(progress);

            if (currentCookTimer >= timeToCook)
            {
                isCookedDead = true;
                targetCrab.TriggerDeath();
            }
        }
        else if (currentCookTimer > 0f)
        {
            currentCookTimer -= Time.deltaTime * coolDownRate;
            currentCookTimer = Mathf.Max(0f, currentCookTimer);
            float progress = Mathf.Clamp01(currentCookTimer / timeToCook);
            UpdateCrabColor(progress);
        }
    }

    private void UpdateCrabColor(float progress)
    {
        if (crabSprites == null) return;

        //print("Current Cook Timer: " + currentCookTimer + ", Progress: " + progress);

        Color currentColor = cookColorGradient.Evaluate(progress);

        foreach (SpriteRenderer sr in crabSprites)
        {
            if (sr != null)
            {
                sr.color = currentColor;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Crab crab = collision.GetComponent<Crab>();
        if (crab != null)
        {
            if (steamAudioSource != null) steamAudioSource.Play();
            targetCrab = crab;
            crabSprites = crab.GetComponentsInChildren<SpriteRenderer>(true);
            isCrabInside = true;
            soundTimer = 0f;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Crab crab = collision.GetComponent<Crab>();
        if (crab != null && crab == targetCrab) isCrabInside = false;
    }
}