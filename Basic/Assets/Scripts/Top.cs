using UnityEngine;

public class Top : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeAmount = 0.03f;
    public float shakeSpeed = 25f;

    private Vector3 initialLocalPos;

    private void Start()
    {
        initialLocalPos = transform.localPosition;
    }

    // 위아래 미세 진동으로 흔들림 표현
    public void TopMove(bool isMoving)
    {
        if (isMoving)
        {
            float offsetY = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
            transform.localPosition = initialLocalPos + new Vector3(0f, offsetY, 0f);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 10f);
        }
    }
}
