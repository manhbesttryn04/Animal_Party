using UnityEngine;

public class ShipFloating : MonoBehaviour
{
    [Header("Target Object")]
    [SerializeField] private Transform targetObject;

    [Header("Boat Floating Settings")]
    [SerializeField] private float verticalSpeed = 1f;
    [SerializeField] private float verticalAmount = 0.2f;

    [Header("Boat Rotation Settings")]
    [SerializeField] private float rollSpeed = 1f;
    [SerializeField] private float rollAmount = 5f;

    [SerializeField] private float pitchSpeed = 0.8f;
    [SerializeField] private float pitchAmount = 2f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Start()
    {
        if (targetObject == null)
        {
            enabled = false;
            return;
        }

        startPosition = targetObject.localPosition;
        startRotation = targetObject.localRotation;
    }

    private void Update()
    {
        if (targetObject == null) return;

        Floating();
        Rocking();
    }

    private void Floating()
    {
        float yOffset = Mathf.Sin(Time.time * verticalSpeed) * verticalAmount;
        targetObject.localPosition = startPosition + Vector3.up * yOffset;
    }

    private void Rocking()
    {
        float roll = Mathf.Sin(Time.time * rollSpeed) * rollAmount;
        float pitch = Mathf.Sin(Time.time * pitchSpeed) * pitchAmount;

        targetObject.localRotation = startRotation * Quaternion.Euler(pitch, 0f, roll);
    }
}