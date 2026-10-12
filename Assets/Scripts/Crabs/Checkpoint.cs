using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("Checkpoint reached by: " + collision.gameObject.name);
        Crab crab = collision.gameObject.GetComponent<Crab>();

        if (crab != null)
        {
            GameManager.Instance.SetCheckpoint(transform.position);
        }
    }
}