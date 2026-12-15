using UnityEngine;

public class ShipWakeController : MonoBehaviour
{
    [Header("Hiệu ứng vạt nước (Particle Systems)")]
    public ParticleSystem sternParticles;
    public ParticleSystem bowParticlesLeft;
    public ParticleSystem bowParticlesRight;

    [Header("Thông số tốc độ")]
    [Tooltip("Nên đặt lớn hơn hoặc bằng moveSpeed của ShipPatrol")]
    public float maxShipSpeed = 8f;

    [Tooltip("Ngưỡng tốc độ tối thiểu để bắt đầu tạo vạt nước")]
    public float minActiveSpeed = 0.2f;

    [Header("Tùy chỉnh đuôi tàu (Stern Particles)")]
    public float maxSternEmission = 25f;
    public float minSternLifetime = 1.5f;
    public float maxSternLifetime = 5f;

    [Header("Tùy chỉnh mũi tàu (Bow Particles)")]
    public float maxBowEmission = 30f;
    public float minBowSpeed = 0.5f;
    public float maxBowSpeed = 2.5f;

    [Header("Độ mượt chuyển tiếp")]
    public float smoothSpeed = 6f;

    private Vector3 previousPosition;
    private float smoothedSpeedRatio;

    private void Start()
    {
        previousPosition = transform.position;
        smoothedSpeedRatio = 0f;
    }

    private void Update()
    {
        if (Time.deltaTime <= Mathf.Epsilon) return;

        // Đo vận tốc di chuyển thực tế trên mặt phẳng ngang (X, Z)
        Vector3 currentPos = transform.position;
        Vector3 horizontalDelta = new Vector3(
            currentPos.x - previousPosition.x,
            0f,
            currentPos.z - previousPosition.z
        );

        float currentSpeed = horizontalDelta.magnitude / Time.deltaTime;
        previousPosition = currentPos;

        float targetRatio = 0f;
        if (currentSpeed > minActiveSpeed)
        {
            targetRatio = Mathf.Clamp01(currentSpeed / maxShipSpeed);
        }

        smoothedSpeedRatio = Mathf.Lerp(
            smoothedSpeedRatio,
            targetRatio,
            Time.deltaTime * smoothSpeed
        );

        UpdateSternParticle(smoothedSpeedRatio);
        UpdateBowParticle(bowParticlesLeft, smoothedSpeedRatio);
        UpdateBowParticle(bowParticlesRight, smoothedSpeedRatio);
    }

    private void UpdateSternParticle(float ratio)
    {
        if (sternParticles == null) return;

        var emission = sternParticles.emission;
        emission.rateOverTime = ratio * maxSternEmission;

        var main = sternParticles.main;
        main.startLifetime = Mathf.Lerp(minSternLifetime, maxSternLifetime, ratio);
    }

    private void UpdateBowParticle(ParticleSystem ps, float ratio)
    {
        if (ps == null) return;

        var emission = ps.emission;
        emission.rateOverTime = ratio * maxBowEmission;

        var main = ps.main;
        main.startSpeed = Mathf.Lerp(minBowSpeed, maxBowSpeed, ratio);
    }
}