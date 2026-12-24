using UnityEngine;
using UnityEditor;

public class JetFighter2DBuilderEditor : EditorWindow
{
    private enum ShapeType
    {
        Square,
        Triangle,
        Circle,
        Capsule
    }

    [MenuItem("Tools/Create 2D Jet Fighter (20 Parts)")]
    public static void BuildJetFighter2D()
    {
        GameObject root = new GameObject("JetFighter_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create 2D Jet Fighter");

        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.mass = 1.5f;
        rb.linearDamping = 0.5f;
        rb.gravityScale = 1.0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.size = new Vector2(5.5f, 1.2f);
        col.offset = new Vector2(0.1f, 0f);

        // [A] 동체 및 기수 (7개)
        CreatePart(root.transform, "MainBody_Center", ShapeType.Square,
            new Vector3(0f, 0f, 0f), 0f, new Vector3(3.2f, 0.55f, 1f), "#5C6773", 255, 2);

        CreatePart(root.transform, "MainBody_UpperSpine", ShapeType.Square,
            new Vector3(-0.2f, 0.25f, 0f), -2f, new Vector3(2.4f, 0.2f, 1f), "#4A535E", 255, 1);

        CreatePart(root.transform, "NoseCone_Base", ShapeType.Square,
            new Vector3(1.9f, -0.05f, 0f), 0f, new Vector3(0.8f, 0.45f, 1f), "#5C6773", 255, 2);

        CreatePart(root.transform, "NoseCone_Tip", ShapeType.Triangle,
            new Vector3(2.8f, -0.08f, 0f), -90f, new Vector3(0.45f, 1.1f, 1f), "#333940", 255, 2);

        CreatePart(root.transform, "PitotTube", ShapeType.Square,
            new Vector3(3.45f, -0.08f, 0f), 0f, new Vector3(0.35f, 0.03f, 1f), "#D0D5DD", 255, 1);

        CreatePart(root.transform, "AirIntake_Duct", ShapeType.Square,
            new Vector3(0.6f, -0.32f, 0f), 0f, new Vector3(1.3f, 0.25f, 1f), "#3E464F", 255, 3);

        CreatePart(root.transform, "AirIntake_Hole", ShapeType.Triangle,
            new Vector3(1.32f, -0.32f, 0f), 90f, new Vector3(0.25f, 0.2f, 1f), "#14171A", 255, 4);

        // [B] 조종석 (3개)
        CreatePart(root.transform, "Cockpit_CanopyGlass", ShapeType.Capsule,
            new Vector3(1.1f, 0.32f, 0f), -82f, new Vector3(0.45f, 1.35f, 1f), "#38BDF8", 210, 3);

        CreatePart(root.transform, "Cockpit_Frame", ShapeType.Square,
            new Vector3(1.05f, 0.32f, 0f), 15f, new Vector3(0.06f, 0.42f, 1f), "#333940", 255, 4);

        CreatePart(root.transform, "Pilot_Helmet", ShapeType.Circle,
            new Vector3(1.15f, 0.3f, 0f), 0f, new Vector3(0.22f, 0.22f, 1f), "#F8FAFC", 255, 2);

        // [C] 주익 및 꼬리날개 (4개)
        CreatePart(root.transform, "MainWing_Swept", ShapeType.Triangle,
            new Vector3(-0.2f, -0.05f, 0f), -105f, new Vector3(0.4f, 1.8f, 1f), "#7D8894", 255, 5);

        CreatePart(root.transform, "WingTip_Rail", ShapeType.Square,
            new Vector3(-0.85f, -0.18f, 0f), 0f, new Vector3(0.9f, 0.06f, 1f), "#333940", 255, 6);

        CreatePart(root.transform, "TailFin_Vertical", ShapeType.Triangle,
            new Vector3(-1.45f, 0.65f, 0f), -25f, new Vector3(0.85f, 1.1f, 1f), "#4A535E", 255, 1);

        CreatePart(root.transform, "TailFin_Stripe", ShapeType.Square,
            new Vector3(-1.48f, 0.85f, 0f), -25f, new Vector3(0.45f, 0.12f, 1f), "#EF4444", 255, 2);

        // [D] 엔진 노즐 및 화염 (3개)
        CreatePart(root.transform, "Engine_Nozzle", ShapeType.Square,
            new Vector3(-1.85f, 0.0f, 0f), 0f, new Vector3(0.5f, 0.42f, 1f), "#262A30", 255, 1);

        CreatePart(root.transform, "Afterburner_OuterFlame", ShapeType.Triangle,
            new Vector3(-2.7f, 0.0f, 0f), 90f, new Vector3(0.38f, 1.3f, 1f), "#F97316", 220, 0);

        CreatePart(root.transform, "Afterburner_InnerCore", ShapeType.Triangle,
            new Vector3(-2.45f, 0.0f, 0f), 90f, new Vector3(0.2f, 0.8f, 1f), "#FEF08A", 255, 1);

        // [E] 무장 및 착륙장치 (3개)
        CreatePart(root.transform, "Missile_Body", ShapeType.Capsule,
            new Vector3(0.1f, -0.52f, 0f), 90f, new Vector3(0.12f, 1.1f, 1f), "#E2E8F0", 255, 4);

        CreatePart(root.transform, "Missile_Warhead", ShapeType.Triangle,
            new Vector3(0.68f, -0.52f, 0f), -90f, new Vector3(0.12f, 0.25f, 1f), "#DC2626", 255, 4);

        CreatePart(root.transform, "LandingGear_Wheel", ShapeType.Circle,
            new Vector3(1.55f, -0.35f, 0f), 0f, new Vector3(0.22f, 0.22f, 1f), "#1E293B", 255, 1);

        Selection.activeGameObject = root;
        Debug.Log("[JetFighter2DBuilder] 20개의 2D 스프라이트 부품으로 제트기 생성 완료!");
    }

    private static void CreatePart(Transform parent, string partName, ShapeType shape, Vector3 localPos, float zRot, Vector3 localScale, string hexColor, byte alpha, int sortingOrder)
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

    private static Sprite CreatePrimitiveSprite(ShapeType shape)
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

                switch (shape)
                {
                    case ShapeType.Square:
                        inside = true;
                        break;

                    case ShapeType.Triangle:
                        float halfWidth = 0.5f * (1f - v);
                        inside = Mathf.Abs(u - 0.5f) <= halfWidth;
                        break;

                    case ShapeType.Circle:
                        float dx = (x - center) / center;
                        float dy = (y - center) / center;
                        inside = (dx * dx + dy * dy) <= 1f;
                        break;

                    case ShapeType.Capsule:
                        // 가로 1 : 세로 2 비율 기준 캡슐 프로시저럴 생성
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
                        break;
                }

                pixels[y * size + x] = inside ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        Vector2 pivot = shape == ShapeType.Triangle ? new Vector2(0.5f, 0.333f) : new Vector2(0.5f, 0.5f);
        float ppu = shape == ShapeType.Capsule ? size * 0.5f : size;

        return Sprite.Create(tex, new Rect(0, 0, size, size), pivot, ppu);
    }
}
