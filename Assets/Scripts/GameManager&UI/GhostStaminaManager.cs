using UnityEngine;
using UnityEngine.UI;

public class GhostStaminaManager : MonoBehaviour
{
    [Header("UI")]
    public Slider staminaSlider;

    [Header("Stamina Settings")]
    public float maxStamina = 5f;
    public float currentStamina;
    public float decreaseRatePerSec = 1f; 
    public float regenRate = 0.5f;

    public float minStaminaToEnter = 0.5f;

    private bool holdSpace = false;

    private void Start()
    {
        currentStamina = maxStamina;

        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
        }
    }

    private void Update()
    {
        HandleGhostModeInput();
        UpdateUI();
    }


    private void HandleGhostModeInput()
    {

        if (Input.GetKeyDown(KeyCode.Space) && currentStamina >= minStaminaToEnter)
        {
            holdSpace = true;
            if (GameManager.Instance != null && GameManager.Instance.ghost_crab != null)
            {
                GameManager.Instance.ghost_crab.GetComponent<SoulCrab>().SnapToMouse();
            }

            GameManager.Instance.CallGhostMode(true);
        }

        if (Input.GetKey(KeyCode.Space) && holdSpace)
        {
            currentStamina -= decreaseRatePerSec * Time.deltaTime;

            if (currentStamina <= 0)
            {
                currentStamina = 0;
                holdSpace = false; 
                GameManager.Instance.CallGhostMode(false);
                if (CameraPan.instance != null) CameraPan.instance.ResetCameraCenter();
            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            if (holdSpace)
            {
                holdSpace = false;
                GameManager.Instance.CallGhostMode(false);
                if (CameraPan.instance != null) CameraPan.instance.ResetCameraCenter();
            }
        }

        if (!holdSpace)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina += regenRate * Time.deltaTime;
                if (currentStamina > maxStamina)
                {
                    currentStamina = maxStamina;
                }
            }
        }
    }
    private void UpdateUI()
    {
        if (staminaSlider != null)
        {
            staminaSlider.value = currentStamina;
        }
    }
}