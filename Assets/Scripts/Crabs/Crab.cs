using UnityEngine;
using System.Collections;

public class Crab : MonoBehaviour
{
    [Header("Crab Settings")]
    //public float speed = 5f;
    //public float beltSpeed = 0f;
    private Rigidbody2D rb;

    public Vector3 startPosition;
    public Vector3 currentCheckPoint;

    private SoulCrab soulCrabComponent;
    private bool holdSpace = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (GameManager.Instance != null && GameManager.Instance.ghost_crab != null)
        {
            soulCrabComponent = GameManager.Instance.ghost_crab.GetComponent<SoulCrab>();
        }

        if (GameManager.hasCheckpoint)
        {
            transform.position = GameManager.lastCheckpointPos;
        }

        StartCoroutine(InitSpawnRoutine());
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.PlayerDied();
        }

        //if (Input.GetKey(KeyCode.Space))
        //{
        //    if (!holdSpace)
        //    {
        //        holdSpace = true;
        //        SnapSoulToMouse();
        //        GameManager.Instance.CallGhostMode();
        //        //print("on Ghost mode");
        //    }
        //}
        //else 
        //{
        //    if (holdSpace)
        //    {
        //        holdSpace = false;
        //        GameManager.Instance.CallGhostMode();
        //        CameraPan.instance.ResetCameraCenter();
        //        //print("off Ghost mode");
        //    }
        //}

    }

    #region Soul Position Sync

    public void SyncSoulPosition(bool pullMouse)
    {
        if (soulCrabComponent == null && GameManager.Instance != null && GameManager.Instance.ghost_crab != null)
        {
            soulCrabComponent = GameManager.Instance.ghost_crab.GetComponent<SoulCrab>();
        }

        if (soulCrabComponent != null)
        {
            soulCrabComponent.ResetToCrab(transform, pullMouse);
        }
    }

    private IEnumerator InitSpawnRoutine()
    {
        yield return new WaitForEndOfFrame();

        if (CameraPan.instance != null)
        {
            CameraPan.instance.ResetCameraCenter();
        }
        SyncSoulPosition(true);
    }

    public void SnapSoulToMouse()
    {
        if (soulCrabComponent != null)
        {
            soulCrabComponent.SnapToMouse();
        }
    }

    #endregion

    #region Death

    public void TriggerDeath(int foodIndex = 0) 
    {
        GameManager.Instance.PlayerDied(foodIndex);
    }


    #endregion


}
