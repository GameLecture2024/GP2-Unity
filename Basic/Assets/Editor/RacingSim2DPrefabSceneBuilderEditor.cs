#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class RacingSim2DPrefabSceneBuilderEditor
{
    private const string DataFolder = "Assets/RacingCarData";
    private const string PrefabFolder = "Assets/Prefabs/RacingCars";
    private const string SpriteFolder = "Assets/RacingSprites";

    [MenuItem("Tools/Racing Sim 2D/1. Create ScriptableObjects & Car Prefabs (Player + AI)")]
    public static void CreateDataAndPrefabs()
    {
        EnsureFolder("Assets", "RacingCarData");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets/Prefabs", "RacingCars");
        EnsureFolder("Assets", "RacingSprites");

        Sprite squareSprite = GetOrCreateSquareSprite($"{SpriteFolder}/SquareSprite.asset");
        Sprite circleSprite = GetOrCreateCircleSprite($"{SpriteFolder}/CircleSprite.asset");

        // 0번: 플레이어 차량 데이터, 1~3번: AI 차량 데이터
        string[] names = { "Player Racer (You)", "AI Red Striker", "AI Cyan Drifter", "AI Green Dash" };
        Color[] carColors = { Color.yellow, Color.red, Color.cyan, Color.green };
        float[] startOffsets = { 0f, 1.0f, 2.2f, 0.5f };
        float[] accelerations = { 7.5f, 5.5f, 5.0f, 6.5f };
        float[] maxSpeeds = { 14.5f, 13f, 11.5f, 15f };
        float[] turnSpeeds = { 140f, 95f, 125f, 75f };
        float[] fuels = { 120f, 100f, 130f, 90f };
        float[] drifts = { 0.75f, 0.6f, 0.9f, 0.35f };

        for (int i = 0; i < 4; i++)
        {
            string soPath = $"{DataFolder}/CarData_{i}.asset";
            RacingCarDataSO so = AssetDatabase.LoadAssetAtPath<RacingCarDataSO>(soPath);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<RacingCarDataSO>();
                AssetDatabase.CreateAsset(so, soPath);
            }

            so.carName = names[i];
            so.carColor = carColors[i];
            so.startOffset = startOffsets[i];
            so.acceleration = accelerations[i];
            so.maxSpeed = maxSpeeds[i];
            so.turnSpeed = turnSpeeds[i];
            so.fuelGauge = fuels[i];
            so.fuelConsumptionRate = 5.5f;
            so.driftAbility = drifts[i];
            EditorUtility.SetDirty(so);

            bool isPlayer = (i == 0);
            string prefabName = isPlayer ? "PlayerRacingCarPrefab.prefab" : $"AIRacingCarPrefab_{i}.prefab";

            GameObject tempCar = new GameObject(isPlayer ? "PlayerRacingCar" : $"AIRacingCar_{i}");
            tempCar.transform.localScale = new Vector3(0.9f, 1.6f, 1f);

            SpriteRenderer bodySr = tempCar.AddComponent<SpriteRenderer>();
            bodySr.sprite = squareSprite;
            bodySr.color = carColors[i];
            bodySr.sortingOrder = isPlayer ? 3 : 1;

            GameObject noseObj = new GameObject("Nose_Circle");
            noseObj.transform.SetParent(tempCar.transform);
            noseObj.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            noseObj.transform.localScale = new Vector3(0.5f, 0.3f, 1f);

            SpriteRenderer noseSr = noseObj.AddComponent<SpriteRenderer>();
            noseSr.sprite = circleSprite;
            noseSr.color = isPlayer ? Color.black : Color.white;
            noseSr.sortingOrder = isPlayer ? 4 : 2;

            if (isPlayer)
            {
                PlayerRacingCar2D playerSim = tempCar.AddComponent<PlayerRacingCar2D>();
                playerSim.carData = so;
                playerSim.finishDistance = 40f;
            }
            else
            {
                RacingCarSim2D aiSim = tempCar.AddComponent<RacingCarSim2D>();
                aiSim.carData = so;
                aiSim.finishDistance = 40f;
            }

            string prefabPath = $"{PrefabFolder}/{prefabName}";
            PrefabUtility.SaveAsPrefabAsset(tempCar, prefabPath);
            Object.DestroyImmediate(tempCar);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("플레이어 + AI ScriptableObject 및 프리팹 생성 완료!");
    }

    [MenuItem("Tools/Racing Sim 2D/2. Build Player vs AI Race Scene")]
    public static void BuildRaceSceneFromPrefabs()
    {
        string playerPrefabPath = $"{PrefabFolder}/PlayerRacingCarPrefab.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath) == null)
        {
            CreateDataAndPrefabs();
        }

        Sprite squareSprite = GetOrCreateSquareSprite($"{SpriteFolder}/SquareSprite.asset");

        GameObject track = new GameObject("TrackBackground_Square");
        SpriteRenderer trackSr = track.AddComponent<SpriteRenderer>();
        trackSr.sprite = squareSprite;
        trackSr.color = new Color(0.2f, 0.2f, 0.22f);
        trackSr.sortingOrder = -2;
        track.transform.position = new Vector3(0f, 20f, 0f);
        track.transform.localScale = new Vector3(18f, 50f, 1f);

        GameObject startLine = new GameObject("StartLine_Square");
        SpriteRenderer startSr = startLine.AddComponent<SpriteRenderer>();
        startSr.sprite = squareSprite;
        startSr.color = Color.white;
        startSr.sortingOrder = -1;
        startLine.transform.position = new Vector3(0f, 0f, 0f);
        startLine.transform.localScale = new Vector3(16f, 0.3f, 1f);

        GameObject finishLine = new GameObject("FinishLine_Square");
        SpriteRenderer finishSr = finishLine.AddComponent<SpriteRenderer>();
        finishSr.sprite = squareSprite;
        finishSr.color = new Color(1f, 0.85f, 0.1f);
        finishSr.sortingOrder = -1;
        finishLine.transform.position = new Vector3(0f, 40f, 0f);
        finishLine.transform.localScale = new Vector3(16f, 0.5f, 1f);

        string[] prefabPaths =
        {
            $"{PrefabFolder}/PlayerRacingCarPrefab.prefab",
            $"{PrefabFolder}/AIRacingCarPrefab_1.prefab",
            $"{PrefabFolder}/AIRacingCarPrefab_2.prefab",
            $"{PrefabFolder}/AIRacingCarPrefab_3.prefab"
        };

        for (int i = 0; i < prefabPaths.Length; i++)
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);
            if (prefabAsset == null) continue;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);
            float xPos = (i - 1.5f) * 3.0f;
            instance.transform.position = new Vector3(xPos, 0f, 0f);
        }

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.orthographic = true;
            mainCam.orthographicSize = 24f;
            mainCam.transform.position = new Vector3(0f, 20f, -10f);
            mainCam.transform.rotation = Quaternion.identity;
        }

        Debug.Log("플레이어 vs AI 레이싱 씬 구성 완료! Play 후 WASD(또는 방향키) + Shift/Space로 주행하세요.");
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static Sprite GetOrCreateSquareSprite(string assetPath)
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (existing != null) return existing;

        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();

        string texPath = assetPath.Replace(".asset", "_Tex.asset");
        AssetDatabase.CreateAsset(tex, texPath);

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        AssetDatabase.CreateAsset(sprite, assetPath);
        return sprite;
    }

    private static Sprite GetOrCreateCircleSprite(string assetPath)
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (existing != null) return existing;

        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        float r = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - r + 0.5f;
                float dy = y - r + 0.5f;
                tex.SetPixel(x, y, (dx * dx + dy * dy <= r * r) ? Color.white : Color.clear);
            }
        }
        tex.Apply();

        string texPath = assetPath.Replace(".asset", "_Tex.asset");
        AssetDatabase.CreateAsset(tex, texPath);

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        AssetDatabase.CreateAsset(sprite, assetPath);
        return sprite;
    }
}
#endif
