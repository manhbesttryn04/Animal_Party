
using UnityEngine;

public class BoatFloating : MonoBehaviour
{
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
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    private void Update()
    {
        Floating();
        Rocking();
    }

    private void Floating()
    {
        float yOffset = Mathf.Sin(Time.time * verticalSpeed)
                        * verticalAmount;

        transform.localPosition = startPosition
                                + Vector3.up * yOffset;
    }

    private void Rocking()
    {
        float roll = Mathf.Sin(Time.time * rollSpeed)
                     * rollAmount;

        float pitch = Mathf.Sin(Time.time * pitchSpeed)
                      * pitchAmount;

        transform.localRotation = startRotation
            * Quaternion.Euler(pitch, 0f, roll);
    }
}
