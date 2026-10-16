using UnityEngine;

public class TriggerDeath : MonoBehaviour
{
    //[Header("Sound")]



    //[Header("Text")]

    [Header("Damage Settings")]
    public bool instanstKill = true;
    public int damageAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CrabHealth crabHealth = collision.gameObject.GetComponent<CrabHealth>();

        if (crabHealth != null)
        {
            if (instanstKill)
            {
                crabHealth.TakeDamage(crabHealth.maxHealth);
            }
            else
            {
                crabHealth.TakeDamage(damageAmount);
            }
        }
       
    }
}
