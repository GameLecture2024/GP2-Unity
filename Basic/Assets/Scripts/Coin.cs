using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("초당 회전 속도 (각도)")]
    public float rotationSpeed = 180f;
    [Tooltip("회전할 축 (기본값: Y축)")]
    public Vector3 rotationAxis = Vector3.up;

    [Header("Scale Animation Settings")]
    [Tooltip("크기가 변하는 속도")]
    public float scaleSpeed = 3f;
    [Tooltip("기본 크기 대비 변화 폭 (예: 0.2면 0.8배 ~ 1.2배 사이로 변화)")]
    public float scaleAmount = 0.2f;

    private Vector3 initialScale;

    void Start()
    {
        // 오브젝트의 초기 크기를 저장합니다.
        initialScale = transform.localScale;
    }

    void Update()
    {
        // 1. 지정된 축을 기준으로 계속 회전합니다.
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);

        // 2. Sin 함수를 이용해 크기가 부드럽게 작아졌다 커졌다를 반복합니다.
        float scaleOffset = Mathf.Sin(Time.time * scaleSpeed) * scaleAmount;
        transform.localScale = initialScale * (1f + scaleOffset);
    }
}
