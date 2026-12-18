using UnityEngine;

public class Window : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeAmount = 0.02f;
    public float shakeSpeed = 30f;

    private Vector3 initialLocalPos;

    private void Start()
    {
        initialLocalPos = transform.localPosition;
    }

    // 차체와 약간 다른 주기의 진동으로 흔들림 표현
    public void WindowMove(bool isMoving)
    {
        if (isMoving)
        {
            float offsetY = Mathf.Cos(Time.time * shakeSpeed) * shakeAmount;
            transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 10f);
        }
    }
}
