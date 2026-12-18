using System.Collections;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public float stopDuration = 2f;
    public bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;

        // 충돌한 오브젝트 또는 부모 오브젝트에서 Car 컴포넌트 탐색
        Car car = other.GetComponent<Car>();
        if (car == null)
        {
            car = other.GetComponentInParent<Car>();
        }

        if (car != null)
        {
            hasTriggered = true;
            StartCoroutine(StopCarRoutine(car));
        }
    }

    private IEnumerator StopCarRoutine(Car car)
    {
        float originalSpeed = car.moveSpeed;
        car.moveSpeed = 0f;

        yield return new WaitForSeconds(stopDuration);

        // 2초 후 원래 이동 속도로 복구
        if (car != null)
        {
            car.moveSpeed = originalSpeed;
        }
    }
}
