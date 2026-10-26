using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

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


    [Header("Death UI Settings")]
    public GameObject deathUIPanel;
    public List<GameObject> deathFoodMenus;
    public float delayBeforeDeathUI = 2f;
    private bool isDead = false;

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

        HideAllFoodMenus();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.gameBGM);
        }

    }
    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                if (settingsPanel != null && settingsPanel.activeSelf)
                {
                    CloseSettings();
                }
                else
                {
                    ResumeGame(); 
                }
            }
            else
            {
                PauseGame(); 
            }
        }
    }

    #region Pause System Methods

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; 

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        ResetGameData();
        SceneManager.LoadScene("MainMenu");
    }

    public void ReturnToLastCheckpoint()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    #endregion


    #region About Death & Checkpoint
    public void SetCheckpoint(Vector3 pos)
    {
        lastCheckpointPos = pos;
        hasCheckpoint = true;
    }

    public void PlayerDied(int foodIndex = 0)
    {
        if (isDead) return;
        isDead = true;

        if (CameraPan.instance != null)
        {
            CameraPan.instance.ZoomOnDeath();
        }

        StartCoroutine(ShowDeathUIRoutine(foodIndex));
    }

    private IEnumerator ShowDeathUIRoutine(int specificFoodIndex)
    {
        yield return new WaitForSecondsRealtime(delayBeforeDeathUI);

        Time.timeScale = 0f;

        HideAllFoodMenus();

        if (deathFoodMenus.Count > 0)
        {
            int indexToShow = Mathf.Clamp(specificFoodIndex, 0, deathFoodMenus.Count - 1);
            if (deathFoodMenus[indexToShow] != null)
            {
                deathFoodMenus[indexToShow].SetActive(true);
            }
        }

        if (deathUIPanel != null) deathUIPanel.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void HideAllFoodMenus()
    {
        foreach (var food in deathFoodMenus)
        {
            if (food != null) food.SetActive(false);
        }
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

    public void CallGhostMode(bool modeState) 
    {
        isGhostMode = modeState;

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