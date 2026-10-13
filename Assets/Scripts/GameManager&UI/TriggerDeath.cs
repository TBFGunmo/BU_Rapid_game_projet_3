using UnityEngine;

public class TriggerDeath : MonoBehaviour
{
    //[Header("Sound")]

    

    //[Header("Text")]

    private void OnTriggerEnter2D(Collider2D collision)
    {
        print("No");
        if (collision.gameObject.GetComponent<Crab>())
        {
            print("yes");
            Crab player = collision.gameObject.GetComponent<Crab>();
            player.TriggerDeath();
        }
    }
}
