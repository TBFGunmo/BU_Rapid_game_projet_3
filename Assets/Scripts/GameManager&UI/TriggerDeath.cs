using UnityEngine;

public class TriggerDeath : MonoBehaviour
{
    //[Header("Sound")]

    

    //[Header("Text")]

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Crab>())
        {
            Crab player = collision.gameObject.GetComponent<Crab>();
            player.TriggerDeath();
        }
    }
}
