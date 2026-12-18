using UnityEngine;

public class FrontWheel : MonoBehaviour
{
    [Header("Wheel Settings")]
    public float rotationMultiplier = 100f;
    public float bounceAmount = 0.02f;
    public float bounceSpeed = 24f;

    private Vector3 initialLocalPos;

    private void Start()
    {
        initialLocalPos = transform.localPosition;
    }

    // 바퀴 굴러가는 회전 + 노면 진동 흔들림
    public void FrontWheelMove(float moveInput, float moveSpeed)
    {
        bool isMoving = Mathf.Abs(moveInput) > 0.01f;

        if (isMoving)
        {
            transform.Rotate(0f, 0f, -moveInput * moveSpeed * rotationMultiplier * Time.deltaTime);
            float bounceY = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed + 0.5f)) * bounceAmount;
            transform.localPosition = initialLocalPos + new Vector3(0f, bounceY, 0f);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPos, Time.deltaTime * 10f);
        }
    }
}
