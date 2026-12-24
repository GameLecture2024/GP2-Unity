using UnityEngine;
using UnityEditor;

public class Cloud2DBuilderEditor : EditorWindow
{
    private enum CloudShape
    {
        Circle,
        Capsule
    }

    [MenuItem("Tools/Create 2D Cloud (Basic Primitives)")]
    public static void BuildCloud2D()
    {
        GameObject root = new GameObject("Cloud2D_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create 2D Cloud");

        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        // 1. 구름 하단 평평한 베이스 (Capsule)
        CreatePart(root.transform, "Cloud_BaseCapsule", CloudShape.Capsule,
            new Vector3(0f, -0.35f, 0f), 90f, new Vector3(0.85f, 2.6f, 1f), "#F8FAFC", 245, -8);

        // 2. 구름 하단 그림자 베이스 (입체감용 연한 회청색)
        CreatePart(root.transform, "Cloud_BottomShadow", CloudShape.Capsule,
            new Vector3(0f, -0.48f, 0f), 90f, new Vector3(0.55f, 2.35f, 1f), "#CBD5E1", 230, -9);

        // 3. 중앙 메인 봉우리 (가장 큰 원)
        CreatePart(root.transform, "Cloud_PuffCenter", CloudShape.Circle,
            new Vector3(0.05f, 0.25f, 0f), 0f, new Vector3(1.55f, 1.55f, 1f), "#FFFFFF", 250, -7);

        // 4. 좌측 중간 봉우리
        CreatePart(root.transform, "Cloud_PuffLeftMid", CloudShape.Circle,
            new Vector3(-0.85f, 0.05f, 0f), 0f, new Vector3(1.15f, 1.15f, 1f), "#F8FAFC", 245, -8);

        // 5. 우측 중간 봉우리
        CreatePart(root.transform, "Cloud_PuffRightMid", CloudShape.Circle,
            new Vector3(0.95f, 0.0f, 0f), 0f, new Vector3(1.2f, 1.2f, 1f), "#F8FAFC", 245, -8);

        // 6. 좌측 끝 작은 뭉게구름
        CreatePart(root.transform, "Cloud_PuffLeftTip", CloudShape.Circle,
            new Vector3(-1.55f, -0.22f, 0f), 0f, new Vector3(0.75f, 0.75f, 1f), "#F1F5F9", 240, -9);

        // 7. 우측 끝 작은 뭉게구름
        CreatePart(root.transform, "Cloud_PuffRightTip", CloudShape.Circle,
            new Vector3(1.65f, -0.25f, 0f), 0f, new Vector3(0.7f, 0.7f, 1f), "#F1F5F9", 240, -9);

        Selection.activeGameObject = root;
        Debug.Log("[Cloud2DBuilder] 2D 기본 도형(Circle, Capsule) 7개로 구름 생성 완료!");
    }

    private static void CreatePart(Transform parent, string partName, CloudShape shape, Vector3 localPos, float zRot, Vector3 localScale, string hexColor, byte alpha, int sortingOrder)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.Euler(0f, 0f, zRot);
        part.transform.localScale = localScale;

        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = CreatePrimitiveSprite(shape);

        if (ColorUtility.TryParseHtmlString(hexColor, out Color color))
        {
            color.a = alpha / 255f;
            sr.color = color;
        }
        sr.sortingOrder = sortingOrder;
    }

    private static Sprite CreatePrimitiveSprite(CloudShape shape)
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];

        float center = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1);
                float v = y / (float)(size - 1);
                bool inside = false;

                if (shape == CloudShape.Circle)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    inside = (dx * dx + dy * dy) <= 1f;
                }
                else if (shape == CloudShape.Capsule)
                {
                    float cx = (u - 0.5f) * 2f;
                    float cy = (v - 0.5f) * 4f;
                    if (Mathf.Abs(cy) <= 1f)
                    {
                        inside = Mathf.Abs(cx) <= 1f;
                    }
                    else
                    {
                        float capY = cy > 1f ? cy - 1f : cy + 1f;
                        inside = (cx * cx + capY * capY) <= 1f;
                    }
                }

                pixels[y * size + x] = inside ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        float ppu = shape == CloudShape.Capsule ? size * 0.5f : size;
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), ppu);
    }
}
