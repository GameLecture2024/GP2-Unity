using UnityEngine;

public class RacingCarSim2D : MonoBehaviour
{
    [Header("차량 데이터 (ScriptableObject 연결)")]
    public RacingCarDataSO carData;

    [Header("런타임 상태 (Start에서 데이터 로드 후 Update에서 갱신)")]
    public string carName;
    public float startOffset;
    public float currentSpeed;
    public float acceleration;
    public float maxSpeed;
    public float turnSpeed;
    public float fuelGauge;
    public float fuelConsumptionRate;
    public float driftAbility;

    [Header("2D 시뮬레이션 주행 설정")]
    public float trackTurnFrequency = 1.2f;
    public float finishDistance = 40f;

    private float distanceTraveled = 0f;
    private float turnTimer = 0f;
    private float targetSteer = 0f;
    private bool isFinished = false;
    private bool isOutOfFuel = false;

    void Start()
    {
        if (carData != null)
        {
            carName = carData.carName;
            startOffset = carData.startOffset;
            acceleration = carData.acceleration;
            maxSpeed = carData.maxSpeed;
            turnSpeed = carData.turnSpeed;
            fuelGauge = carData.fuelGauge;
            fuelConsumptionRate = carData.fuelConsumptionRate;
            driftAbility = carData.driftAbility;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = carData.carColor;
            }
        }
        else
        {
            carName = gameObject.name;
            startOffset = Random.Range(0f, 3f);
            acceleration = Random.Range(4f, 8f);
            maxSpeed = Random.Range(10f, 16f);
            turnSpeed = Random.Range(60f, 120f);
            fuelGauge = Random.Range(80f, 130f);
            fuelConsumptionRate = 6f;
            driftAbility = Random.Range(0.2f, 0.9f);
        }

        transform.position += transform.up * startOffset;
        currentSpeed = 0f;

        Debug.Log($"[2D 출발 준비] {carName} | 출발 오프셋: +{startOffset:F1}m | 최고속도: {maxSpeed:F1} | 회전속도: {turnSpeed:F1} | 연료: {fuelGauge:F1} | 드리프트: {driftAbility:F2}");
    }

    void Update()
    {
        if (isFinished || isOutOfFuel)
        {
            return;
        }

        float dt = Time.deltaTime;

        if (fuelGauge <= 0f)
        {
            fuelGauge = 0f;
            currentSpeed = 0f;
            isOutOfFuel = true;
            Debug.Log($"[연료 소진] {carName} 차량이 연료 부족으로 멈췄습니다.");
            return;
        }

        turnTimer += dt;
        if (turnTimer >= trackTurnFrequency)
        {
            turnTimer = 0f;
            targetSteer = Random.Range(-1f, 1f);
        }

        float steerAmount = -targetSteer * turnSpeed * dt;
        transform.Rotate(0f, 0f, steerAmount);

        bool isDrifting = Mathf.Abs(targetSteer) > 0.65f;
        float cornerSpeedLimit = isDrifting
            ? maxSpeed * Mathf.Lerp(0.65f, 0.95f, driftAbility)
            : maxSpeed;

        if (currentSpeed < cornerSpeedLimit)
        {
            currentSpeed += acceleration * dt;
            if (currentSpeed > cornerSpeedLimit)
            {
                currentSpeed = cornerSpeedLimit;
            }
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, cornerSpeedLimit, acceleration * dt);
        }

        Vector3 moveStep = transform.up * (currentSpeed * dt);
        transform.position += moveStep;
        distanceTraveled += moveStep.magnitude;

        float speedRatio = currentSpeed / maxSpeed;
        float driftFuelPenalty = isDrifting ? (1.3f - driftAbility * 0.3f) : 1f;
        fuelGauge -= fuelConsumptionRate * speedRatio * driftFuelPenalty * dt;

        if (distanceTraveled >= finishDistance)
        {
            isFinished = true;
            Debug.Log($"[결승선 통과] {carName} 완주! (남은 연료: {fuelGauge:F1})");
        }
    }
}
