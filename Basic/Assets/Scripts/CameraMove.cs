using System.Collections;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("이동할 목표 X, Y 좌표")]
    public Vector2 targetPosition = new Vector2(5f, 3f);

    [Tooltip("목표 좌표까지 이동하는 데 걸리는 시간 (초)")]
    public float duration = 2f;

    [Tooltip("게임 시작 시 자동으로 이동할지 여부")]
    public bool moveOnStart = true;

    [Tooltip("부드러운 감속/가속(SmoothStep) 적용 여부")]
    public bool smoothMovement = true;

    private Coroutine moveCoroutine;

    void Start()
    {
        if (moveOnStart)
        {
            MoveTo(targetPosition, duration);
        }
    }

    /// <summary>
    /// 인스펙터에 설정된 목표 좌표와 시간으로 이동을 시작합니다.
    /// </summary>
    public void StartMove()
    {
        MoveTo(targetPosition, duration);
    }

    /// <summary>
    /// 지정된 X, Y 좌표로 일정 시간(time) 동안 카메라를 이동시킵니다. (Z축은 유지)
    /// </summary>
    public void MoveTo(Vector2 targetXY, float time)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveRoutine(targetXY, time));
    }

    private IEnumerator MoveRoutine(Vector2 targetXY, float time)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(targetXY.x, targetXY.y, startPos.z);

        if (time <= 0f)
        {
            transform.position = endPos;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / time);

            if (smoothMovement)
            {
                t = Mathf.SmoothStep(0f, 1f, t);
            }

            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        transform.position = endPos;
        moveCoroutine = null;
    }
}
