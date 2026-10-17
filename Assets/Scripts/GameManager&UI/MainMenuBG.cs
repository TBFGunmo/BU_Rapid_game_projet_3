using Unity.VisualScripting;
using UnityEngine;

public class MainMenuBG : MonoBehaviour
{
    public GameObject positionWarp;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BGThing")) 
        {
            collision.gameObject.transform.position = positionWarp.transform.position;
        }
    }
}
