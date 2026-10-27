using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class GearSetting : MonoBehaviour, IPointerEnterHandler
{
    [Header("Rotation Settings")]
    public float rotateAngle = 90f;
    public float duration = 0.5f; 
    public AnimationCurve rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private bool isRotating = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isRotating)
        {
            StartCoroutine(RotateRoutine());
        }
    }

    private IEnumerator RotateRoutine()
    {
        isRotating = true;
        float elapsedTime = 0f;

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = startRot * Quaternion.Euler(0f, 0f, -rotateAngle);

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            float curveValue = rotationCurve.Evaluate(t);

            transform.rotation = Quaternion.LerpUnclamped(startRot, targetRot, curveValue);

            yield return null;
        }

        transform.rotation = targetRot;
        isRotating = false;
    }
}