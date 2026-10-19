using UnityEngine;

public class TriggerDeath : MonoBehaviour
{
    //[Header("Sound")]



    //[Header("Text")]

    [Header("Damage Settings")]
    public bool instantKill = true;
    public int damageAmount = 1;

    [Header("Menus")]
    public int deathMenuIndex = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CrabHealth crabHealth = collision.gameObject.GetComponent<CrabHealth>();

        if (crabHealth != null)
        {
            HydraulicMachine hydraulic = GetComponentInParent<HydraulicMachine>();

            if (hydraulic != null)
            {
                hydraulic.StartCrush(crabHealth);
            }
            else
            {
                if (instantKill)
                {
                    crabHealth.TakeDamage(crabHealth.maxHealth, deathMenuIndex);
                }
                else
                {
                    crabHealth.TakeDamage(damageAmount, deathMenuIndex);
                }
            }

        }
    }
}
