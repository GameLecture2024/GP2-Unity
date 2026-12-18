using UnityEngine;

public class Bottom : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeAngle = 2.5f;
    public float shakeSpeed = 20f;

    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = transform.localRotation;
    }

    // rotation Z값을 회전시켜 흔들리는 효과 구현
    public void Shake(bool isMoving)
    {
        if (isMoving)
        {
            float zAngle = Mathf.Sin(Time.time * shakeSpeed) * shakeAngle;
            transform.localRotation = initialRotation * Quaternion.Euler(0f, 0f, zAngle);
        }
        else
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, initialRotation, Time.deltaTime * 10f);
        }
    }
}
