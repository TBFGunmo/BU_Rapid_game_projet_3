using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Checkpoint System")]
    public static Vector3 lastCheckpointPos;
    public static bool hasCheckpoint = false;

    [Header("Pause Menu Settings")]
    public GameObject pauseMenuPanel; 
    public GameObject settingsPanel; 
    private bool isPaused = false;

    [Header("UI Settings")]
    public GameObject deathUIPanel;


    [Header("Player Mode")]
    public bool isGhostMode = false;

    [Header("OBJ")]
    public GameObject ghost_crab;

    public GameObject normal_crab;
    public Camera normal_camera;

    public Color ghostAlpha;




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
        #region SetUp Ghost


        SpriteRenderer ghostSprite = ghost_crab.GetComponent<SpriteRenderer>();
        Color ghostColor = ghostSprite.color;
        ghostColor.a = ghostAlpha.a;
        ghostSprite.color = ghostColor;

        #endregion

        if (deathUIPanel != null) deathUIPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }


    #region About Death & Checkpoint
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
    #endregion

    #region ResetGame
    //When the player dies and go to new game/mainmenu, reset the checkpoint data
    public void ResetGameData()
    {
        hasCheckpoint = false;
    }
    #endregion

    #region ResetCheckPoint
    //For reset checkpoint in dev mode in Unity
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static public void ResetCheckpoint()
    {
        hasCheckpoint = false;
    }
    #endregion

    #region GhostMode

    public void CallGhostMode() 
    {
        isGhostMode = !isGhostMode;

        if (isGhostMode)
        {
            #region SetUp Ghost

            SpriteRenderer ghostSprite = ghost_crab.GetComponent<SpriteRenderer>();
            Color ghostColor = ghostSprite.color;
            ghostColor.a = 1;
            ghostSprite.color = ghostColor;

            ghost_crab.layer = 6;

            #endregion



        }
        else 
        {
            #region SetUp Ghost

            SpriteRenderer ghostSprite = ghost_crab.GetComponent<SpriteRenderer>();
            Color ghostColor = ghostSprite.color;
            ghostColor.a = ghostAlpha.a;
            ghostSprite.color = ghostColor;

            ghost_crab.layer = 11;

            #endregion

        }
    }

    #endregion


}