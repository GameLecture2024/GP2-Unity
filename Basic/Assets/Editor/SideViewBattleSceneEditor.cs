using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;

public class SideViewBattleSceneEditor : EditorWindow
{
    private const string SaveFolderPath = "Assets/SideViewBattleSetup";
    private const string MatFolderPath = SaveFolderPath + "/Materials";

    [MenuItem("Tools/Player Setup/Build SideView Battle Scene (10-Primitive Swordsman)")]
    public static void BuildFullSideViewScene()
    {
        EnsureFolderExists(SaveFolderPath);
        EnsureFolderExists(MatFolderPath);

        // 1. Position 변경 없이 Scale & Rotation만으로 동작하는 6개 애니메이션 클립 생성
        AnimationClip idleClip = CreateIdleClip();
        AnimationClip walkClip = CreateWalkClip();
        AnimationClip attackClip = CreateAttackClip();
        AnimationClip hitClip = CreateHitClip();
        AnimationClip deathClip = CreateDeathClip();
        AnimationClip guardClip = CreateGuardClip();

        // 2. Animator Controller 생성
        string controllerPath = $"{SaveFolderPath}/PlayerSideViewController.controller";
        if (File.Exists(controllerPath)) AssetDatabase.DeleteAsset(controllerPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        AddState(sm, "Idle", idleClip, new Vector3(300, 0, 0), true);
        AddState(sm, "Walk", walkClip, new Vector3(300, 60, 0), false);
        AddState(sm, "Attack", attackClip, new Vector3(300, 120, 0), false);
        AddState(sm, "Hit", hitClip, new Vector3(300, 180, 0), false);
        AddState(sm, "Death", deathClip, new Vector3(300, 240, 0), false);
        AddState(sm, "Guard", guardClip, new Vector3(300, 300, 0), false);

        // 머티리얼 생성 (URP 및 Built-in 호환)
        Material bodyMat = CreateColorMaterial("Mat_PlayerBody", new Color(0.2f, 0.55f, 0.95f));
        Material skinMat = CreateColorMaterial("Mat_PlayerSkin", new Color(0.96f, 0.8f, 0.68f));
        Material visorMat = CreateColorMaterial("Mat_PlayerVisor", new Color(0.12f, 0.16f, 0.24f));
        Material limbMat = CreateColorMaterial("Mat_PlayerLimb", new Color(0.18f, 0.25f, 0.38f));
        Material bladeMat = CreateColorMaterial("Mat_SwordBlade", new Color(0.88f, 0.92f, 0.98f));
        Material hiltMat = CreateColorMaterial("Mat_SwordHilt", new Color(0.85f, 0.65f, 0.15f));
        Material groundMat = CreateColorMaterial("Mat_Ground", new Color(0.25f, 0.34f, 0.28f));
        Material monsterMat = CreateColorMaterial("Mat_Monster", new Color(0.88f, 0.22f, 0.22f));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 3. 바닥(Ground) 생성
        GameObject oldGround = GameObject.Find("Ground");
        if (oldGround != null) DestroyImmediate(oldGround);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        DestroyImmediate(ground.GetComponent<Collider>()); // 3D 콜라이더 제거 후 2D 콜라이더 부착
        ground.transform.position = new Vector3(0f, -2.5f, 0f);
        ground.transform.localScale = new Vector3(24f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;
        ground.AddComponent<BoxCollider2D>();

        // 4. 플레이어 생성 (Root: 물리/이동 전용, Visual: Animator 및 기본 도형 10개 조립)
        GameObject oldPlayer = GameObject.Find("Player");
        if (oldPlayer != null) DestroyImmediate(oldPlayer);

        GameObject playerRoot = new GameObject("Player");
        playerRoot.tag = "Player";
        playerRoot.transform.position = new Vector3(-4f, -1.1f, 0f);

        Rigidbody2D playerRb = playerRoot.AddComponent<Rigidbody2D>();
        playerRb.bodyType = RigidbodyType2D.Dynamic;
        playerRb.gravityScale = 3f;
        playerRb.freezeRotation = true;

        BoxCollider2D playerCol = playerRoot.AddComponent<BoxCollider2D>();
        playerCol.size = new Vector2(0.9f, 1.8f);
        playerCol.offset = new Vector2(0f, 0f);

        // Animator가 제어하는 자식 Visual (Position 애니메이션 없음)
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(playerRoot.transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one;

        // === 유니티 기본 도형(Primitive) 10개 조립 ===
        // [1] 몸통 (Capsule)
        CreatePrimitivePart("01_Torso", PrimitiveType.Capsule, visual.transform,
            new Vector3(0f, 0.05f, 0f), Vector3.zero, new Vector3(0.55f, 0.48f, 0.45f), bodyMat);

        // [2] 머리 (Sphere)
        CreatePrimitivePart("02_Head", PrimitiveType.Sphere, visual.transform,
            new Vector3(0f, 0.72f, 0f), Vector3.zero, new Vector3(0.48f, 0.48f, 0.48f), skinMat);

        // [3] 고글/바이저 (Cube) - 정면(오른쪽 +X) 시선 방향 표시
        CreatePrimitivePart("03_Visor", PrimitiveType.Cube, visual.transform,
            new Vector3(0.16f, 0.75f, 0f), Vector3.zero, new Vector3(0.24f, 0.12f, 0.36f), visorMat);

        // [4] 왼팔/뒷팔 (Capsule)
        CreatePrimitivePart("04_BackArm", PrimitiveType.Capsule, visual.transform,
            new Vector3(-0.08f, 0.12f, 0.28f), new Vector3(0f, 0f, 15f), new Vector3(0.18f, 0.28f, 0.18f), limbMat);

        // [5] 오른팔/검 잡는 팔 (Capsule)
        CreatePrimitivePart("05_SwordArm", PrimitiveType.Capsule, visual.transform,
            new Vector3(0.22f, 0.12f, -0.28f), new Vector3(0f, 0f, -45f), new Vector3(0.18f, 0.28f, 0.18f), limbMat);

        // [6] 왼쪽 다리 (Cylinder)
        CreatePrimitivePart("06_LeftLeg", PrimitiveType.Cylinder, visual.transform,
            new Vector3(-0.12f, -0.58f, 0.12f), Vector3.zero, new Vector3(0.2f, 0.32f, 0.2f), limbMat);

        // [7] 오른쪽 다리 (Cylinder)
        CreatePrimitivePart("07_RightLeg", PrimitiveType.Cylinder, visual.transform,
            new Vector3(0.12f, -0.58f, -0.12f), Vector3.zero, new Vector3(0.2f, 0.32f, 0.2f), limbMat);

        // [8] 검 손잡이/그립 (Cylinder)
        CreatePrimitivePart("08_SwordGrip", PrimitiveType.Cylinder, visual.transform,
            new Vector3(0.42f, 0.08f, -0.32f), new Vector3(0f, 0f, -35f), new Vector3(0.08f, 0.16f, 0.08f), hiltMat);

        // [9] 검 코등이/가드 (Cube)
        CreatePrimitivePart("09_SwordCrossguard", PrimitiveType.Cube, visual.transform,
            new Vector3(0.51f, 0.21f, -0.32f), new Vector3(0f, 0f, -35f), new Vector3(0.32f, 0.07f, 0.14f), hiltMat);

        // [10] 검날 (Cube)
        CreatePrimitivePart("10_SwordBlade", PrimitiveType.Cube, visual.transform,
            new Vector3(0.82f, 0.65f, -0.32f), new Vector3(0f, 0f, -35f), new Vector3(0.11f, 0.95f, 0.04f), bladeMat);

        Animator anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = controller;

        playerRoot.AddComponent<PlayerActionAnimator>();

        // 5. 몬스터 2마리 배치 (3D 기본 도형 + 2D 물리 충돌)
        CreateMonster("Monster_1", new Vector3(2.5f, -1.1f, 0f), monsterMat);
        CreateMonster("Monster_2", new Vector3(6.5f, -1.1f, 0f), monsterMat);

        // 6. 전투 HUD 매니저 배치
        GameObject hudObj = GameObject.Find("BattleHUD");
        if (hudObj == null) hudObj = new GameObject("BattleHUD");
        GetOrAdd<SideViewBattleHUD>(hudObj);

        // 7. 조명 및 메인 카메라 설정
        EnsureDirectionalLight();
        if (Camera.main != null)
        {
            Camera.main.transform.position = new Vector3(0f, 0.3f, -10f);
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = 5f;
        }

        Selection.activeGameObject = playerRoot;
        Debug.Log("[SideViewBattle] 기본 도형 10개로 조립된 검사 플레이어와 무포지션(Scale/Rotation) 애니메이션 전투 씬이 생성되었습니다!");
    }

    private static GameObject CreatePrimitivePart(string partName, PrimitiveType type, Transform parent,
        Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        // 부위별 불필요한 3D 콜라이더 제거 (부모 루트의 BoxCollider2D 하나로 충돌 통합)
        Collider col = part.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);

        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.Euler(localEuler);
        part.transform.localScale = localScale;

        Renderer r = part.GetComponent<Renderer>();
        if (r != null && mat != null) r.sharedMaterial = mat;

        return part;
    }

    private static Material CreateColorMaterial(string matName, Color color)
    {
        string path = $"{MatFolderPath}/{matName}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.color = color;
        return mat;
    }

    private static void EnsureDirectionalLight()
    {
        if (FindFirstObjectByType<Light>() == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light l = lightObj.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.2f;
            lightObj.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
        }
    }

    // Idle: 숨쉬기 느낌의 미세한 Y축 스케일 변화 (Position 키프레임 없음)
    private static AnimationClip CreateIdleClip()
    {
        AnimationClip clip = new AnimationClip { name = "Idle" };
        SetLoop(clip, true);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.5f, 1.02f), new Keyframe(1.0f, 1.0f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.5f, 0.96f), new Keyframe(1.0f, 1.0f) }
        );
        SetRotationZCurve(clip, new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(1.0f, 0f) });

        return SaveClipAsset(clip, "Idle");
    }

    // Walk: 좌우 기울기(Rotation Z)와 탄성 스케일 루프 (Position 키프레임 없음)
    private static AnimationClip CreateWalkClip()
    {
        AnimationClip clip = new AnimationClip { name = "Walk" };
        SetLoop(clip, true);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.15f, 0.96f), new Keyframe(0.3f, 1.0f), new Keyframe(0.45f, 0.96f), new Keyframe(0.6f, 1.0f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.15f, 1.05f), new Keyframe(0.3f, 1.0f), new Keyframe(0.45f, 1.05f), new Keyframe(0.6f, 1.0f) }
        );
        SetRotationZCurve(clip,
            new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(0.15f, -7f), new Keyframe(0.3f, 0f), new Keyframe(0.45f, 7f), new Keyframe(0.6f, 0f) }
        );

        return SaveClipAsset(clip, "Walk");
    }

    // Attack: 검을 뒤로 젖혔다가 전방으로 강하게 베어 내리는 회전(Rotation Z) 및 스케일 연출 (Position 키프레임 없음)
    private static AnimationClip CreateAttackClip()
    {
        AnimationClip clip = new AnimationClip { name = "Attack" };
        SetLoop(clip, false);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.08f, 0.9f), new Keyframe(0.18f, 1.22f), new Keyframe(0.4f, 1.0f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.08f, 1.08f), new Keyframe(0.18f, 0.9f), new Keyframe(0.4f, 1.0f) }
        );
        SetRotationZCurve(clip,
            new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(0.08f, 22f), new Keyframe(0.18f, -35f), new Keyframe(0.4f, 0f) }
        );

        return SaveClipAsset(clip, "Attack");
    }

    // Hit: 뒤로 젖혀지는 피격 리액션 (Position 키프레임 없음)
    private static AnimationClip CreateHitClip()
    {
        AnimationClip clip = new AnimationClip { name = "Hit" };
        SetLoop(clip, false);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.1f, 1.18f), new Keyframe(0.25f, 0.94f), new Keyframe(0.4f, 1.0f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.1f, 0.86f), new Keyframe(0.25f, 1.04f), new Keyframe(0.4f, 1.0f) }
        );
        SetRotationZCurve(clip,
            new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(0.1f, 24f), new Keyframe(0.25f, 12f), new Keyframe(0.4f, 0f) }
        );

        return SaveClipAsset(clip, "Hit");
    }

    // Death: 90도 쓰러지는 사망 연출 (Position 키프레임 없음)
    private static AnimationClip CreateDeathClip()
    {
        AnimationClip clip = new AnimationClip { name = "Death" };
        SetLoop(clip, false);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.35f, 1.05f), new Keyframe(0.5f, 1.0f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.35f, 0.92f), new Keyframe(0.5f, 0.92f) }
        );
        SetRotationZCurve(clip,
            new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(0.35f, 90f), new Keyframe(0.5f, 90f) }
        );

        return SaveClipAsset(clip, "Death");
    }

    // Guard: 자세를 낮추고 검으로 방어하는 자세 (Position 키프레임 없음)
    private static AnimationClip CreateGuardClip()
    {
        AnimationClip clip = new AnimationClip { name = "Guard" };
        SetLoop(clip, false);

        SetScaleCurves(clip,
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.08f, 1.15f), new Keyframe(0.28f, 1.1f) },
            new Keyframe[] { new Keyframe(0f, 1.0f), new Keyframe(0.08f, 0.84f), new Keyframe(0.28f, 0.88f) }
        );
        SetRotationZCurve(clip,
            new Keyframe[] { new Keyframe(0f, 0f), new Keyframe(0.08f, 12f), new Keyframe(0.28f, 8f) }
        );

        return SaveClipAsset(clip, "Guard");
    }

    private static void SetScaleCurves(AnimationClip clip, Keyframe[] xKeys, Keyframe[] yKeys)
    {
        Keyframe[] zKeys = new Keyframe[] { new Keyframe(0f, 1f), new Keyframe(xKeys[xKeys.Length - 1].time, 1f) };
        clip.SetCurve("", typeof(Transform), "localScale.x", new AnimationCurve(xKeys));
        clip.SetCurve("", typeof(Transform), "localScale.y", new AnimationCurve(yKeys));
        clip.SetCurve("", typeof(Transform), "localScale.z", new AnimationCurve(zKeys));
    }

    private static void SetRotationZCurve(AnimationClip clip, Keyframe[] zAngles)
    {
        Keyframe[] qx = new Keyframe[zAngles.Length];
        Keyframe[] qy = new Keyframe[zAngles.Length];
        Keyframe[] qz = new Keyframe[zAngles.Length];
        Keyframe[] qw = new Keyframe[zAngles.Length];

        for (int i = 0; i < zAngles.Length; i++)
        {
            Quaternion q = Quaternion.Euler(0f, 0f, zAngles[i].value);
            qx[i] = new Keyframe(zAngles[i].time, q.x);
            qy[i] = new Keyframe(zAngles[i].time, q.y);
            qz[i] = new Keyframe(zAngles[i].time, q.z);
            qw[i] = new Keyframe(zAngles[i].time, q.w);
        }

        clip.SetCurve("", typeof(Transform), "localRotation.x", new AnimationCurve(qx));
        clip.SetCurve("", typeof(Transform), "localRotation.y", new AnimationCurve(qy));
        clip.SetCurve("", typeof(Transform), "localRotation.z", new AnimationCurve(qz));
        clip.SetCurve("", typeof(Transform), "localRotation.w", new AnimationCurve(qw));
    }

    private static void SetLoop(AnimationClip clip, bool loop)
    {
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
    }

    private static AnimationClip SaveClipAsset(AnimationClip clip, string clipName)
    {
        string path = $"{SaveFolderPath}/{clipName}.anim";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static void AddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos, bool isDefault)
    {
        AnimatorState state = sm.AddState(name, pos);
        state.motion = clip;
        if (isDefault) sm.defaultState = state;
    }

    private static void CreateMonster(string name, Vector3 pos, Material mat)
    {
        GameObject old = GameObject.Find(name);
        if (old != null) DestroyImmediate(old);

        GameObject monster = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        monster.name = name;
        DestroyImmediate(monster.GetComponent<Collider>());
        monster.transform.position = pos;
        monster.transform.localScale = new Vector3(1.0f, 0.85f, 1.0f);
        monster.GetComponent<Renderer>().sharedMaterial = mat;

        Rigidbody2D rb = monster.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;
        rb.freezeRotation = true;

        BoxCollider2D col = monster.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.0f, 1.8f);

        monster.AddComponent<SideViewMonster>();
    }

    private static T GetOrAdd<T>(GameObject obj) where T : Component
    {
        T comp = obj.GetComponent<T>();
        return comp != null ? comp : obj.AddComponent<T>();
    }

    private static void EnsureFolderExists(string folderPath)
    {
        if (AssetDatabase.IsValidFolder(folderPath)) return;
        string[] parts = folderPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
