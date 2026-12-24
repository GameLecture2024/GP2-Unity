using UnityEngine;

[DisallowMultipleComponent]
public class ParallaxLayer2D : MonoBehaviour
{
    [Header("Target Camera")]
    [Tooltip("비워두면 자동으로 Main Camera를 참조합니다.")]
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax Factor (X, Y)")]
    [Tooltip("1.0 = 카메라와 완전히 같이 이동(하늘 고정) | 0.0 = 월드 고정(플레이 영역) | 음수(-0.25) = 카메라 반대 방향으로 빠르게 이동(전경)")]
    [SerializeField] private Vector2 parallaxFactor = new Vector2(0.5f, 0.2f);

    [Header("Infinite Horizontal Loop (Optional)")]
    [SerializeField] private bool enableInfiniteHorizontalLoop = false;
    [SerializeField] private float loopWidth = 45f;

    private Vector3 previousCameraPosition;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform != null)
        {
            previousCameraPosition = cameraTransform.position;
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                previousCameraPosition = cameraTransform.position;
            }
            return;
        }

        Vector3 cameraDelta = cameraTransform.position - previousCameraPosition;

        transform.position += new Vector3(
            cameraDelta.x * parallaxFactor.x,
            cameraDelta.y * parallaxFactor.y,
            0f
        );

        if (enableInfiniteHorizontalLoop && loopWidth > 0.01f)
        {
            float distanceFromCameraX = cameraTransform.position.x - transform.position.x;
            if (Mathf.Abs(distanceFromCameraX) >= loopWidth)
            {
                float offset = (distanceFromCameraX > 0f) ? loopWidth : -loopWidth;
                transform.position += new Vector3(offset, 0f, 0f);
            }
        }

        previousCameraPosition = cameraTransform.position;
    }

    public void Configure(Vector2 factor, bool infiniteLoop = false, float width = 45f, Transform targetCamera = null)
    {
        parallaxFactor = factor;
        enableInfiniteHorizontalLoop = infiniteLoop;
        loopWidth = width;
        if (targetCamera != null)
        {
            cameraTransform = targetCamera;
        }
    }
}
