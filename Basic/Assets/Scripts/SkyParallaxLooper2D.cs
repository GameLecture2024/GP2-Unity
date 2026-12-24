using UnityEngine;

[DisallowMultipleComponent]
public class SkyParallaxLooper2D : MonoBehaviour
{
    [Header("Scroll Speed (World Units / Sec)")]
    [Tooltip("왼쪽으로 흐르는 기본 배경 스크롤 속도 (거리별 차등 적용)")]
    [SerializeField] private float scrollSpeedX = 2.0f;

    [Header("Infinite Loop Settings")]
    [Tooltip("반복되는 타일 1세트의 가로 폭")]
    [SerializeField] private float segmentWidth = 36f;

    [Tooltip("배치된 타일 세트 개수 (최소 2개 이상 권장)")]
    [SerializeField] private int segmentCount = 3;

    [Header("Optional Player Speed Influence")]
    [SerializeField] private SkyPlayerController2D playerController;
    [SerializeField] private float playerHorizontalInfluence = 0.25f;

    private Transform[] segments;

    private void Awake()
    {
        CacheSegments();
    }

    private void CacheSegments()
    {
        int childCount = transform.childCount;
        segments = new Transform[childCount];
        for (int i = 0; i < childCount; i++)
        {
            segments[i] = transform.GetChild(i);
        }
        if (childCount > 0)
        {
            segmentCount = childCount;
        }
    }

    private void Update()
    {
        if (segments == null || segments.Length == 0)
        {
            CacheSegments();
            if (segments.Length == 0) return;
        }

        float dynamicSpeed = scrollSpeedX;
        if (playerController != null)
        {
            dynamicSpeed += playerController.CurrentMoveInput.x * playerHorizontalInfluence;
        }

        float deltaX = -dynamicSpeed * Time.deltaTime;
        float totalSpan = segmentWidth * segmentCount;
        float leftBoundary = -segmentWidth;

        for (int i = 0; i < segments.Length; i++)
        {
            Transform seg = segments[i];
            if (seg == null) continue;

            seg.localPosition += new Vector3(deltaX, 0f, 0f);

            // 왼쪽 경계를 완전히 벗어나면 맨 오른쪽 끝으로 재배치하여 무한 반복
            if (seg.localPosition.x <= leftBoundary)
            {
                seg.localPosition += new Vector3(totalSpan, 0f, 0f);
            }
            else if (seg.localPosition.x >= totalSpan - segmentWidth)
            {
                seg.localPosition -= new Vector3(totalSpan, 0f, 0f);
            }
        }
    }

    public void Configure(float speedX, float width, int count, SkyPlayerController2D player = null, float influence = 0.25f)
    {
        scrollSpeedX = speedX;
        segmentWidth = width;
        segmentCount = count;
        playerController = player;
        playerHorizontalInfluence = influence;
    }
}
