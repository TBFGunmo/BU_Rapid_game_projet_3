using UnityEngine;

public class FallImmuneZone : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FallDamage playerFall = collision.GetComponent<FallDamage>();

            if (playerFall != null)
            {
                playerFall.isImmuneZone = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            FallDamage playerFall = collision.GetComponent<FallDamage>();

            if (playerFall != null)
            {
                playerFall.isImmuneZone = false;
            }
        }
    }
}
