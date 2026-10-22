using UnityEngine;

public enum ZoneType { General, Water, HotOil }

public class TriggerDeath : MonoBehaviour
{
    public ZoneType zoneType = ZoneType.General;

    [Header("Words")]
    public GameObject splashWordPrefab;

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
            if (splashWordPrefab != null)
            {
                Instantiate(splashWordPrefab, collision.transform.position + new Vector3(0, 2f, 0), Quaternion.identity);
            }

            if (AudioManager.Instance != null)
            {
                if (zoneType == ZoneType.Water)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.waterSplashSFX);
                }
                else if (zoneType == ZoneType.HotOil)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.hotOilSFX);
                }
            }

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
