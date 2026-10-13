using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Checkpoint System")]
    public static Vector3 lastCheckpointPos;
    public static bool hasCheckpoint = false;

    [Header("UI Settings")]
    public GameObject deathUIPanel;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (deathUIPanel != null) deathUIPanel.SetActive(false);
    }

    public void SetCheckpoint(Vector3 pos)
    {
        lastCheckpointPos = pos;
        hasCheckpoint = true;
    }

    public void PlayerDied()
    {
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        if (deathUIPanel != null) deathUIPanel.SetActive(true);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //When the player dies and go to new game/mainmenu, reset the checkpoint data
    public void ResetGameData()
    {
        hasCheckpoint = false;
    }


    //For reset checkpoint in dev mode in Unity
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static public void ResetCheckpoint()
    {
        hasCheckpoint = false;
    }
}