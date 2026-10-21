using UnityEngine;

public class CameraPan : MonoBehaviour
{
    public static CameraPan instance;

    [Header("Targeting")]
    public Transform crabTarget;
    public Vector3 offset = new Vector3(0, 0, -10f);

    [Header("Pan Settings")]
    public float maxPanDistance = 3f;
    [Range(0f, 1f)]
    public float panThreshold = 0.7f; 
    public float smoothSpeed = 5f;
    public bool isCameraLocked = false;

    [Header("Death Zoom Settings")]
    public bool enableDeathZoom = true;
    public float deathZoomSize = 3f;
    public float zoomSpeed = 2f;

    [Header("Screen Shake Settings")]
    public float shakeTime = 0f;
    public float shakeIntensity = 0f;

    private float defaultCameraSize;
    private Camera cam;
    private bool isDeadZooming = false; 

    private Vector2 currentPanOffset;
    private Vector2 targetPanOffset;

    private bool wasGhostMode = false;
    private Vector2 initialMousePos;
    private bool canPan = false;


    private void Awake()
    {
        instance = this;
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            defaultCameraSize = cam.orthographicSize;
        }
    }

    void LateUpdate()
    {
        if (crabTarget == null) return;

        if (isCameraLocked) return;

        if (isDeadZooming)
        {
            targetPanOffset = Vector2.zero;
            currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, Time.unscaledDeltaTime * smoothSpeed);

            if (cam != null)
            {
                cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, deathZoomSize, Time.unscaledDeltaTime * zoomSpeed);
            }
        }

        else
        {
            bool isGhostMode = GameManager.Instance.isGhostMode;

            if (isGhostMode && !wasGhostMode)
            {
                initialMousePos = Input.mousePosition;
                canPan = false;
            }

            wasGhostMode = isGhostMode;

            if (isGhostMode)
            {
                if (!canPan && Vector2.Distance(Input.mousePosition, initialMousePos) > 10f)
                {
                    canPan = true;
                }

                if (canPan && !isCameraLocked)
                {
                    CalculatePanOffset();
                }
                else
                {
                    targetPanOffset = Vector2.zero;
                }
            }
            else
            {
                targetPanOffset = Vector2.zero;
            }

            if (!isCameraLocked)
            {
                currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, Time.deltaTime * smoothSpeed);
            }
        }
 
        Vector3 desiredPosition = crabTarget.position + (Vector3)currentPanOffset + offset;

        if (shakeTime > 0)
        {
            desiredPosition += (Vector3)Random.insideUnitCircle * shakeIntensity;
            shakeTime -= Time.unscaledDeltaTime; 
        }

        transform.position = desiredPosition;
    }

    #region Pan Calculation
    private void CalculatePanOffset()
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);

        Vector2 normalizedMousePos = new Vector2(
            (mousePos.x - screenSize.x / 2f) / (screenSize.x / 2f),
            (mousePos.y - screenSize.y / 2f) / (screenSize.y / 2f)
        );

        targetPanOffset = Vector2.zero;

        if (Mathf.Abs(normalizedMousePos.x) > panThreshold)
        {
            float panAmountX = (Mathf.Abs(normalizedMousePos.x) - panThreshold) / (1f - panThreshold);
            targetPanOffset.x = Mathf.Sign(normalizedMousePos.x) * panAmountX;
        }

        if (Mathf.Abs(normalizedMousePos.y) > panThreshold)
        {
            float panAmountY = (Mathf.Abs(normalizedMousePos.y) - panThreshold) / (1f - panThreshold);
            targetPanOffset.y = Mathf.Sign(normalizedMousePos.y) * panAmountY;
        }


        targetPanOffset = Vector2.ClampMagnitude(targetPanOffset, 1f) * maxPanDistance;
    }

    public void ResetCameraCenter(bool instant = false)
    {
        targetPanOffset = Vector2.zero;

        if (instant)
        {
            currentPanOffset = Vector2.zero;
            if (crabTarget != null)
            {
                transform.position = crabTarget.position + offset;
            }
        }
    }

    public void ZoomOnDeath()
    {
        if (enableDeathZoom)
        {
            isDeadZooming = true;
        }
    }
    #endregion


    #region Screen Shake

    public void TriggerShake(float duration = 0.2f, float intensity = 0.3f)
    {
        shakeTime = duration;
        shakeIntensity = intensity;
    }

    public void TriggerShakeAtPosition(Vector3 sourcePosition, float maxDistance = 15f, float duration = 0.2f, float maxIntensity = 0.5f)
    {
        float distance = Vector2.Distance(sourcePosition, transform.position);

        if (distance < maxDistance)
        {
            float distanceFactor = 1f - (distance / maxDistance);

            float finalIntensity = maxIntensity * distanceFactor;

            if (finalIntensity > shakeIntensity || shakeTime <= 0)
            {
                shakeTime = duration;
                shakeIntensity = finalIntensity;
            }
        }
    }

    #endregion





}
