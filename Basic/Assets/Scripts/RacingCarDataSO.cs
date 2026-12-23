using UnityEngine;

[CreateAssetMenu(fileName = "NewRacingCarData", menuName = "Racing Sim 2D/Racing Car Data")]
public class RacingCarDataSO : ScriptableObject
{
    [Header("차량 식별 및 외형")]
    public string carName = "Racer";
    public Color carColor = Color.red;

    [Header("출발선 위치 오프셋")]
    [Tooltip("출발선 기준 전진 오프셋 (양수일수록 앞에서 출발)")]
    public float startOffset = 0f;

    [Header("차량 성능 스탯")]
    public float acceleration = 5f;
    public float maxSpeed = 12f;
    public float turnSpeed = 90f;
    public float fuelGauge = 100f;
    public float fuelConsumptionRate = 6f;
    [Range(0f, 1f)]
    public float driftAbility = 0.5f;
}
