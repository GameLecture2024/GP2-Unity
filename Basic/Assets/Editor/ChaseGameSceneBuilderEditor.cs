using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ChaseGameSceneBuilderEditor : EditorWindow
{
    private const string PrefabsFolderPath = "Assets/Prefabs";

    [MenuItem("Tools/Build Complete Chase Game Scene")]
    public static void BuildCompleteScene()
    {
        EnsurePrefabsFolderAndMonsters(out List<GameObject> monsterPrefabs);
        SetupCamera();
        SetupPlayer();
        SetupGoalPoint();
        SetupMonsterSpawner(monsterPrefabs);

        Debug.Log("[ChaseGameSceneBuilder] 플레이어, 카메라, 목표 지점, 몬스터 스포너(프리팹 4종 포함) 씬 배치가 완료되었습니다! Play 버튼을 눌러 테스트하세요.");
    }

    private static void EnsurePrefabsFolderAndMonsters(out List<GameObject> prefabs)
    {
        if (!AssetDatabase.IsValidFolder(PrefabsFolderPath))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        prefabs = new List<GameObject>();
        string[] existingGuids = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabsFolderPath });

        foreach (string guid in existingGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject loaded = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (loaded != null && loaded.GetComponent<MonsterChase2D>() != null)
            {
                prefabs.Add(loaded);
            }
        }

        if (prefabs.Count >= 4)
        {
            return;
        }

        Sprite circleSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Color[] monsterColors = new Color[]
        {
            new Color(0.95f, 0.25f, 0.25f),
            new Color(0.95f, 0.55f, 0.15f),
            new Color(0.75f, 0.20f, 0.85f),
            new Color(0.85f, 0.15f, 0.45f)
        };
        float[] monsterSpeeds = new float[] { 2.5f, 3.2f, 3.8f, 2.0f };

        for (int i = prefabs.Count; i < 4; i++)
        {
            string prefabName = $"Monster_Type0{i + 1}";
            string prefabPath = $"{PrefabsFolderPath}/{prefabName}.prefab";

            GameObject tempMonster = new GameObject(prefabName);
            SpriteRenderer sr = tempMonster.AddComponent<SpriteRenderer>();
            sr.sprite = circleSprite;
            sr.color = monsterColors[i % monsterColors.Length];
            tempMonster.transform.localScale = Vector3.one * 3.5f;

            CircleCollider2D col = tempMonster.AddComponent<CircleCollider2D>();
            col.radius = 0.12f;

            Rigidbody2D rb = tempMonster.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            MonsterChase2D chase = tempMonster.AddComponent<MonsterChase2D>();
            chase.MoveSpeed = monsterSpeeds[i % monsterSpeeds.Length];
            chase.DetectionRange = 15f;
            chase.StopDistance = 0.4f;

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(tempMonster, prefabPath);
            DestroyImmediate(tempMonster);

            if (savedPrefab != null)
            {
                prefabs.Add(savedPrefab);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void SetupCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }

        mainCam.orthographic = true;
        mainCam.orthographicSize = 7.5f;
        mainCam.backgroundColor = new Color(0.12f, 0.14f, 0.18f);
        mainCam.transform.position = new Vector3(0f, 0f, -10f);
    }

    private static void SetupPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = GameObject.Find("Player");
        }
        if (player == null)
        {
            player = new GameObject("Player");
        }

        player.tag = "Player";
        player.transform.position = Vector3.zero;
        player.transform.localScale = Vector3.one * 3.5f;

        SpriteRenderer sr = GetOrAddComponent<SpriteRenderer>(player);
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        sr.color = new Color(0.2f, 0.7f, 1.0f);

        BoxCollider2D col = GetOrAddComponent<BoxCollider2D>(player);
        col.size = new Vector2(0.22f, 0.22f);

        Rigidbody2D rb = GetOrAddComponent<Rigidbody2D>(player);
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        GetOrAddComponent<PlayerMovement2D>(player);
    }

    private static void SetupGoalPoint()
    {
        GameObject goal = GameObject.Find("GoalPoint");
        if (goal == null)
        {
            goal = new GameObject("GoalPoint");
        }

        goal.transform.localScale = Vector3.one * 4.5f;

        SpriteRenderer sr = GetOrAddComponent<SpriteRenderer>(goal);
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        sr.color = new Color(0.2f, 0.95f, 0.35f);

        CircleCollider2D col = GetOrAddComponent<CircleCollider2D>(goal);
        col.isTrigger = true;
        col.radius = 0.14f;

        GetOrAddComponent<RandomGoalPoint2D>(goal);
    }

    private static void SetupMonsterSpawner(List<GameObject> prefabs)
    {
        GameObject spawner = GameObject.Find("MonsterSpawner");
        if (spawner == null)
        {
            spawner = new GameObject("MonsterSpawner");
        }

        spawner.transform.position = Vector3.zero;
        MonsterSpawner2D spawnerComp = GetOrAddComponent<MonsterSpawner2D>(spawner);

        SerializedObject so = new SerializedObject(spawnerComp);
        SerializedProperty prefabsProp = so.FindProperty("monsterPrefabs");
        if (prefabsProp != null && prefabsProp.isArray)
        {
            prefabsProp.arraySize = prefabs.Count;
            for (int i = 0; i < prefabs.Count; i++)
            {
                prefabsProp.GetArrayElementAtIndex(i).objectReferenceValue = prefabs[i];
            }
            so.ApplyModifiedProperties();
        }
    }

    private static T GetOrAddComponent<T>(GameObject target) where T : Component
    {
        T comp = target.GetComponent<T>();
        if (comp == null)
        {
            comp = target.AddComponent<T>();
        }
        return comp;
    }
}
