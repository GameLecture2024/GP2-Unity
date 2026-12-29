using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BubbleShooterGameManager : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public enum BubbleColor
    {
        None = 0,
        Pink = 1,
        Blue = 2,
        Yellow = 3
    }

    private class GridNode
    {
        public int row;
        public int col;
        public BubbleColor color;
        public RectTransform rect;
        public Image image;
    }

    [Header("Grid & Physics Settings")]
    [SerializeField] private float bubbleDiameter = 110f;
    [SerializeField] private float rowHeight = 95f;
    [SerializeField] private float gridStartX = 60f;
    [SerializeField] private float gridStartY = -55f;
    [SerializeField] private float shootSpeed = 1900f;
    [SerializeField] private float snapDistance = 96f;
    [SerializeField] private int maxRows = 12;

    [Header("Gameplay Rules")]
    [SerializeField] private int remainingBubbles = 25;
    [SerializeField] private int goalScore = 1000;
    [SerializeField] private int scorePerBubble = 50;

    // UI References (Auto-bound from MainCanvas)
    private RectTransform playfieldRect;
    private RectTransform gridContainer;
    private RectTransform activeLayer;
    private RectTransform mainLauncher;
    private RectTransform aimLine;
    private Image currentBubbleImg;
    private Image nextBubbleImg;
    private Text remainCountText;
    private Text currentScoreText;
    private Text stageText;
    private Button swapButton;
    private Button pauseButton;

    // Runtime State
    private readonly Dictionary<Vector2Int, GridNode> grid = new Dictionary<Vector2Int, GridNode>();
    private Sprite circleSprite;

    private BubbleColor currentColor;
    private BubbleColor nextColor;
    private int currentScore = 0;

    private bool isAiming = false;
    private bool isShooting = false;
    private bool isGameOver = false;
    private bool isPaused = false;

    private RectTransform flyingBubbleRect;
    private BubbleColor flyingBubbleColor;
    private Vector2 flyDirection;
    private Vector2 aimDirection = Vector2.up;

    private void Start()
    {
        AutoBindUI();
        ParseExistingMockupBubbles();
        InitShooterColors();
        UpdateHUD();
    }

    private void AutoBindUI()
    {
        Transform canvas = transform.root;
        playfieldRect = canvas.Find("Playfield_Area") as RectTransform;
        gridContainer = playfieldRect.Find("BubbleGrid_Container") as RectTransform;
        activeLayer = playfieldRect.Find("ActiveBubble_Layer") as RectTransform;

        Transform topHud = canvas.Find("TopHUD_Panel");
        currentScoreText = topHud.Find("CurrentScore_Text")?.GetComponent<Text>();
        stageText = topHud.Find("Stage_Banner/Stage_Text")?.GetComponent<Text>();
        pauseButton = topHud.Find("Pause_Button")?.GetComponent<Button>();

        Transform bottomPanel = canvas.Find("BottomLauncher_Panel");
        remainCountText = bottomPanel.Find("RemainingBubble_Sign/RemainCount_Text")?.GetComponent<Text>();
        nextBubbleImg = bottomPanel.Find("SubCharacter_Image/NextBubble_Image")?.GetComponent<Image>();
        swapButton = bottomPanel.Find("Swap_Button")?.GetComponent<Button>();

        mainLauncher = bottomPanel.Find("MainLauncher_Root") as RectTransform;
        aimLine = mainLauncher.Find("AimLine_UI") as RectTransform;
        currentBubbleImg = mainLauncher.Find("CurrentBubble_Image")?.GetComponent<Image>();

        if (currentBubbleImg != null)
        {
            circleSprite = currentBubbleImg.sprite;
        }

        if (swapButton != null)
        {
            swapButton.onClick.RemoveAllListeners();
            swapButton.onClick.AddListener(SwapBubbles);
        }

        if (pauseButton != null)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(TogglePause);
        }

        if (aimLine != null)
        {
            aimLine.gameObject.SetActive(false);
        }
    }

    private void ParseExistingMockupBubbles()
    {
        grid.Clear();
        List<Transform> children = new List<Transform>();
        for (int i = 0; i < gridContainer.childCount; i++)
        {
            children.Add(gridContainer.GetChild(i));
        }

        foreach (Transform child in children)
        {
            RectTransform rt = child as RectTransform;
            Image img = child.GetComponent<Image>();
            if (rt == null || img == null) continue;

            Vector2Int cell = WorldPosToNearestCell(rt.anchoredPosition);
            BubbleColor col = ClassifyColor(img.color);
            if (col == BubbleColor.None) col = BubbleColor.Pink;

            rt.anchoredPosition = GetCellAnchoredPosition(cell.x, cell.y);
            rt.name = $"Bubble_{cell.x}_{cell.y}";
            img.color = GetColorValue(col);

            grid[cell] = new GridNode
            {
                row = cell.x,
                col = cell.y,
                color = col,
                rect = rt,
                image = img
            };
        }
    }

    private void InitShooterColors()
    {
        currentColor = GetRandomAvailableColor();
        nextColor = GetRandomAvailableColor();
        RefreshShooterVisuals();
    }

    private void RefreshShooterVisuals()
    {
        if (currentBubbleImg != null)
        {
            currentBubbleImg.gameObject.SetActive(remainingBubbles > 0 && !isShooting);
            currentBubbleImg.color = GetColorValue(currentColor);
        }
        if (nextBubbleImg != null)
        {
            nextBubbleImg.gameObject.SetActive(remainingBubbles > 1);
            nextBubbleImg.color = GetColorValue(nextColor);
        }
    }

    public void SwapBubbles()
    {
        if (isShooting || isGameOver || isPaused || remainingBubbles <= 1) return;
        BubbleColor temp = currentColor;
        currentColor = nextColor;
        nextColor = temp;
        RefreshShooterVisuals();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    // --- Pointer Aiming & Firing ---
    public void OnPointerDown(PointerEventData eventData)
    {
        if (isShooting || isGameOver || isPaused || remainingBubbles <= 0) return;
        isAiming = true;
        if (aimLine != null) aimLine.gameObject.SetActive(true);
        UpdateAim(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isAiming || isShooting || isGameOver || isPaused) return;
        UpdateAim(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isAiming) return;
        isAiming = false;
        if (aimLine != null) aimLine.gameObject.SetActive(false);

        if (isShooting || isGameOver || isPaused || remainingBubbles <= 0) return;
        FireBubble();
    }

    private void UpdateAim(PointerEventData eventData)
    {
        Vector2 launcherScreenPos = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, currentBubbleImg.transform.position);
        Vector2 dir = (eventData.position - launcherScreenPos).normalized;

        // 위쪽 방향으로만 발사되도록 각도 제한 (-72도 ~ +72도)
        if (dir.y < 0.25f)
        {
            dir.y = 0.25f;
            dir.x = dir.x >= 0f ? 0.968f : -0.968f;
            dir.Normalize();
        }

        aimDirection = dir;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        angle = Mathf.Clamp(angle, -72f, 72f);
        aimDirection = Quaternion.Euler(0f, 0f, angle) * Vector2.up;

        if (aimLine != null)
        {
            aimLine.localEulerAngles = new Vector3(0f, 0f, angle);
        }
    }

    private void FireBubble()
    {
        isShooting = true;
        flyingBubbleColor = currentColor;
        flyDirection = aimDirection.normalized;

        remainingBubbles--;
        UpdateHUD();

        // ActiveBubble_Layer에 발사체 UI 생성
        GameObject go = new GameObject("FlyingBubble_UI");
        go.transform.SetParent(activeLayer, false);
        flyingBubbleRect = go.AddComponent<RectTransform>();
        flyingBubbleRect.anchorMin = new Vector2(0.5f, 0.5f);
        flyingBubbleRect.anchorMax = new Vector2(0.5f, 0.5f);
        flyingBubbleRect.pivot = new Vector2(0.5f, 0.5f);
        flyingBubbleRect.sizeDelta = new Vector2(bubbleDiameter, bubbleDiameter);
        flyingBubbleRect.position = currentBubbleImg.transform.position;

        Image img = go.AddComponent<Image>();
        img.sprite = circleSprite;
        img.color = GetColorValue(flyingBubbleColor);
        img.raycastTarget = false;

        currentBubbleImg.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!isShooting || flyingBubbleRect == null || isPaused) return;

        Vector2 pos = flyingBubbleRect.anchoredPosition;
        pos += flyDirection * shootSpeed * Time.deltaTime;

        // Playfield 좌우 경계 반사 (폭 1000 기준: -445 ~ +445)
        float halfPlayWidth = (playfieldRect.rect.width * 0.5f) - (bubbleDiameter * 0.5f);
        if (pos.x <= -halfPlayWidth)
        {
            pos.x = -halfPlayWidth;
            flyDirection.x = Mathf.Abs(flyDirection.x);
        }
        else if (pos.x >= halfPlayWidth)
        {
            pos.x = halfPlayWidth;
            flyDirection.x = -Mathf.Abs(flyDirection.x);
        }

        flyingBubbleRect.anchoredPosition = pos;

        // gridContainer 기준 로컬 좌표 변환 후 충돌 검사
        Vector2 posInGrid = WorldToGridLocalPos(flyingBubbleRect.position);

        bool hitTop = posInGrid.y >= gridStartY;
        bool hitBubble = false;

        foreach (var kvp in grid)
        {
            if (Vector2.Distance(posInGrid, kvp.Value.rect.anchoredPosition) <= snapDistance)
            {
                hitBubble = true;
                break;
            }
        }

        if (hitTop || hitBubble)
        {
            SnapFlyingBubble(posInGrid);
        }
    }

    private void SnapFlyingBubble(Vector2 posInGrid)
    {
        Vector2Int targetCell = FindNearestEmptyCell(posInGrid);

        // gridContainer 자식으로 편입
        flyingBubbleRect.SetParent(gridContainer, false);
        flyingBubbleRect.anchorMin = new Vector2(0f, 1f);
        flyingBubbleRect.anchorMax = new Vector2(0f, 1f);
        flyingBubbleRect.pivot = new Vector2(0.5f, 0.5f);
        flyingBubbleRect.anchoredPosition = GetCellAnchoredPosition(targetCell.x, targetCell.y);
        flyingBubbleRect.name = $"Bubble_{targetCell.x}_{targetCell.y}";

        Image img = flyingBubbleRect.GetComponent<Image>();
        grid[targetCell] = new GridNode
        {
            row = targetCell.x,
            col = targetCell.y,
            color = flyingBubbleColor,
            rect = flyingBubbleRect,
            image = img
        };

        flyingBubbleRect = null;
        isShooting = false;

        // 1. 같은 색상 3개 이상 매치 확인 및 제거
        List<Vector2Int> matched = FindColorCluster(targetCell, flyingBubbleColor);
        if (matched.Count >= 3)
        {
            RemoveBubbles(matched);

            // 2. 천장과 연결이 끊긴 고립 버블 낙하 제거
            List<Vector2Int> floating = FindFloatingBubbles();
            if (floating.Count > 0)
            {
                RemoveBubbles(floating);
            }
        }

        // 다음 버블 장전
        currentColor = nextColor;
        nextColor = GetRandomAvailableColor();
        RefreshShooterVisuals();
        UpdateHUD();
        CheckEndCondition();
    }

    private void RemoveBubbles(List<Vector2Int> cells)
    {
        foreach (Vector2Int cell in cells)
        {
            if (grid.TryGetValue(cell, out GridNode node))
            {
                if (node.rect != null)
                {
                    Destroy(node.rect.gameObject);
                }
                grid.Remove(cell);
                currentScore += scorePerBubble;
            }
        }
    }

    // --- Hex Grid Math & BFS ---
    private Vector2 GetCellAnchoredPosition(int row, int col)
    {
        float offsetX = (row % 2 == 1) ? bubbleDiameter * 0.5f : 0f;
        float x = gridStartX + offsetX + (col * bubbleDiameter);
        float y = gridStartY - (row * rowHeight);
        return new Vector2(x, y);
    }

    private int GetMaxColsForRow(int row)
    {
        return (row % 2 == 0) ? 9 : 8;
    }

    private Vector2Int WorldPosToNearestCell(Vector2 anchoredPos)
    {
        int row = Mathf.Clamp(Mathf.RoundToInt((gridStartY - anchoredPos.y) / rowHeight), 0, maxRows - 1);
        float offsetX = (row % 2 == 1) ? bubbleDiameter * 0.5f : 0f;
        int maxCols = GetMaxColsForRow(row);
        int col = Mathf.Clamp(Mathf.RoundToInt((anchoredPos.x - gridStartX - offsetX) / bubbleDiameter), 0, maxCols - 1);
        return new Vector2Int(row, col);
    }

    private Vector2Int FindNearestEmptyCell(Vector2 posInGrid)
    {
        Vector2Int bestCell = WorldPosToNearestCell(posInGrid);
        if (!grid.ContainsKey(bestCell)) return bestCell;

        float minDist = float.MaxValue;
        for (int r = 0; r < maxRows; r++)
        {
            int cols = GetMaxColsForRow(r);
            for (int c = 0; c < cols; c++)
            {
                Vector2Int candidate = new Vector2Int(r, c);
                if (grid.ContainsKey(candidate)) continue;

                float dist = Vector2.Distance(posInGrid, GetCellAnchoredPosition(r, c));
                if (dist < minDist)
                {
                    minDist = dist;
                    bestCell = candidate;
                }
            }
        }
        return bestCell;
    }

    private List<Vector2Int> GetNeighbors(Vector2Int cell)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        int r = cell.x;
        int c = cell.y;
        bool isOdd = (r % 2 == 1);

        int[,] offsets = isOdd
            ? new int[,] { { 0, -1 }, { 0, 1 }, { -1, 0 }, { -1, 1 }, { 1, 0 }, { 1, 1 } }
            : new int[,] { { 0, -1 }, { 0, 1 }, { -1, -1 }, { -1, 0 }, { 1, -1 }, { 1, 0 } };

        for (int i = 0; i < 6; i++)
        {
            int nr = r + offsets[i, 0];
            int nc = c + offsets[i, 1];
            if (nr >= 0 && nr < maxRows && nc >= 0 && nc < GetMaxColsForRow(nr))
            {
                neighbors.Add(new Vector2Int(nr, nc));
            }
        }
        return neighbors;
    }

    private List<Vector2Int> FindColorCluster(Vector2Int start, BubbleColor targetColor)
    {
        List<Vector2Int> cluster = new List<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int curr = queue.Dequeue();
            cluster.Add(curr);

            foreach (Vector2Int next in GetNeighbors(curr))
            {
                if (!visited.Contains(next) && grid.TryGetValue(next, out GridNode node) && node.color == targetColor)
                {
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }
        }
        return cluster;
    }

    private List<Vector2Int> FindFloatingBubbles()
    {
        HashSet<Vector2Int> connectedToCeiling = new HashSet<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        foreach (var kvp in grid)
        {
            if (kvp.Key.x == 0)
            {
                connectedToCeiling.Add(kvp.Key);
                queue.Enqueue(kvp.Key);
            }
        }

        while (queue.Count > 0)
        {
            Vector2Int curr = queue.Dequeue();
            foreach (Vector2Int next in GetNeighbors(curr))
            {
                if (!connectedToCeiling.Contains(next) && grid.ContainsKey(next))
                {
                    connectedToCeiling.Add(next);
                    queue.Enqueue(next);
                }
            }
        }

        List<Vector2Int> floating = new List<Vector2Int>();
        foreach (var kvp in grid)
        {
            if (!connectedToCeiling.Contains(kvp.Key))
            {
                floating.Add(kvp.Key);
            }
        }
        return floating;
    }

    private void CheckEndCondition()
    {
        if (grid.Count == 0 || currentScore >= goalScore)
        {
            isGameOver = true;
            if (stageText != null) stageText.text = "스테이지 클리어!";
            return;
        }

        foreach (var kvp in grid)
        {
            if (kvp.Key.x >= maxRows - 1)
            {
                isGameOver = true;
                if (stageText != null) stageText.text = "게임 오버";
                return;
            }
        }

        if (remainingBubbles <= 0)
        {
            isGameOver = true;
            if (stageText != null) stageText.text = "버블 소진!";
        }
    }

    private void UpdateHUD()
    {
        if (remainCountText != null) remainCountText.text = Mathf.Max(0, remainingBubbles).ToString();
        if (currentScoreText != null) currentScoreText.text = currentScore.ToString();
    }

    private Vector2 WorldToGridLocalPos(Vector3 worldPos)
    {
        Vector3 local = gridContainer.InverseTransformPoint(worldPos);
        // gridContainer의 pivot이 (0.5, 1)이므로 anchorMin(0, 1) 기준 좌표로 보정
        return new Vector2(local.x + (gridContainer.rect.width * 0.5f), local.y);
    }

    private BubbleColor GetRandomAvailableColor()
    {
        HashSet<BubbleColor> existingColors = new HashSet<BubbleColor>();
        foreach (var kvp in grid)
        {
            existingColors.Add(kvp.Value.color);
        }

        if (existingColors.Count == 0)
        {
            return (BubbleColor)Random.Range(1, 4);
        }

        List<BubbleColor> pool = new List<BubbleColor>(existingColors);
        return pool[Random.Range(0, pool.Count)];
    }

    private Color32 GetColorValue(BubbleColor col)
    {
        switch (col)
        {
            case BubbleColor.Pink: return new Color32(255, 110, 185, 255);
            case BubbleColor.Blue: return new Color32(50, 175, 255, 255);
            case BubbleColor.Yellow: return new Color32(255, 225, 45, 255);
            default: return new Color32(255, 255, 255, 255);
        }
    }

    private BubbleColor ClassifyColor(Color c)
    {
        if (c.r > 0.8f && c.b > 0.5f && c.g < 0.7f) return BubbleColor.Pink;
        if (c.b > 0.8f && c.r < 0.5f) return BubbleColor.Blue;
        return BubbleColor.Yellow;
    }
}
