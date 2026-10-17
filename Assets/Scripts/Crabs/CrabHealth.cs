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
    public GameObject brokenBody;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    private void UpdateBody()
    {
        #region Active Parts

        if (brokenBody != null) brokenBody.SetActive(false);
        if (bodyPart != null) bodyPart.SetActive(true);

        if (currentHealth == 2)
        {
            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(true);
        }
        else if (currentHealth == 1)
        {
            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(false);
        }
        else if (currentHealth <= 0)
        {
            if (rightClaw != null) rightClaw.SetActive(false);
            if (leftClaw != null) leftClaw.SetActive(false);

            if (brokenBody != null)
            {
                brokenBody.SetActive(true);
                if (bodyPart != null) bodyPart.SetActive(false);
            }
        }
        #endregion
    }

    #region Health Management
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateBody();

        if (currentHealth <= 0)
        {
            Die();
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

    private void Die()
    {
        Crab crabScript = GetComponent<Crab>();

        if (crabScript != null)
        {
            crabScript.TriggerDeath();
        }
    }
    #endregion
}
