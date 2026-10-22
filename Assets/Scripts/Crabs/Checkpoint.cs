using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("Checkpoint reached by: " + collision.gameObject.name);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(AudioManager.Instance.checkpointSFX);
        Crab crab = collision.gameObject.GetComponent<Crab>();

        if (crab != null)
        {
            GameManager.Instance.SetCheckpoint(transform.position);
        }
    }
}