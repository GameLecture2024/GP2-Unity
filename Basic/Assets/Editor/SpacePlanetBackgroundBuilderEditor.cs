using UnityEngine;
using UnityEditor;

public class SpacePlanetBackgroundBuilderEditor : EditorWindow
{
    private enum SpaceShape
    {
        Square,
        Circle,
        Ring,
        Star4Point
    }

    [MenuItem("Tools/Create 2D Space & Planet Background")]
    public static void BuildSpacePlanetBackground()
    {
        GameObject root = new GameObject("SpacePlanetBackground_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create 2D Space & Planet Background");

        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        // 1. 깊은 우주 배경 (Sorting Order: -50 ~ -48)
        CreatePart(root.transform, "Space_DeepVoid", SpaceShape.Square,
            new Vector3(0f, 0f, 0f), 0f, new Vector3(28f, 16f, 1f), "#05070F", 255, -50);

        CreatePart(root.transform, "Space_NebulaGlowBlue", SpaceShape.Circle,
            new Vector3(-4.5f, 2.2f, 0f), 0f, new Vector3(11f, 7.5f, 1f), "#1E1B4B", 110, -49);

        CreatePart(root.transform, "Space_NebulaGlowPurple", SpaceShape.Circle,
            new Vector3(4.2f, -1.8f, 0f), 0f, new Vector3(10f, 6.5f, 1f), "#311042", 95, -49);

        // 2. 원거리 별빛 & 십자 반짝임 (Sorting Order: -45 ~ -44)
        Vector3[] tinyStarPositions = new Vector3[]
        {
            new Vector3(-8.5f, 4.2f, 0f), new Vector3(-6.2f, 1.5f, 0f), new Vector3(-3.8f, 5.1f, 0f),
            new Vector3(-1.2f, 3.6f, 0f), new Vector3(1.5f, 5.4f, 0f), new Vector3(4.8f, 4.1f, 0f),
            new Vector3(7.9f, 4.8f, 0f), new Vector3(9.1f, 1.9f, 0f), new Vector3(-9.2f, -1.4f, 0f),
            new Vector3(-5.4f, -3.8f, 0f), new Vector3(-2.1f, -4.5f, 0f), new Vector3(1.8f, -3.2f, 0f),
            new Vector3(6.4f, -4.4f, 0f), new Vector3(8.7f, -2.7f, 0f), new Vector3(0.3f, 0.8f, 0f)
        };

        for (int i = 0; i < tinyStarPositions.Length; i++)
        {
            float s = (i % 3 == 0) ? 0.09f : 0.055f;
            byte a = (byte)(150 + (i % 4) * 25);
            CreatePart(root.transform, $"Star_Dot_{i + 1:00}", SpaceShape.Circle,
                tinyStarPositions[i], 0f, new Vector3(s, s, 1f), "#E2E8F0", a, -45);
        }

        CreatePart(root.transform, "Star_Sparkle_01", SpaceShape.Star4Point,
            new Vector3(-7.1f, 3.4f, 0f), 0f, new Vector3(0.38f, 0.38f, 1f), "#FEF08A", 230, -44);

        CreatePart(root.transform, "Star_Sparkle_02", SpaceShape.Star4Point,
            new Vector3(6.8f, 3.1f, 0f), 15f, new Vector3(0.32f, 0.32f, 1f), "#BAE6FD", 220, -44);

        CreatePart(root.transform, "Star_Sparkle_03", SpaceShape.Star4Point,
            new Vector3(-2.8f, -2.9f, 0f), 0f, new Vector3(0.28f, 0.28f, 1f), "#FFFFFF", 210, -44);

        // 3. 메인 거대 행성 + 고리 (우측 상단, Sorting Order: -40 ~ -35)
        Transform mainPlanetGroup = new GameObject("MainPlanet_Group").transform;
        mainPlanetGroup.SetParent(root.transform, false);
        mainPlanetGroup.localPosition = new Vector3(4.6f, 1.35f, 0f);

        // 행성 대기권 외곽 글로우
        CreatePart(mainPlanetGroup, "MainPlanet_AtmosphereGlow", SpaceShape.Circle,
            Vector3.zero, 0f, new Vector3(4.55f, 4.55f, 1f), "#38BDF8", 45, -40);

        // 행성 본체
        CreatePart(mainPlanetGroup, "MainPlanet_Body", SpaceShape.Circle,
            Vector3.zero, 0f, new Vector3(4.1f, 4.1f, 1f), "#1D4ED8", 255, -39);

        // 행성 하이라이트 (빛 받는 좌상단)
        CreatePart(mainPlanetGroup, "MainPlanet_Highlight", SpaceShape.Circle,
            new Vector3(-0.35f, 0.35f, 0f), 0f, new Vector3(3.3f, 3.3f, 1f), "#3B82F6", 170, -38);

        // 행성 표면 줄무늬/구름대
        CreatePart(mainPlanetGroup, "MainPlanet_BandUpper", SpaceShape.Circle,
            new Vector3(-0.4f, 0.7f, 0f), 0f, new Vector3(2.2f, 0.45f, 1f), "#93C5FD", 90, -37);

        CreatePart(mainPlanetGroup, "MainPlanet_BandLower", SpaceShape.Circle,
            new Vector3(-0.1f, -0.45f, 0f), 0f, new Vector3(2.8f, 0.55f, 1f), "#1E3A8A", 130, -37);

        // 행성 밤 영역 그림자 (우하단)
        CreatePart(mainPlanetGroup, "MainPlanet_NightShadow", SpaceShape.Circle,
            new Vector3(0.55f, -0.55f, 0f), 0f, new Vector3(3.8f, 3.8f, 1f), "#090D16", 190, -36);

        // 행성 고리 (외곽 + 내곽)
        CreatePart(mainPlanetGroup, "MainPlanet_OuterRing", SpaceShape.Ring,
            Vector3.zero, -22f, new Vector3(7.6f, 2.05f, 1f), "#7DD3FC", 155, -35);

        CreatePart(mainPlanetGroup, "MainPlanet_InnerRing", SpaceShape.Ring,
            Vector3.zero, -22f, new Vector3(5.9f, 1.55f, 1f), "#E0F2FE", 190, -35);

        // 4. 서브 원거리 붉은 행성 & 위성 (좌측 하단, Sorting Order: -42 ~ -41)
        Transform subPlanetGroup = new GameObject("SubPlanet_Group").transform;
        subPlanetGroup.SetParent(root.transform, false);
        subPlanetGroup.localPosition = new Vector3(-5.8f, -1.7f, 0f);

        CreatePart(subPlanetGroup, "SubPlanet_Body", SpaceShape.Circle,
            Vector3.zero, 0f, new Vector3(1.65f, 1.65f, 1f), "#B45309", 255, -42);

        CreatePart(subPlanetGroup, "SubPlanet_Crater1", SpaceShape.Circle,
            new Vector3(-0.28f, 0.22f, 0f), 0f, new Vector3(0.38f, 0.38f, 1f), "#92400E", 200, -41);

        CreatePart(subPlanetGroup, "SubPlanet_Crater2", SpaceShape.Circle,
            new Vector3(0.15f, -0.32f, 0f), 0f, new Vector3(0.26f, 0.26f, 1f), "#78350F", 200, -41);

        CreatePart(subPlanetGroup, "SubPlanet_Shadow", SpaceShape.Circle,
            new Vector3(0.25f, -0.22f, 0f), 0f, new Vector3(1.5f, 1.5f, 1f), "#090D16", 175, -41);

        // 작은 위성(달)
        CreatePart(subPlanetGroup, "SubPlanet_Moon", SpaceShape.Circle,
            new Vector3(1.45f, 0.85f, 0f), 0f, new Vector3(0.38f, 0.38f, 1f), "#CBD5E1", 240, -41);

        Selection.activeGameObject = root;
        Debug.Log("[SpacePlanetBackgroundBuilder] 우주 및 행성 배경 2D 오브젝트 생성 완료!");
    }

    private static void CreatePart(Transform parent, string partName, SpaceShape shape, Vector3 localPos, float zRot, Vector3 localScale, string hexColor, byte alpha, int sortingOrder)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.Euler(0f, 0f, zRot);
        part.transform.localScale = localScale;

        SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSpaceSprite(shape);

        if (ColorUtility.TryParseHtmlString(hexColor, out Color color))
        {
            color.a = alpha / 255f;
            sr.color = color;
        }
        sr.sortingOrder = sortingOrder;
    }

    private static Sprite CreateSpaceSprite(SpaceShape shape)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];

        float center = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alphaMask = 0f;

                switch (shape)
                {
                    case SpaceShape.Square:
                        alphaMask = 1f;
                        break;

                    case SpaceShape.Circle:
                        alphaMask = dist <= 1f ? 1f : 0f;
                        break;

                    case SpaceShape.Ring:
                        // 도넛 형태의 행성 고리
                        if (dist >= 0.68f && dist <= 1.0f)
                        {
                            alphaMask = 1f;
                        }
                        break;

                    case SpaceShape.Star4Point:
                        // 4방향 반짝이는 별 모양
                        float ax = Mathf.Abs(dx);
                        float ay = Mathf.Abs(dy);
                        if (ax + ay <= 1f && (ax * ay <= 0.035f))
                        {
                            alphaMask = 1f;
                        }
                        break;
                }

                pixels[y * size + x] = alphaMask > 0f ? new Color(1f, 1f, 1f, alphaMask) : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
