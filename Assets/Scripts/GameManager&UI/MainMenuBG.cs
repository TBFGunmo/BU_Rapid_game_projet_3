using Unity.VisualScripting;
using UnityEngine;

public class MainMenuBG : MonoBehaviour
{
    public GameObject positionWarp;
    public bool isHaveRandomSpawn = false;
    public GameObject[] allPositionWarp;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BGThing")) 
        {
            if (!isHaveRandomSpawn)
            {
                collision.gameObject.transform.position = positionWarp.transform.position;
            }
            else 
            {
                int position = Random.Range(0, allPositionWarp.Length);
                collision.gameObject.transform.position = allPositionWarp[position].transform.position;
                print("ss");
            }
        }
    }
}
