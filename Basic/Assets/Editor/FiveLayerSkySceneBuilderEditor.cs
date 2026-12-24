using UnityEngine;
using UnityEditor;

public class FiveLayerSkySceneBuilderEditor : EditorWindow
{
    private static readonly string[] LayerNames = new string[]
    {
        "Far Background",
        "Background",
        "Midground",
        "Playfield",
        "Foreground"
    };

    [MenuItem("Tools/2D Sky Depth/Build 5-Layer Parallax Sky Scene")]
    public static void BuildFiveLayerSkyScene()
    {
        EnsureSortingLayers(LayerNames);

        GameObject existingRoot = GameObject.Find("SkyScene_5Layers_Root");
        if (existingRoot != null)
        {
            Undo.DestroyObjectImmediate(existingRoot);
        }

        GameObject root = new GameObject("SkyScene_5Layers_Root");
        Undo.RegisterCreatedObjectUndo(root, "Create 5-Layer Parallax Sky Scene");

        Transform mainCam = Camera.main != null ? Camera.main.transform : null;

        CreateFarBackground(root.transform, mainCam);
        CreateBackground(root.transform, mainCam);
        CreateMidground(root.transform, mainCam);
        CreatePlayfield(root.transform, mainCam);
        CreateForeground(root.transform, mainCam);

        Selection.activeGameObject = root;
        Debug.Log("[FiveLayerSkySceneBuilder] 5단계 거리별 패럴랙스 하늘 및 배경 씬 생성이 완료되었습니다.");
    }

    private static void AttachParallax(GameObject target, Vector2 factor, bool infiniteLoop, float loopWidth, Transform cam)
    {
        ParallaxLayer2D parallax = target.GetComponent<ParallaxLayer2D>();
        if (parallax == null)
        {
            parallax = Undo.AddComponent<ParallaxLayer2D>(target);
        }
        parallax.Configure(factor, infiniteLoop, loopWidth, cam);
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

    private static void CreateFarBackground(Transform parent, Transform cam)
    {
        // 원경: 카메라와 거의 동일하게 따라다니며(0.95) 아주 미세한 깊이감만 부여
        GameObject group = CreateGroup("01_FarBackground", parent, 50f);
        AttachParallax(group, new Vector2(0.95f, 0.90f), false, 45f, cam);
        string layer = "Far Background";

        CreatePrimitive(group.transform, "Sky_Base", PrimitiveShape.Square,
            new Vector3(0f, 0f, 0f), new Vector3(60f, 35f, 1f), 0f,
            new Color(0.08f, 0.16f, 0.34f, 1f), layer, 0);

        CreatePrimitive(group.transform, "Sky_HorizonGlow", PrimitiveShape.Square,
            new Vector3(0f, -6f, 0f), new Vector3(60f, 12f, 1f), 0f,
            new Color(0.24f, 0.44f, 0.68f, 0.75f), layer, 1);

        CreatePrimitive(group.transform, "Sun_OuterHalo", PrimitiveShape.Circle,
            new Vector3(8.5f, 4.8f, 0f), new Vector3(6.5f, 6.5f, 1f), 0f,
            new Color(1.0f, 0.92f, 0.65f, 0.25f), layer, 2);

        CreatePrimitive(group.transform, "Sun_Core", PrimitiveShape.Circle,
            new Vector3(8.5f, 4.8f, 0f), new Vector3(2.8f, 2.8f, 1f), 0f,
            new Color(1.0f, 0.96f, 0.80f, 1f), layer, 3);

        Vector2[] starPositions = new Vector2[]
        {
            new Vector2(-13f, 7.5f), new Vector2(-9f, 8.2f), new Vector2(-4f, 6.8f),
            new Vector2(1f, 8.5f), new Vector2(4.5f, 7.2f), new Vector2(13.5f, 8.0f),
            new Vector2(-11f, 5.2f), new Vector2(-2f, 5.5f)
        };

        for (int i = 0; i < starPositions.Length; i++)
        {
            CreatePrimitive(group.transform, $"DistantStar_{i + 1:00}", PrimitiveShape.Diamond,
                new Vector3(starPositions[i].x, starPositions[i].y, 0f),
                new Vector3(0.18f, 0.18f, 1f), 0f,
                new Color(0.95f, 0.97f, 1.0f, 0.65f), layer, 4);
        }
    }

    private static void CreateBackground(Transform parent, Transform cam)
    {
        // 배경: 멀리 있는 산맥과 높은 구름 (0.72)
        GameObject group = CreateGroup("02_Background", parent, 30f);
        AttachParallax(group, new Vector2(0.72f, 0.55f), false, 45f, cam);
        string layer = "Background";

        CreatePrimitive(group.transform, "FarMountain_Left", PrimitiveShape.Triangle,
            new Vector3(-11f, -4.5f, 0f), new Vector3(16f, 9f, 1f), 0f,
            new Color(0.28f, 0.42f, 0.62f, 1f), layer, 0);

        CreatePrimitive(group.transform, "FarMountain_Center", PrimitiveShape.Triangle,
            new Vector3(0.5f, -4.0f, 0f), new Vector3(20f, 11f, 1f), 0f,
            new Color(0.24f, 0.38f, 0.58f, 1f), layer, 1);

        CreatePrimitive(group.transform, "FarMountain_Right", PrimitiveShape.Triangle,
            new Vector3(11.5f, -4.8f, 0f), new Vector3(15f, 8.5f, 1f), 0f,
            new Color(0.26f, 0.40f, 0.60f, 1f), layer, 0);

        CreateCloudCluster(group.transform, "HighCloud_Left", new Vector3(-7.5f, 4.2f, 0f), 0.7f,
            new Color(0.82f, 0.89f, 0.98f, 0.7f), layer, 5);

        CreateCloudCluster(group.transform, "HighCloud_Right", new Vector3(4.5f, 5.6f, 0f), 0.6f,
            new Color(0.82f, 0.89f, 0.98f, 0.65f), layer, 6);
    }

    private static void CreateMidground(Transform parent, Transform cam)
    {
        // 중경: 언덕, 중간 구름, 부유섬 (0.40)
        GameObject group = CreateGroup("03_Midground", parent, 15f);
        AttachParallax(group, new Vector2(0.40f, 0.25f), false, 45f, cam);
        string layer = "Midground";

        CreatePrimitive(group.transform, "MidHill_Left", PrimitiveShape.Circle,
            new Vector3(-9f, -8.5f, 0f), new Vector3(18f, 10f, 1f), 0f,
            new Color(0.20f, 0.46f, 0.52f, 1f), layer, 0);

        CreatePrimitive(group.transform, "MidHill_Right", PrimitiveShape.Circle,
            new Vector3(8.5f, -8.8f, 0f), new Vector3(20f, 9.5f, 1f), 0f,
            new Color(0.18f, 0.42f, 0.48f, 1f), layer, 1);

        CreateCloudCluster(group.transform, "MidCloud_Left", new Vector3(-5.0f, 2.0f, 0f), 1.0f,
            new Color(0.95f, 0.97f, 1.0f, 0.92f), layer, 4);

        CreateCloudCluster(group.transform, "MidCloud_Right", new Vector3(6.8f, 1.4f, 0f), 1.15f,
            new Color(0.95f, 0.97f, 1.0f, 0.92f), layer, 5);

        CreatePrimitive(group.transform, "FloatingIsland_Base", PrimitiveShape.Triangle,
            new Vector3(-11.5f, -0.8f, 0f), new Vector3(3.2f, 2.4f, 1f), 180f,
            new Color(0.25f, 0.36f, 0.44f, 1f), layer, 2);

        CreatePrimitive(group.transform, "FloatingIsland_Top", PrimitiveShape.Capsule,
            new Vector3(-11.5f, 0.35f, 0f), new Vector3(3.4f, 0.55f, 1f), 90f,
            new Color(0.32f, 0.58f, 0.48f, 1f), layer, 3);
    }

    private static void CreatePlayfield(Transform parent, Transform cam)
    {
        // 주경/플레이 영역: 월드 좌표 기준 1:1 이동 (패럴랙스 오프셋 0.0)
        GameObject group = CreateGroup("04_Playfield", parent, 0f);
        AttachParallax(group, Vector2.zero, false, 45f, cam);
        string layer = "Playfield";

        CreatePrimitive(group.transform, "MainGround_Base", PrimitiveShape.Square,
            new Vector3(0f, -6.5f, 0f), new Vector3(45f, 4.5f, 1f), 0f,
            new Color(0.14f, 0.28f, 0.24f, 1f), layer, 0);

        CreatePrimitive(group.transform, "MainGround_TopGrass", PrimitiveShape.Square,
            new Vector3(0f, -4.15f, 0f), new Vector3(45f, 0.35f, 1f), 0f,
            new Color(0.28f, 0.68f, 0.36f, 1f), layer, 1);

        CreatePrimitive(group.transform, "Platform_Left", PrimitiveShape.Capsule,
            new Vector3(-4.5f, -1.6f, 0f), new Vector3(0.65f, 4.2f, 1f), 90f,
            new Color(0.34f, 0.62f, 0.38f, 1f), layer, 2);

        CreatePrimitive(group.transform, "Platform_Right", PrimitiveShape.Capsule,
            new Vector3(4.5f, -0.4f, 0f), new Vector3(0.65f, 4.2f, 1f), 90f,
            new Color(0.34f, 0.62f, 0.38f, 1f), layer, 2);

        CreatePrimitive(group.transform, "Player_ReferenceMarker", PrimitiveShape.Square,
            new Vector3(0f, -3.4f, 0f), new Vector3(1.0f, 1.0f, 1f), 0f,
            new Color(0.98f, 0.45f, 0.22f, 1f), layer, 5);
    }

    private static void CreateForeground(Transform parent, Transform cam)
    {
        // 전경: 카메라보다 빠르게 지나가는 가까운 실루엣과 안개 구름 (-0.25)
        GameObject group = CreateGroup("05_Foreground", parent, -10f);
        AttachParallax(group, new Vector2(-0.25f, -0.12f), false, 45f, cam);
        string layer = "Foreground";

        CreateCloudCluster(group.transform, "NearCloud_Left", new Vector3(-11.5f, 4.5f, 0f), 1.65f,
            new Color(1.0f, 1.0f, 1.0f, 0.55f), layer, 2);

        CreateCloudCluster(group.transform, "NearCloud_Right", new Vector3(12.0f, 3.8f, 0f), 1.75f,
            new Color(1.0f, 1.0f, 1.0f, 0.50f), layer, 3);

        CreatePrimitive(group.transform, "Foreground_BushLeft", PrimitiveShape.Circle,
            new Vector3(-13.5f, -5.2f, 0f), new Vector3(6.5f, 4.5f, 1f), 0f,
            new Color(0.06f, 0.14f, 0.12f, 0.95f), layer, 4);

        CreatePrimitive(group.transform, "Foreground_BushRight", PrimitiveShape.Circle,
            new Vector3(13.8f, -5.0f, 0f), new Vector3(7.0f, 4.8f, 1f), 0f,
            new Color(0.06f, 0.14f, 0.12f, 0.95f), layer, 5);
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
