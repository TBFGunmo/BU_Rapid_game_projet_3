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

    private Vector2 currentPanOffset;
    private Vector2 targetPanOffset;

    private bool wasGhostMode = false;
    private Vector2 initialMousePos;
    private bool canPan = false;

    private void Awake()
    {
        instance = this;
    }

    void LateUpdate()
    {
        if (crabTarget == null) return;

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

            if (canPan)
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

        // 3. เลื่อนกล้องอย่างนุ่มนวล
        currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, Time.deltaTime * smoothSpeed);
        Vector3 desiredPosition = crabTarget.position + (Vector3)currentPanOffset + offset;
        transform.position = desiredPosition;
    }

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

}
