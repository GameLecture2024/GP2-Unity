using UnityEngine;
using UnityEditor;

public class InfiniteSkyFlightSceneBuilderEditor : EditorWindow
{
    private static readonly string[] LayerNames = new string[]
    {
        "Far Background",
        "Background",
        "Midground",
        "Playfield",
        "Foreground"
    };

    private const float SegmentWidth = 36f;
    private const int SegmentCount = 3;

    [MenuItem("Tools/2D Sky Depth/Build Infinite Sky Flight Game Scene")]
    public static void BuildInfiniteSkyFlightScene()
    {
        EnsureSortingLayers(LayerNames);

        GameObject existingRoot = GameObject.Find("InfiniteSkyGame_Root");
        if (existingRoot != null)
        {
            Undo.DestroyObjectImmediate(existingRoot);
        }

        GameObject root = new GameObject("InfiniteSkyGame_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create Infinite Sky Flight Game Scene");

        ConfigureMainCamera();

        // 1. Playfield 영역 및 플레이어 먼저 생성 (배경 스크롤 속도 연동용)
        GameObject playfieldGroup = CreateGroup("04_Playfield", root.transform, 0f);
        SkyPlayerController2D player = CreateSkyPlayer(playfieldGroup.transform);

        // 2. 원경 (Far Background) - 고정된 하늘 베이스 + 아주 느리게 흐르는 별빛/성운 타일
        CreateFarBackgroundLayer(root.transform, player);

        // 3. 배경 (Background) - 느리게 무한 반복되는 원경 구름과 산봉우리 실루엣
        CreateBackgroundLayer(root.transform, player);

        // 4. 중경 (Midground) - 중간 속도로 무한 반복되는 입체 구름과 부유 바위
        CreateMidgroundLayer(root.transform, player);

        // 5. 전경 (Foreground) - 빠르게 스쳐 지나가는 근경 안개 구름
        CreateForegroundLayer(root.transform, player);

        Selection.activeGameObject = player.gameObject;
        Debug.Log("[InfiniteSkyFlightSceneBuilder] 무한 반복 5단계 하늘 비행 게임 씬 생성이 완료되었습니다. (조작: WASD / 방향키 + Shift/Space 부스트)");
    }

    private static void ConfigureMainCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }

        cam.orthographic = true;
        cam.orthographicSize = 5.4f;
        cam.transform.position = new Vector3(0f, 0f, -20f);
        cam.backgroundColor = new Color(0.08f, 0.16f, 0.34f, 1f);
    }

    private static SkyPlayerController2D CreateSkyPlayer(Transform parent)
    {
        GameObject playerRoot = new GameObject("SkyPlayer");
        playerRoot.tag = "Player";
        playerRoot.transform.SetParent(parent, false);
        playerRoot.transform.localPosition = new Vector3(-4.5f, 0f, 0f);

        Rigidbody2D rb = playerRoot.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        CapsuleCollider2D col = playerRoot.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Horizontal;
        col.size = new Vector2(1.8f, 0.55f);

        SkyPlayerController2D controller = playerRoot.AddComponent<SkyPlayerController2D>();
        controller.ConfigureBounds(new Vector2(-8.2f, -4.5f), new Vector2(8.2f, 4.5f));

        string layer = "Playfield";

        // 2D 기본 도형 조합으로 비행체 구성
        CreatePrimitive(playerRoot.transform, "Fuselage_Main", PrimitiveShape.Capsule,
            new Vector3(0f, 0f, 0f), new Vector3(0.48f, 1.85f, 1f), 90f,
            new Color(0.95f, 0.96f, 0.98f, 1f), layer, 10);

        CreatePrimitive(playerRoot.transform, "NoseCone", PrimitiveShape.Triangle,
            new Vector3(0.95f, 0f, 0f), new Vector3(0.45f, 0.65f, 1f), -90f,
            new Color(0.92f, 0.28f, 0.24f, 1f), layer, 11);

        CreatePrimitive(playerRoot.transform, "Cockpit_Canopy", PrimitiveShape.Capsule,
            new Vector3(0.22f, 0.18f, 0f), new Vector3(0.24f, 0.72f, 1f), 82f,
            new Color(0.20f, 0.75f, 0.95f, 0.95f), layer, 12);

        CreatePrimitive(playerRoot.transform, "Wing_Main", PrimitiveShape.Triangle,
            new Vector3(-0.12f, -0.08f, 0f), new Vector3(0.85f, 0.95f, 1f), -105f,
            new Color(0.78f, 0.83f, 0.90f, 1f), layer, 9);

        CreatePrimitive(playerRoot.transform, "Tail_Fin", PrimitiveShape.Triangle,
            new Vector3(-0.75f, 0.28f, 0f), new Vector3(0.45f, 0.55f, 1f), 15f,
            new Color(0.92f, 0.28f, 0.24f, 1f), layer, 9);

        CreatePrimitive(playerRoot.transform, "Engine_FlameOuter", PrimitiveShape.Diamond,
            new Vector3(-1.12f, 0f, 0f), new Vector3(0.55f, 0.26f, 1f), 0f,
            new Color(1.0f, 0.55f, 0.12f, 0.85f), layer, 8);

        CreatePrimitive(playerRoot.transform, "Engine_FlameCore", PrimitiveShape.Diamond,
            new Vector3(-1.02f, 0f, 0f), new Vector3(0.32f, 0.14f, 1f), 0f,
            new Color(1.0f, 0.95f, 0.65f, 1f), layer, 9);

        return controller;
    }

    private static void CreateFarBackgroundLayer(Transform parent, SkyPlayerController2D player)
    {
        GameObject group = CreateGroup("01_FarBackground", parent, 50f);
        string layer = "Far Background";

        // 고정된 하늘 배경판 및 태양
        GameObject staticSky = new GameObject("StaticSkyBackdrop");
        staticSky.transform.SetParent(group.transform, false);

        CreatePrimitive(staticSky.transform, "Sky_Base", PrimitiveShape.Square,
            new Vector3(0f, 0f, 0f), new Vector3(40f, 20f, 1f), 0f,
            new Color(0.09f, 0.20f, 0.42f, 1f), layer, 0);

        CreatePrimitive(staticSky.transform, "Sky_HorizonGlow", PrimitiveShape.Square,
            new Vector3(0f, -3.5f, 0f), new Vector3(40f, 8f, 1f), 0f,
            new Color(0.32f, 0.58f, 0.85f, 0.75f), layer, 1);

        CreatePrimitive(staticSky.transform, "Sun_OuterHalo", PrimitiveShape.Circle,
            new Vector3(6.2f, 3.2f, 0f), new Vector3(5.2f, 5.2f, 1f), 0f,
            new Color(1.0f, 0.92f, 0.65f, 0.22f), layer, 2);

        CreatePrimitive(staticSky.transform, "Sun_Core", PrimitiveShape.Circle,
            new Vector3(6.2f, 3.2f, 0f), new Vector3(2.1f, 2.1f, 1f), 0f,
            new Color(1.0f, 0.96f, 0.82f, 1f), layer, 3);

        // 아주 천천히 무한 반복되는 상층부 성운/별빛 타일
        GameObject loopRoot = new GameObject("FarLoopContainer");
        loopRoot.transform.SetParent(group.transform, false);
        SkyParallaxLooper2D looper = loopRoot.AddComponent<SkyParallaxLooper2D>();
        looper.Configure(0.45f, SegmentWidth, SegmentCount, player, 0.08f);

        for (int s = 0; s < SegmentCount; s++)
        {
            GameObject seg = new GameObject($"FarSegment_{s:00}");
            seg.transform.SetParent(loopRoot.transform, false);
            seg.transform.localPosition = new Vector3((s - 1) * SegmentWidth, 0f, 0f);

            for (int i = 0; i < 6; i++)
            {
                float x = -14f + i * 5.6f;
                float y = 2.2f + (i % 3) * 1.1f;
                CreatePrimitive(seg.transform, $"HighStar_{i + 1:00}", PrimitiveShape.Diamond,
                    new Vector3(x, y, 0f), new Vector3(0.16f, 0.16f, 1f), 0f,
                    new Color(0.95f, 0.98f, 1.0f, 0.55f), layer, 4);
            }
        }
    }

    private static void CreateBackgroundLayer(Transform parent, SkyPlayerController2D player)
    {
        GameObject group = CreateGroup("02_Background", parent, 30f);
        string layer = "Background";

        SkyParallaxLooper2D looper = group.AddComponent<SkyParallaxLooper2D>();
        looper.Configure(1.4f, SegmentWidth, SegmentCount, player, 0.25f);

        for (int s = 0; s < SegmentCount; s++)
        {
            GameObject seg = new GameObject($"BgSegment_{s:00}");
            seg.transform.SetParent(group.transform, false);
            seg.transform.localPosition = new Vector3((s - 1) * SegmentWidth, 0f, 0f);

            CreatePrimitive(seg.transform, "CloudSea_Base", PrimitiveShape.Square,
                new Vector3(0f, -5.2f, 0f), new Vector3(SegmentWidth, 3.2f, 1f), 0f,
                new Color(0.55f, 0.72f, 0.90f, 0.85f), layer, 0);

            CreateCloudCluster(seg.transform, "FarCloud_01", new Vector3(-12f, 2.8f, 0f), 0.75f,
                new Color(0.84f, 0.91f, 0.99f, 0.65f), layer, 2);

            CreateCloudCluster(seg.transform, "FarCloud_02", new Vector3(0f, 3.6f, 0f), 0.65f,
                new Color(0.84f, 0.91f, 0.99f, 0.60f), layer, 2);

            CreateCloudCluster(seg.transform, "FarCloud_03", new Vector3(11.5f, 2.1f, 0f), 0.80f,
                new Color(0.84f, 0.91f, 0.99f, 0.65f), layer, 2);
        }
    }

    private static void CreateMidgroundLayer(Transform parent, SkyPlayerController2D player)
    {
        GameObject group = CreateGroup("03_Midground", parent, 15f);
        string layer = "Midground";

        SkyParallaxLooper2D looper = group.AddComponent<SkyParallaxLooper2D>();
        looper.Configure(3.5f, SegmentWidth, SegmentCount, player, 0.55f);

        for (int s = 0; s < SegmentCount; s++)
        {
            GameObject seg = new GameObject($"MidSegment_{s:00}");
            seg.transform.SetParent(group.transform, false);
            seg.transform.localPosition = new Vector3((s - 1) * SegmentWidth, 0f, 0f);

            CreateCloudCluster(seg.transform, "MidCloud_01", new Vector3(-13f, -1.8f, 0f), 1.15f,
                new Color(0.95f, 0.97f, 1.0f, 0.92f), layer, 2);

            CreateCloudCluster(seg.transform, "MidCloud_02", new Vector3(-1.5f, 1.5f, 0f), 1.05f,
                new Color(0.95f, 0.97f, 1.0f, 0.92f), layer, 2);

            CreateCloudCluster(seg.transform, "MidCloud_03", new Vector3(10.5f, -2.4f, 0f), 1.25f,
                new Color(0.95f, 0.97f, 1.0f, 0.92f), layer, 2);

            // 부유섬 오브젝트
            CreatePrimitive(seg.transform, "FloatingRock_Body", PrimitiveShape.Triangle,
                new Vector3(4.5f, -1.2f, 0f), new Vector3(2.8f, 2.1f, 1f), 180f,
                new Color(0.26f, 0.36f, 0.46f, 1f), layer, 1);

            CreatePrimitive(seg.transform, "FloatingRock_Top", PrimitiveShape.Capsule,
                new Vector3(4.5f, -0.2f, 0f), new Vector3(3.0f, 0.45f, 1f), 90f,
                new Color(0.36f, 0.64f, 0.50f, 1f), layer, 2);
        }
    }

    private static void CreateForegroundLayer(Transform parent, SkyPlayerController2D player)
    {
        GameObject group = CreateGroup("05_Foreground", parent, -10f);
        string layer = "Foreground";

        SkyParallaxLooper2D looper = group.AddComponent<SkyParallaxLooper2D>();
        looper.Configure(7.5f, SegmentWidth, SegmentCount, player, 1.15f);

        for (int s = 0; s < SegmentCount; s++)
        {
            GameObject seg = new GameObject($"FgSegment_{s:00}");
            seg.transform.SetParent(group.transform, false);
            seg.transform.localPosition = new Vector3((s - 1) * SegmentWidth, 0f, 0f);

            CreateCloudCluster(seg.transform, "NearMistCloud_01", new Vector3(-10f, -4.1f, 0f), 1.75f,
                new Color(1.0f, 1.0f, 1.0f, 0.42f), layer, 2);

            CreateCloudCluster(seg.transform, "NearMistCloud_02", new Vector3(8f, 4.3f, 0f), 1.65f,
                new Color(1.0f, 1.0f, 1.0f, 0.38f), layer, 2);
        }
    }

    private static void EnsureSortingLayers(string[] layerNames)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]
        );
        SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");

        foreach (string layerName in layerNames)
        {
            bool exists = false;
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                SerializedProperty entry = sortingLayers.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("name").stringValue == layerName)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                int index = sortingLayers.arraySize;
                sortingLayers.InsertArrayElementAtIndex(index);
                SerializedProperty newLayer = sortingLayers.GetArrayElementAtIndex(index);
                newLayer.FindPropertyRelative("name").stringValue = layerName;
                newLayer.FindPropertyRelative("uniqueID").intValue = Mathf.Abs(layerName.GetHashCode());
            }
        }

        tagManager.ApplyModifiedProperties();
    }

    private static void CreateCloudCluster(Transform parent, string name, Vector3 position, float scale, Color color, string sortingLayer, int baseOrder)
    {
        GameObject cloudRoot = new GameObject(name);
        cloudRoot.transform.SetParent(parent, false);
        cloudRoot.transform.localPosition = position;
        cloudRoot.transform.localScale = Vector3.one * scale;

        CreatePrimitive(cloudRoot.transform, "Body_Base", PrimitiveShape.Capsule,
            new Vector3(0f, -0.25f, 0f), new Vector3(0.85f, 3.2f, 1f), 90f, color, sortingLayer, baseOrder);

        CreatePrimitive(cloudRoot.transform, "Puff_Center", PrimitiveShape.Circle,
            new Vector3(0f, 0.25f, 0f), new Vector3(1.55f, 1.55f, 1f), 0f, color, sortingLayer, baseOrder + 1);

        CreatePrimitive(cloudRoot.transform, "Puff_Left", PrimitiveShape.Circle,
            new Vector3(-0.9f, 0.05f, 0f), new Vector3(1.15f, 1.15f, 1f), 0f, color, sortingLayer, baseOrder + 1);

        CreatePrimitive(cloudRoot.transform, "Puff_Right", PrimitiveShape.Circle,
            new Vector3(0.95f, 0.0f, 0f), new Vector3(1.2f, 1.2f, 1f), 0f, color, sortingLayer, baseOrder + 1);
    }

    private static GameObject CreateGroup(string name, Transform parent, float zPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0f, zPos);
        return go;
    }

    private enum PrimitiveShape
    {
        Square,
        Circle,
        Triangle,
        Diamond,
        Capsule
    }

    private static GameObject CreatePrimitive(
        Transform parent,
        string name,
        PrimitiveShape shape,
        Vector3 localPos,
        Vector3 localScale,
        float zRotation,
        Color color,
        string sortingLayer,
        int orderInLayer)
    {
        string menuPath = shape switch
        {
            PrimitiveShape.Square => "GameObject/2D Object/Sprites/Square",
            PrimitiveShape.Circle => "GameObject/2D Object/Sprites/Circle",
            PrimitiveShape.Triangle => "GameObject/2D Object/Sprites/Triangle",
            PrimitiveShape.Diamond => "GameObject/2D Object/Sprites/Diamond",
            PrimitiveShape.Capsule => "GameObject/2D Object/Sprites/Capsule",
            _ => "GameObject/2D Object/Sprites/Square"
        };

        EditorApplication.ExecuteMenuItem(menuPath);
        GameObject go = Selection.activeGameObject;
        if (go == null)
        {
            go = new GameObject(name);
            go.AddComponent<SpriteRenderer>();
        }

        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
        go.transform.localScale = localScale;

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = color;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = orderInLayer;
        }

        return go;
    }
}
