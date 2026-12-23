using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRacingCar2D : MonoBehaviour
{
    [Header("차량 데이터 (ScriptableObject 연결)")]
    public RacingCarDataSO carData;

    [Header("런타임 상태")]
    public string carName = "Player";
    public float startOffset = 0f;
    public float acceleration = 7f;
    public float maxSpeed = 14f;
    public float turnSpeed = 130f;
    public float fuelGauge = 120f;
    public float fuelConsumptionRate = 5f;
    [Range(0f, 1f)]
    public float driftAbility = 0.7f;

    [Header("주행 및 물리 감각 설정")]
    public float finishDistance = 40f;
    [Tooltip("횡방향 미끄러짐 억제 강도 (높을수록 그립력이 좋고, 드리프트 시 낮아짐)")]
    public float lateralGrip = 6f;

    private InputAction driveAction;
    private InputAction driftAction;

    private Vector2 velocity = Vector2.zero;
    private float distanceTraveled = 0f;
    private bool isFinished = false;
    private bool isOutOfFuel = false;

    void OnEnable()
    {
        // 뉴 인풋 시스템 내장 InputAction 생성 (WASD 및 방향키)
        driveAction = new InputAction(name: "Drive", type: InputActionType.Value);
        driveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        driveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        // 드리프트 키 (Left Shift 또는 Space)
        driftAction = new InputAction(name: "Drift", type: InputActionType.Button);
        driftAction.AddBinding("<Keyboard>/leftShift");
        driftAction.AddBinding("<Keyboard>/space");

        driveAction.Enable();
        driftAction.Enable();
    }

    void OnDisable()
    {
        if (driveAction != null)
        {
            driveAction.Disable();
            driveAction.Dispose();
        }
        if (driftAction != null)
        {
            driftAction.Disable();
            driftAction.Dispose();
        }
    }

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

        transform.position += transform.up * startOffset;
        velocity = Vector2.zero;

        Debug.Log($"[플레이어 출발 준비] {carName} (WASD/방향키 주행, Shift/Space 드리프트) | 최고속도: {maxSpeed:F1} | 회전속도: {turnSpeed:F1} | 연료: {fuelGauge:F1}");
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
            velocity = Vector2.zero;
            isOutOfFuel = true;
            Debug.Log($"[연료 소진] {carName} 차량의 연료가 바닥났습니다!");
            return;
        }

        Vector2 moveInput = driveAction.ReadValue<Vector2>();
        float throttle = moveInput.y;
        float steerInput = moveInput.x;
        bool isDrifting = driftAction.IsPressed();

        Vector2 forwardDir = transform.up;
        Vector2 rightDir = transform.right;

        // 1. 벡터 내적(Dot Product)을 이용한 전진/후진 및 횡방향 속도 성분 분해
        float forwardSpeed = Vector2.Dot(velocity, forwardDir);
        float lateralSpeed = Vector2.Dot(velocity, rightDir);

        // 2. 가속 및 브레이크/후진 처리
        if (throttle > 0f)
        {
            forwardSpeed += throttle * acceleration * dt;
        }
        else if (throttle < 0f)
        {
            // 전진 중 브레이크 시 더 강한 감속, 정지 상태에서는 후진 가속
            float brakeMultiplier = (forwardSpeed > 0.1f) ? 1.8f : 0.7f;
            forwardSpeed += throttle * acceleration * brakeMultiplier * dt;
        }
        else
        {
            // 자연 구름 저항 감속
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, acceleration * 0.4f * dt);
        }

        float currentMaxSpeed = isDrifting
            ? maxSpeed * Mathf.Lerp(0.75f, 0.96f, driftAbility)
            : maxSpeed;
        forwardSpeed = Mathf.Clamp(forwardSpeed, -maxSpeed * 0.4f, currentMaxSpeed);

        // 3. 벡터 외적(Cross Product Z성분)을 이용한 조향 토크 및 진행 방향 보정
        // 실제 속도 벡터(velocity)와 차체 전방 벡터(forwardDir)의 2D 외적으로 차체가 미끄러지는 각도(슬립) 계산
        float slipCrossZ = 0f;
        if (velocity.sqrMagnitude > 0.05f)
        {
            Vector2 velDir = velocity.normalized;
            slipCrossZ = forwardDir.x * velDir.y - forwardDir.y * velDir.x;
        }

        // 속도에 비례한 회전량 + 드리프트 시 추가 선회력
        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / (maxSpeed * 0.35f));
        float reverseSign = (forwardSpeed >= -0.05f) ? 1f : -1f;
        float driftTurnBoost = isDrifting ? Mathf.Lerp(1.1f, 1.45f, driftAbility) : 1f;

        // 조향 입력 회전 + 외적 기반 오버스티어(슬립) 자연 복원/유지 보정
        float steerAngle = -steerInput * turnSpeed * driftTurnBoost * speedFactor * reverseSign * dt;
        float slipAssistAngle = slipCrossZ * (isDrifting ? 15f : 35f) * speedFactor * dt;
        transform.Rotate(0f, 0f, steerAngle + slipAssistAngle);

        // 회전 후 갱신된 차체 기준 벡터 재계산
        forwardDir = transform.up;
        rightDir = transform.right;

        // 4. 내적으로 구한 횡방향 미끄러짐(lateralSpeed)을 그립력에 따라 감쇠시켜 코너링 조작감 향상
        float activeGrip = isDrifting
            ? lateralGrip * Mathf.Lerp(0.55f, 0.2f, driftAbility)
            : lateralGrip;
        lateralSpeed = Mathf.MoveTowards(lateralSpeed, 0f, activeGrip * dt);

        // 전진 성분 + 감쇠된 횡방향 성분을 합쳐 최종 속도 벡터 재구성
        velocity = forwardDir * forwardSpeed + rightDir * lateralSpeed;

        Vector3 moveStep = (Vector3)velocity * dt;
        transform.position += moveStep;

        // 결승선 방향(월드 위쪽) 실제 전진 거리 누적
        distanceTraveled += Vector2.Dot(velocity, Vector2.up) * dt;

        // 5. 연료 소모 계산
        float speedRatio = Mathf.Abs(forwardSpeed) / maxSpeed;
        float driftFuelPenalty = isDrifting ? (1.25f - driftAbility * 0.25f) : 1f;
        fuelGauge -= fuelConsumptionRate * speedRatio * driftFuelPenalty * dt;

        if (distanceTraveled >= finishDistance)
        {
            isFinished = true;
            Debug.Log($"[결승선 통과] {carName} 완주 성공! (남은 연료: {fuelGauge:F1})");
        }
    }
}
