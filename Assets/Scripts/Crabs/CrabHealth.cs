using UnityEngine;

public class CrabHealth : MonoBehaviour
{
    [Header("Crab Health Settings")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Crab Parts")]
    public GameObject bodyPart;
    public GameObject leftClaw;
    public GameObject rightClaw;
    public GameObject brokenBodyI;
    public GameObject brokenBodyII;
    public GameObject brokenBodyIII;

    [Header("Words")]
    public GameObject crackWordPrefab;

    [Header("Damage Effects")]
    public ParticleSystem damageParticlePrefab;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    private void UpdateBody()
    {
        #region Active Parts

        if (brokenBodyI != null) brokenBodyI.SetActive(false);
        if (brokenBodyII != null) brokenBodyII.SetActive(false);
        if (brokenBodyIII != null) brokenBodyIII.SetActive(false);
        if (bodyPart != null) bodyPart.SetActive(true);

        if (currentHealth >= 3)
        {
            if (bodyPart != null) bodyPart.SetActive(true);
            if (rightClaw != null) rightClaw.SetActive(true);
            if (leftClaw != null) leftClaw.SetActive(true);
        }
        else if (currentHealth == 2)
        {
            if (bodyPart != null) bodyPart.SetActive(false);
            if (brokenBodyI != null) brokenBodyI.SetActive(true);

            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(true);
        }
        else if (currentHealth == 1)
        {
            if (bodyPart != null) bodyPart.SetActive(false);
            if (brokenBodyII != null) brokenBodyII.SetActive(true);

            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(false);
        }
        else if (currentHealth <= 0)
        {
            if (bodyPart != null) bodyPart.SetActive(false);
            if (brokenBodyIII != null) brokenBodyIII.SetActive(true);

            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(false);
        }
        #endregion
    }

    #region Health Management
    public void TakeDamage(int damage, int foodIndex = 0)
    {
        currentHealth -= damage;

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.crabDamageSFX);

        if (CameraPan.instance != null)
        {
            CameraPan.instance.TriggerHitStopZoom();
        }

        if (damageParticlePrefab != null)
        {
            Instantiate(damageParticlePrefab, transform.position, Quaternion.identity);
        }

        UpdateBody();

        if (crackWordPrefab != null)
        {
            Instantiate(crackWordPrefab, transform.position + new Vector3(0, 1f, 0), Quaternion.identity);
        }

        if (CameraPan.instance != null)
        {
            CameraPan.instance.TriggerShake(0.2f, 0.3f);
        }

        if (currentHealth <= 0)
        {
            Die(foodIndex);
        }
    }

    public void Heal(int healAmount)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healAmount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
            UpdateBody();
        }
    }

    private void Die(int foodIndex)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.crabDeathSFX);

        Crab crabScript = GetComponent<Crab>();

        if (crabScript != null)
        {
            crabScript.TriggerDeath(foodIndex);
        }
    }
    #endregion

}
