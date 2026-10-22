using UnityEngine;

public class ClawHeal : MonoBehaviour
{
    [Header("Claw Heal Settings")]
    public int healAmount = 1;
    public bool destroyOnUse = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CrabHealth crabHealth = collision.GetComponentInChildren<CrabHealth>();
            if (crabHealth != null)
            {
                crabHealth.Heal(healAmount);

                if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.crabHealSFX);

                if (destroyOnUse)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
