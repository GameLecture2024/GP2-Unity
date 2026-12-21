using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class ExtremeJumpTower30Builder
{
    [MenuItem("Tools/Platformer/Build 30-Step Extreme Tower Scene")]
    public static void BuildScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EnsureTag("Ground");
        PhysicsMaterial2D noFriction = EnsureNoFrictionMaterial();

        // 기존 오브젝트 정리
        DestroyIfExists("Player");
        DestroyIfExists("Level_Platforms");
        DestroyIfExists("Goal_Flag");

        // 1. Player 생성 및 컴포넌트 부착
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(-5f, -1.9f, 0f);
        player.transform.localScale = new Vector3(0.8f, 1.2f, 1f);

        SpriteRenderer playerSr = player.AddComponent<SpriteRenderer>();
        playerSr.sprite = GetSquareSprite();
        playerSr.color = new Color(0.306f, 0.800f, 0.639f, 1f); // #4ECCA3
        playerSr.sortingOrder = 10;

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
        rb.gravityScale = 2.5f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D playerCol = player.AddComponent<BoxCollider2D>();
        playerCol.sharedMaterial = noFriction;
        playerCol.isTrigger = false;

        System.Type controllerType = FindType("PlayerController2D");
        if (controllerType != null)
            player.AddComponent(controllerType);
        else
            Debug.LogWarning("PlayerController2D.cs 스크립트를 찾을 수 없습니다. 먼저 프로젝트에 스크립트를 추가해 주세요.");

        // 2. Main Camera를 Player의 자식으로 연결
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }
        mainCam.orthographic = true;
        mainCam.orthographicSize = 7f;
        mainCam.backgroundColor = new Color(0.137f, 0.161f, 0.192f, 1f); // #232931
        mainCam.transform.SetParent(player.transform, false);
        mainCam.transform.localPosition = new Vector3(0f, 1.5f, -10f);
        mainCam.transform.localRotation = Quaternion.identity;
        // 부모 Scale(0.8, 1.2, 1) 비대칭 왜곡 보정
        mainCam.transform.localScale = new Vector3(1f / 0.8f, 1f / 1.2f, 1f);

        // 3. Level_Platforms 및 30단계 발판 생성
        GameObject platformsRoot = new GameObject("Level_Platforms");
        platformsRoot.transform.position = Vector3.zero;

        Color groundColor = new Color(0.224f, 0.243f, 0.275f, 1f); // #393E46
        Color hardGroundColor = new Color(0.55f, 0.28f, 0.30f, 1f); // 상단 고난이도 구간 강조색
        Color goalGroundColor = new Color(0.32f, 0.36f, 0.42f, 1f);

        // 시작 발판 (윗면 Y = -2.5)
        CreatePlatform("Ground_Start", platformsRoot.transform,
            new Vector3(-5f, -3f, 0f), new Vector3(6f, 1f, 1f), groundColor, noFriction);

        // 극한 점프 높이 계산 기반 30단계 발판 (단차 dy = 2.15f)
        // 올라갈수록 발판 폭(Scale X)이 3.6 -> 1.1 로 점진적으로 감소
        int totalSteps = 30;
        float startTopY = -2.5f;
        float stepDy = 2.15f;
        float maxWidth = 3.6f;
        float minWidth = 1.1f;

        for (int i = 1; i <= totalSteps; i++)
        {
            float t = (float)(i - 1) / (totalSteps - 1);
            float width = Mathf.Round(Mathf.Lerp(maxWidth, minWidth, t) * 100f) / 100f;

            float topY = startTopY + (i * stepDy);
            float centerY = Mathf.Round((topY - 0.4f) * 100f) / 100f;
            float posX = (i % 2 == 1) ? 0.5f : -3.5f;
            string stepName = $"Ground_Step_{i:D2}";

            Color stepColor = Color.Lerp(groundColor, hardGroundColor, t * 0.65f);

            CreatePlatform(stepName, platformsRoot.transform,
                new Vector3(posX, centerY, 0f), new Vector3(width, 0.8f, 1f), stepColor, noFriction);
        }

        // 최고 높이 도착 발판 (31번째 도약 지점, 윗면 Y = 64.15)
        float goalTopY = Mathf.Round((startTopY + ((totalSteps + 1) * stepDy)) * 100f) / 100f;
        float goalCenterY = Mathf.Round((goalTopY - 0.5f) * 100f) / 100f;

        CreatePlatform("Ground_Goal", platformsRoot.transform,
            new Vector3(1.5f, goalCenterY, 0f), new Vector3(5f, 1f, 1f), goalGroundColor, noFriction);

        // 4. Goal_Flag 생성 (Ground_Goal 윗면 Y = 64.15 위)
        GameObject goalFlag = new GameObject("Goal_Flag");
        float flagCenterY = Mathf.Round((goalTopY + 0.75f) * 100f) / 100f;
        goalFlag.transform.position = new Vector3(2.5f, flagCenterY, 0f);
        goalFlag.transform.localScale = new Vector3(0.6f, 1.5f, 1f);

        SpriteRenderer flagSr = goalFlag.AddComponent<SpriteRenderer>();
        flagSr.sprite = GetSquareSprite();
        flagSr.color = new Color(1f, 0.827f, 0.412f, 1f); // #FFD369
        flagSr.sortingOrder = 5;

        BoxCollider2D flagCol = goalFlag.AddComponent<BoxCollider2D>();
        flagCol.isTrigger = true;

        System.Type flagType = FindType("GoalFlag");
        if (flagType != null)
            goalFlag.AddComponent(flagType);
        else
            Debug.LogWarning("GoalFlag.cs 스크립트를 찾을 수 없습니다. 먼저 프로젝트에 스크립트를 추가해 주세요.");

        Selection.activeGameObject = player;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"30단계 극한 점프 타워 씬 구성이 완료되었습니다! (최고 높이 Goal Y = {goalTopY})");
    }

    private static void CreatePlatform(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, PhysicsMaterial2D mat)
    {
        GameObject go = new GameObject(name);
        go.tag = "Ground";
        go.transform.SetParent(parent, false);
        go.transform.position = pos;
        go.transform.localScale = scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetSquareSprite();
        sr.color = color;
        sr.sortingOrder = 0;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.sharedMaterial = mat;
        col.isTrigger = false;
    }

    private static void EnsureTag(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
                return;
        }
        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }

    private static PhysicsMaterial2D EnsureNoFrictionMaterial()
    {
        string path = "Assets/NoFriction2D.physicsMaterial2D";
        PhysicsMaterial2D mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (mat == null)
        {
            mat = new PhysicsMaterial2D("NoFriction2D");
            mat.friction = 0f;
            mat.bounciness = 0f;
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
        }
        return mat;
    }

    private static Sprite GetSquareSprite()
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] cols = new Color[16];
        for (int i = 0; i < 16; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    private static System.Type FindType(string typeName)
    {
        foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(typeName);
            if (type != null) return type;
        }
        return null;
    }

    private static void DestroyIfExists(string objName)
    {
        GameObject existing = GameObject.Find(objName);
        if (existing != null)
            Object.DestroyImmediate(existing);
    }
}
