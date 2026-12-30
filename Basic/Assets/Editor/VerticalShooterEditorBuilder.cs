using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;

public class VerticalShooterEditorBuilder : EditorWindow
{
    private const string VfxFolder = "Assets/Prefabs/VFX";
    private const string OutPrefabFolder = "Assets/Prefabs/VerticalShooter";
    private const string SpriteFolder = "Assets/GeneratedSprites";

    [MenuItem("Tools/2D Vertical Shooter/Build Scene, Prefabs & TMP UI (With Juice)")]
    public static void BuildCompleteVerticalShooter()
    {
        EnsureTag("Player");
        EnsureTag("PlayerBullet");
        EnsureTag("Enemy");
        EnsureTag("EnemyBullet");
        EnsureTag("Boss");

        EnsureFolder("Assets/Prefabs");
        EnsureFolder(OutPrefabFolder);
        EnsureFolder(SpriteFolder);

        Material litMat = FindSpriteLitMaterial();
        Sprite squareSprite = EnsureSquareSprite();
        Sprite circleSprite = EnsureCircleSprite();

        GameObject vfxPlayerHit = LoadVfx("VFX_PlayerHit");
        GameObject vfxEnemyHit = LoadVfx("VFX_EnemyHit");
        GameObject vfxEnemyDestroy = LoadVfx("VFX_EnemyDestroy");
        GameObject vfxMeleeSlash = LoadVfx("VFX_MeleeSlash");
        GameObject vfxAoE = LoadVfx("VFX_AoEExplosion");
        GameObject vfxBuff = LoadVfx("VFX_BuffAura");

        GameObject playerBulletPrefab = BuildBulletPrefab(
            "PlayerBullet", "PlayerBullet", circleSprite, litMat,
            new Color(0.35f, 0.9f, 1f, 1f), new Vector3(0.22f, 0.45f, 1f),
            15f, 12, false, vfxEnemyHit
        );

        GameObject enemyBulletPrefab = BuildBulletPrefab(
            "EnemyBullet", "EnemyBullet", circleSprite, litMat,
            new Color(1f, 0.35f, 0.45f, 1f), new Vector3(0.26f, 0.26f, 1f),
            6.5f, 1, true, vfxPlayerHit
        );

        GameObject enemyPrefab = BuildEnemyPrefab(
            "Enemy_Normal", squareSprite, litMat,
            enemyBulletPrefab, vfxEnemyHit, vfxEnemyDestroy
        );

        GameObject bossPrefab = BuildBossPrefab(
            "Boss_OmegaCore", squareSprite, circleSprite, litMat,
            enemyBulletPrefab, vfxEnemyHit, vfxBuff, vfxAoE
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5.0f;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.12f, 1f);
        }

        GameObject lightGo = new GameObject("Global Light 2D");
        Light2D globalLight = lightGo.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 1.2f;

        CreateStarBackgroundTile("StarTile_Bottom", 0f, circleSprite, litMat);
        CreateStarBackgroundTile("StarTile_Top", 10f, circleSprite, litMat);

        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, -3.5f, 0f);
        player.transform.localScale = new Vector3(0.65f, 0.75f, 1f);

        SpriteRenderer pSr = player.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.sharedMaterial = litMat;
        pSr.color = new Color(0.2f, 0.75f, 1f, 1f);
        pSr.sortingOrder = 15;

        Rigidbody2D pRb = player.AddComponent<Rigidbody2D>();
        pRb.bodyType = RigidbodyType2D.Dynamic;
        pRb.gravityScale = 0f;
        pRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CircleCollider2D pCol = player.AddComponent<CircleCollider2D>();
        pCol.isTrigger = true;
        pCol.radius = 0.28f;

        GameObject firePoint = new GameObject("FirePoint");
        firePoint.transform.SetParent(player.transform, false);
        firePoint.transform.localPosition = new Vector3(0f, 0.6f, 0f);

        PlayerController pc = player.AddComponent<PlayerController>();
        pc.moveSpeed = 6.5f;
        pc.minBounds = new Vector2(-2.4f, -4.5f);
        pc.maxBounds = new Vector2(2.4f, 4.2f);
        pc.maxHp = 5;
        pc.fireRate = 0.15f;
        pc.bulletPrefab = playerBulletPrefab;
        pc.firePoint = firePoint.transform;
        pc.muzzleVfxPrefab = vfxMeleeSlash;
        pc.hitVfxPrefab = vfxPlayerHit;
        pc.deathVfxPrefab = vfxAoE != null ? vfxAoE : vfxEnemyDestroy;

        HitFeedback2D playerHitFeedback = player.AddComponent<HitFeedback2D>();
        playerHitFeedback.targetRenderer = pSr;
        playerHitFeedback.flashColor = Color.white;
        playerHitFeedback.flashDuration = 0.1f;
        playerHitFeedback.punchScale = new Vector3(1.2f, 0.8f, 1f);

        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        WaveSpawner spawner = gmGo.AddComponent<WaveSpawner>();
        spawner.totalWaves = 3;
        spawner.enemiesPerWave = 5;
        spawner.spawnInterval = 1.1f;
        spawner.minSpawnX = -2.2f;
        spawner.maxSpawnX = 2.2f;
        spawner.spawnY = 5.8f;
        spawner.enemyPrefabs = new GameObject[] { enemyPrefab };
        spawner.bossPrefab = bossPrefab;

        JuiceManager juice = gmGo.AddComponent<JuiceManager>();
        juice.cameraTransform = cam != null ? cam.transform : null;

        BuildVerticalHUD(gm, juice, squareSprite, circleSprite);

        Selection.activeGameObject = player;
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[2D Vertical Shooter] 에디터 씬, 프리팹, TMP/Image UI 및 Game Juice 배치 완료!");
    }

    private static GameObject BuildBulletPrefab(
        string name, string tagName, Sprite sprite, Material mat,
        Color color, Vector3 scale, float speed, int damage, bool isEnemy, GameObject hitVfx)
    {
        GameObject go = new GameObject(name);
        go.tag = tagName;
        go.transform.localScale = scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sharedMaterial = mat;
        sr.color = color;
        sr.sortingOrder = 20;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        BulletController bc = go.AddComponent<BulletController>();
        bc.speed = speed;
        bc.damage = damage;
        bc.lifeTime = 2.5f;
        bc.isEnemyBullet = isEnemy;
        bc.hitVfxPrefab = hitVfx;

        return SaveAsPrefab(go, name);
    }

    private static GameObject BuildEnemyPrefab(
        string name, Sprite sprite, Material mat,
        GameObject bulletPrefab, GameObject hitVfx, GameObject deathVfx)
    {
        GameObject go = new GameObject(name);
        go.tag = "Enemy";
        go.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sharedMaterial = mat;
        sr.color = new Color(0.95f, 0.3f, 0.3f, 1f);
        sr.sortingOrder = 10;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        EnemyController ec = go.AddComponent<EnemyController>();
        ec.maxHp = 30;
        ec.moveSpeed = 2.4f;
        ec.scoreValue = 100;
        ec.enemyBulletPrefab = bulletPrefab;
        ec.fireInterval = 1.8f;
        ec.hitVfxPrefab = hitVfx;
        ec.deathVfxPrefab = deathVfx;

        HitFeedback2D hf = go.AddComponent<HitFeedback2D>();
        hf.targetRenderer = sr;
        hf.flashColor = Color.white;
        hf.flashDuration = 0.07f;
        hf.punchScale = new Vector3(1.18f, 0.85f, 1f);

        return SaveAsPrefab(go, name);
    }

    private static GameObject BuildBossPrefab(
        string name, Sprite squareSprite, Sprite circleSprite, Material mat,
        GameObject bulletPrefab, GameObject hitVfx, GameObject buffVfx, GameObject deathVfx)
    {
        GameObject go = new GameObject(name);
        go.tag = "Boss";
        go.transform.localScale = new Vector3(1.8f, 1.4f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.sharedMaterial = mat;
        sr.color = new Color(0.65f, 0.18f, 0.85f, 1f);
        sr.sortingOrder = 10;

        GameObject core = new GameObject("CoreEye");
        core.transform.SetParent(go.transform, false);
        core.transform.localScale = new Vector3(0.45f, 0.55f, 1f);
        SpriteRenderer cSr = core.AddComponent<SpriteRenderer>();
        cSr.sprite = circleSprite;
        cSr.sharedMaterial = mat;
        cSr.color = new Color(1f, 0.85f, 0.2f, 1f);
        cSr.sortingOrder = 11;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        BossController bc = go.AddComponent<BossController>();
        bc.bossName = "OMEGA CORE";
        bc.maxHp = 800;
        bc.scoreValue = 5000;
        bc.enterTargetY = 3.0f;
        bc.enterSpeed = 2.0f;
        bc.horizontalSpeed = 1.8f;
        bc.horizontalRange = 1.5f;
        bc.enemyBulletPrefab = bulletPrefab;
        bc.patternInterval = 2.0f;
        bc.hitVfxPrefab = hitVfx;
        bc.phaseBuffVfxPrefab = buffVfx;
        bc.bossDeathVfxPrefab = deathVfx;

        HitFeedback2D hf = go.AddComponent<HitFeedback2D>();
        hf.targetRenderer = sr;
        hf.flashColor = new Color(1f, 0.85f, 0.85f, 1f);
        hf.flashDuration = 0.06f;
        hf.punchScale = new Vector3(1.05f, 0.96f, 1f);

        return SaveAsPrefab(go, name);
    }

    private static void CreateStarBackgroundTile(string name, float startY, Sprite dotSprite, Material mat)
    {
        GameObject tile = new GameObject(name);
        tile.transform.position = new Vector3(0f, startY, 1f);

        BackgroundScroller scroller = tile.AddComponent<BackgroundScroller>();
        scroller.scrollSpeed = 2.0f;
        scroller.resetHeight = 10.0f;

        for (int i = 0; i < 20; i++)
        {
            GameObject star = new GameObject("Star_" + i);
            star.transform.SetParent(tile.transform, false);
            star.transform.localPosition = new Vector3(Random.Range(-2.8f, 2.8f), Random.Range(-5.0f, 5.0f), 0f);
            float sz = Random.Range(0.04f, 0.1f);
            star.transform.localScale = new Vector3(sz, sz, 1f);

            SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
            sr.sprite = dotSprite;
            sr.sharedMaterial = mat;
            sr.color = new Color(0.75f, 0.85f, 1f, Random.Range(0.25f, 0.8f));
            sr.sortingOrder = 0;
        }
    }

    private static void BuildVerticalHUD(GameManager gm, JuiceManager juice, Sprite squareSprite, Sprite circleSprite)
    {
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        Image flashImg = CreateImage(canvasGo.transform, "Flash_Overlay", squareSprite, new Color(1f, 0f, 0f, 0f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        flashImg.raycastTarget = false;
        if (juice != null)
        {
            juice.damageFlashImage = flashImg;
        }

        GameObject hudTop = new GameObject("HUD_Top");
        hudTop.transform.SetParent(canvasGo.transform, false);
        RectTransform hudRt = hudTop.AddComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0f, 1f);
        hudRt.anchorMax = new Vector2(1f, 1f);
        hudRt.pivot = new Vector2(0.5f, 1f);
        hudRt.anchoredPosition = Vector2.zero;
        hudRt.sizeDelta = new Vector2(0f, 200f);

        gm.scoreText = CreateTMP(hudTop.transform, "Score_Text", "SCORE: 000000", 42, TextAlignmentOptions.Left,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(520f, 60f), Color.white);

        gm.waveText = CreateTMP(hudTop.transform, "Wave_Text", "WAVE 1", 42, TextAlignmentOptions.Right,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(360f, 60f), new Color(1f, 0.88f, 0.35f, 1f));

        GameObject hpGroup = new GameObject("PlayerHP_Group");
        hpGroup.transform.SetParent(hudTop.transform, false);
        RectTransform hpRt = hpGroup.AddComponent<RectTransform>();
        hpRt.anchorMin = new Vector2(0f, 1f);
        hpRt.anchorMax = new Vector2(0f, 1f);
        hpRt.pivot = new Vector2(0f, 1f);
        hpRt.anchoredPosition = new Vector2(40f, -100f);
        hpRt.sizeDelta = new Vector2(320f, 50f);

        HorizontalLayoutGroup hlg = hpGroup.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 12f;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;

        gm.playerHpIcons = new Image[5];
        for (int i = 0; i < 5; i++)
        {
            Image icon = CreateImage(hpGroup.transform, "HP_Icon_" + (i + 1), circleSprite, new Color(1f, 0.28f, 0.38f, 1f),
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(46f, 46f));
            gm.playerHpIcons[i] = icon;
        }

        Image bossPanel = CreateImage(hudTop.transform, "BossHP_Panel", squareSprite, new Color(0.15f, 0.08f, 0.2f, 0.9f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -210f), new Vector2(820f, 36f));

        Image bossFill = CreateImage(bossPanel.transform, "BossHP_Fill", squareSprite, new Color(0.95f, 0.2f, 0.35f, 1f),
            new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        bossFill.type = Image.Type.Filled;
        bossFill.fillMethod = Image.FillMethod.Horizontal;
        bossFill.fillOrigin = 0;

        gm.bossNameText = CreateTMP(bossPanel.transform, "BossName_Text", "OMEGA CORE", 30, TextAlignmentOptions.Center,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 38f), new Vector2(500f, 40f), new Color(1f, 0.6f, 0.95f, 1f));

        gm.bossHpPanel = bossPanel.gameObject;
        gm.bossHpFill = bossFill;
        bossPanel.gameObject.SetActive(false);

        gm.waveAlertText = CreateTMP(canvasGo.transform, "WaveAlert_Text", "WAVE 1 START", 68, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(960f, 100f), new Color(1f, 0.85f, 0.25f, 1f));
        gm.waveAlertText.gameObject.SetActive(false);

        Image resPanel = CreateImage(canvasGo.transform, "Result_Panel", squareSprite, new Color(0.04f, 0.05f, 0.1f, 0.86f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        gm.resultTitleText = CreateTMP(resPanel.transform, "ResultTitle_Text", "STAGE CLEAR", 84, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(900f, 120f), Color.cyan);

        gm.finalScoreText = CreateTMP(resPanel.transform, "FinalScore_Text", "FINAL SCORE: 000000", 48, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(900f, 80f), Color.white);

        CreateTMP(resPanel.transform, "Restart_Text", "PRESS [R] OR [ENTER] TO RESTART", 36, TextAlignmentOptions.Center,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), new Vector2(900f, 70f), new Color(0.8f, 0.9f, 1f, 1f));

        gm.resultPanel = resPanel.gameObject;
        resPanel.gameObject.SetActive(false);
    }

    private static TMP_Text CreateTMP(
        Transform parent, string name, string text, float fontSize, TextAlignmentOptions align,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = color;
        tmp.fontStyle = FontStyles.Bold;

        RectTransform rt = tmp.rectTransform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin == anchorMax ? anchorMin : new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return tmp;
    }

    private static Image CreateImage(
        Transform parent, string name, Sprite sprite, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;

        RectTransform rt = img.rectTransform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin == anchorMax ? anchorMin : new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return img;
    }

    private static GameObject LoadVfx(string prefabName)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(VfxFolder + "/" + prefabName + ".prefab");
    }

    private static void EnsureTag(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName) return;
        }

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }

    private static void EnsureFolder(string folderPath)
    {
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            string parent = Path.GetDirectoryName(folderPath).Replace("\\", "/");
            string name = Path.GetFileName(folderPath);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static GameObject SaveAsPrefab(GameObject sourceGo, string prefabName)
    {
        string path = OutPrefabFolder + "/" + prefabName + ".prefab";
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(sourceGo, path);
        Object.DestroyImmediate(sourceGo);
        return saved;
    }

    private static Material FindSpriteLitMaterial()
    {
        string[] guids = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material");
        for (int i = 0; i < guids.Length; i++)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guids[i]));
            if (mat != null && mat.name == "Sprite-Lit-Default") return mat;
        }
        return AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
    }

    private static Sprite EnsureSquareSprite()
    {
        string path = SpriteFolder + "/BasicSquare.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        Color[] cols = new Color[32 * 32];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spritePixelsPerUnit = 32f;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite EnsureCircleSprite()
    {
        string path = SpriteFolder + "/BasicCircle.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - c;
                float dy = y - c;
                tex.SetPixel(x, y, (dx * dx + dy * dy) <= c * c ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spritePixelsPerUnit = 64f;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
