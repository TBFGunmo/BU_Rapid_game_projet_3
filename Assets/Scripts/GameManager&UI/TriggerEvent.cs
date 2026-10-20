using System.Collections.Generic;
using UnityEngine;

public class TriggerEvent : MonoBehaviour
{
    [Header("Machine List")]
    public List<ObstacleBase> machinesList = new List<ObstacleBase>();

    private bool isTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (!isTrigger)
            {
                isTrigger = true;
                foreach (ObstacleBase ob in machinesList)
                {
                    if (ob == null) { return; }
                    ob.EventObstacleCall();
                }
            }
        }
    }
}
