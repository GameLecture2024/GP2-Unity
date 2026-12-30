using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SideViewVfxBattleSceneBuilderEditor : EditorWindow
{
    private const string PrefabFolder = "Assets/Prefabs/VFX";
    private const string SpriteFolder = "Assets/GeneratedSprites";

    [MenuItem("Tools/2D VFX Battle/Build Prefabs and Side-View Battle Scene")]
    public static void BuildAllPrefabsAndBattleScene()
    {
        EnsureFolder("Assets/Prefabs");
        EnsureFolder(PrefabFolder);
        EnsureFolder(SpriteFolder);

        Material spriteLitMat = FindOrCreateSpriteLitDefaultMaterial();
        Sprite squareSprite = CreateOrLoadBasicSquareSprite();
        Sprite circleSprite = CreateOrLoadBasicCircleSprite();

        // 1. Save 7 Particle VFX Prefabs
        GameObject pHitPrefab = SaveAsPrefab(BuildPlayerHitGO(spriteLitMat), "VFX_PlayerHit");
        GameObject eHitPrefab = SaveAsPrefab(BuildEnemyHitGO(spriteLitMat), "VFX_EnemyHit");
        GameObject eDestroyPrefab = SaveAsPrefab(BuildEnemyDestroyGO(spriteLitMat), "VFX_EnemyDestroy");
        GameObject meleePrefab = SaveAsPrefab(BuildMeleeSlashGO(spriteLitMat), "VFX_MeleeSlash");
        GameObject projPrefab = SaveAsPrefab(BuildMagicProjectileGO(spriteLitMat), "VFX_MagicProjectile");
        GameObject aoePrefab = SaveAsPrefab(BuildAoEExplosionGO(spriteLitMat), "VFX_AoEExplosion");
        GameObject buffPrefab = SaveAsPrefab(BuildBuffAuraGO(spriteLitMat), "VFX_BuffAura");

        // 2. Save 3 LineRenderer VFX Prefabs
        GameObject laserPrefab = SaveAsPrefab(BuildLinearLaserGO(spriteLitMat), "VFX_LinearLaser");
        GameObject lightningPrefab = SaveAsPrefab(BuildLinearLightningGO(spriteLitMat), "VFX_LinearLightning");
        GameObject loopRingPrefab = SaveAsPrefab(BuildCircularLoopRingGO(spriteLitMat), "VFX_CircularLoopRing");

        // 3. Save Enemy Prefab wired with Hit & Destroy VFX Prefabs
        GameObject enemyPrefab = SaveAsPrefab(
            BuildEnemyGO(squareSprite, spriteLitMat, eHitPrefab, eDestroyPrefab),
            "SideViewEnemy2D"
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 4. Build Side-View Battle Scene
        SetupSideViewBattleScene(
            squareSprite,
            circleSprite,
            spriteLitMat,
            pHitPrefab,
            meleePrefab,
            projPrefab,
            aoePrefab,
            buffPrefab,
            laserPrefab,
            lightningPrefab,
            loopRingPrefab,
            enemyPrefab
        );

        Debug.Log("[2D VFX Battle Builder] 10종의 이펙트 프리팹과 몬스터 프리팹 저장 및 2D 사이드뷰 전투 씬 구축 완료!");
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
        string path = PrefabFolder + "/" + prefabName + ".prefab";
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(sourceGo, path);
        Object.DestroyImmediate(sourceGo);
        return saved;
    }

    private static Material FindOrCreateSpriteLitDefaultMaterial()
    {
        string[] guids = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null && mat.name == "Sprite-Lit-Default")
            {
                return mat;
            }
        }

        Shader litShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (litShader != null)
        {
            string matPath = PrefabFolder + "/VFX_Sprite-Lit-Default.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (existing != null) return existing;

            Material newMat = new Material(litShader);
            newMat.name = "Sprite-Lit-Default";
            AssetDatabase.CreateAsset(newMat, matPath);
            return newMat;
        }

        return AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
    }

    private static Sprite CreateOrLoadBasicSquareSprite()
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

    private static Sprite CreateOrLoadBasicCircleSprite()
    {
        string path = SpriteFolder + "/BasicCircle.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = (size - 1) * 0.5f;
        float rSq = center * center;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                tex.SetPixel(x, y, (dx * dx + dy * dy) <= rSq ? Color.white : Color.clear);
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

    private static ParticleSystem CreateParticleNode(string name, Transform parent, Material mat, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ParticleSystemRenderer psr = go.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Billboard;
        psr.sharedMaterial = mat;
        psr.sortingOrder = sortingOrder;

        var main = ps.main;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.enabled = false;

        return ps;
    }

    private static AnimationCurve MakeLinearCurve(float a, float b)
    {
        return new AnimationCurve(new Keyframe(0f, a), new Keyframe(1f, b));
    }

    private static Gradient MakeFadeGradient(Color c1, Color c2, float a1, float a2)
    {
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(c1, 0f), new GradientColorKey(c2, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(a1, 0f), new GradientAlphaKey(a2, 1f) }
        );
        return g;
    }

    private static GameObject BuildPlayerHitGO(Material mat)
    {
        Color red = new Color32(255, 45, 45, 220);
        ParticleSystem root = CreateParticleNode("VFX_PlayerHit", null, mat, 10);
        var main = root.main;
        main.duration = 0.3f;
        main.loop = false;
        main.startLifetime = 0.25f;
        main.startSpeed = 0f;
        main.startSize = 0.6f;
        main.startColor = red;
        main.stopAction = ParticleSystemStopAction.Destroy;

        root.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 1) });
        var sol = root.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, MakeLinearCurve(0.2f, 1.8f));
        var col = root.colorOverLifetime;
        col.enabled = true;
        col.color = MakeFadeGradient(red, red, 1f, 0f);

        ParticleSystem sub = CreateParticleNode("Sub_Sparks", root.transform, mat, 11);
        var sm = sub.main;
        sm.duration = 0.3f;
        sm.loop = false;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.35f);
        sm.startSpeed = new ParticleSystem.MinMaxCurve(6f, 10f);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
        sm.startColor = (Color)new Color32(255, 80, 80, 255);
        sm.gravityModifier = 0.5f;
        sub.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 12) });
        var ss = sub.shape;
        ss.enabled = true;
        ss.shapeType = ParticleSystemShapeType.Circle;
        ss.radius = 0.1f;
        var sr = sub.GetComponent<ParticleSystemRenderer>();
        sr.renderMode = ParticleSystemRenderMode.Stretch;
        sr.lengthScale = 2.5f;

        return root.gameObject;
    }

    private static GameObject BuildEnemyHitGO(Material mat)
    {
        ParticleSystem root = CreateParticleNode("VFX_EnemyHit", null, mat, 10);
        var main = root.main;
        main.duration = 0.2f;
        main.loop = false;
        main.startLifetime = 0.1f;
        main.startSpeed = 0f;
        main.startSize = 1.2f;
        main.startColor = Color.white;
        main.stopAction = ParticleSystemStopAction.Destroy;
        root.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 1) });
        var sol = root.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, MakeLinearCurve(1f, 0.1f));

        ParticleSystem slash = CreateParticleNode("Sub_HitSlash", root.transform, mat, 11);
        var slm = slash.main;
        slm.duration = 0.2f;
        slm.loop = false;
        slm.startLifetime = 0.15f;
        slm.startSpeed = 0f;
        slm.startSize = 0.3f;
        slm.startRotation = new ParticleSystem.MinMaxCurve(-45f * Mathf.Deg2Rad, 45f * Mathf.Deg2Rad);
        slm.startColor = (Color)new Color32(255, 220, 80, 255);
        slash.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 2) });
        var slr = slash.GetComponent<ParticleSystemRenderer>();
        slr.renderMode = ParticleSystemRenderMode.Stretch;
        slr.lengthScale = 6f;
        slr.velocityScale = 0f;

        ParticleSystem sparks = CreateParticleNode("Sub_HitParticles", root.transform, mat, 11);
        var spm = sparks.main;
        spm.duration = 0.3f;
        spm.loop = false;
        spm.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.3f);
        spm.startSpeed = new ParticleSystem.MinMaxCurve(5f, 9f);
        spm.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.15f);
        spm.startColor = (Color)new Color32(255, 240, 140, 255);
        sparks.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 10) });
        var sps = sparks.shape;
        sps.enabled = true;
        sps.shapeType = ParticleSystemShapeType.Circle;
        sps.radius = 0.15f;

        return root.gameObject;
    }

    private static GameObject BuildEnemyDestroyGO(Material mat)
    {
        ParticleSystem root = CreateParticleNode("VFX_EnemyDestroy", null, mat, 10);
        var main = root.main;
        main.duration = 0.8f;
        main.loop = false;
        main.startLifetime = 0.2f;
        main.startSpeed = 0f;
        main.startSize = 2.2f;
        main.startColor = (Color)new Color32(255, 200, 120, 255);
        main.stopAction = ParticleSystemStopAction.Destroy;
        root.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 1) });

        ParticleSystem debris = CreateParticleNode("Sub_Debris", root.transform, mat, 11);
        var dm = debris.main;
        dm.duration = 0.7f;
        dm.loop = false;
        dm.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.7f);
        dm.startSpeed = new ParticleSystem.MinMaxCurve(4f, 11f);
        dm.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
        dm.startColor = (Color)new Color32(255, 130, 50, 255);
        dm.gravityModifier = 1.2f;
        debris.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 25) });
        var ds = debris.shape;
        ds.enabled = true;
        ds.shapeType = ParticleSystemShapeType.Circle;
        ds.radius = 0.2f;

        Color smokeCol = new Color32(65, 65, 65, 190);
        ParticleSystem smoke = CreateParticleNode("Sub_Smoke", root.transform, mat, 9);
        var sm = smoke.main;
        sm.duration = 0.8f;
        sm.loop = false;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
        sm.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1.0f);
        sm.startColor = smokeCol;
        smoke.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.05f, 10) });
        var sc = smoke.colorOverLifetime;
        sc.enabled = true;
        sc.color = MakeFadeGradient(smokeCol, smokeCol, 0.7f, 0f);

        return root.gameObject;
    }

    private static GameObject BuildMeleeSlashGO(Material mat)
    {
        Color sky = new Color32(80, 220, 255, 255);
        Color blue = new Color32(30, 100, 255, 255);
        ParticleSystem root = CreateParticleNode("VFX_MeleeSlash", null, mat, 10);
        var main = root.main;
        main.duration = 0.3f;
        main.loop = false;
        main.startLifetime = 0.22f;
        main.startSpeed = 7f;
        main.startSize = 0.85f;
        main.startColor = sky;
        main.stopAction = ParticleSystemStopAction.Destroy;
        root.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 1) });
        var shape = root.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 8f;
        shape.radius = 0.1f;
        var col = root.colorOverLifetime;
        col.enabled = true;
        col.color = MakeFadeGradient(sky, blue, 1f, 0f);
        var r = root.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.lengthScale = 2.2f;

        ParticleSystem dust = CreateParticleNode("Sub_SlashArcDust", root.transform, mat, 11);
        var dm = dust.main;
        dm.duration = 0.35f;
        dm.loop = false;
        dm.startLifetime = new ParticleSystem.MinMaxCurve(0.2f, 0.35f);
        dm.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
        dm.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        dm.startColor = (Color)new Color32(200, 245, 255, 255);
        dust.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 16) });
        var ds = dust.shape;
        ds.enabled = true;
        ds.shapeType = ParticleSystemShapeType.Circle;
        ds.radius = 0.5f;

        return root.gameObject;
    }

    private static GameObject BuildMagicProjectileGO(Material mat)
    {
        Color purple = new Color32(180, 60, 255, 255);
        Color lightPurple = new Color32(220, 140, 255, 220);

        ParticleSystem root = CreateParticleNode("VFX_MagicProjectile", null, mat, 10);
        var main = root.main;
        main.duration = 1f;
        main.loop = true;
        main.startLifetime = 0.15f;
        main.startSpeed = 0f;
        main.startSize = 0.65f;
        main.startColor = purple;
        var em = root.emission;
        em.rateOverTime = 30f;

        root.gameObject.AddComponent<MagicProjectile2D>();

        ParticleSystem trail = CreateParticleNode("Sub_MagicTrail", root.transform, mat, 9);
        var tm = trail.main;
        tm.loop = true;
        tm.simulationSpace = ParticleSystemSimulationSpace.World;
        tm.startLifetime = 0.3f;
        tm.startSpeed = 0.4f;
        tm.startSize = 0.35f;
        tm.startColor = lightPurple;
        var tem = trail.emission;
        tem.rateOverTime = 45f;
        var tsol = trail.sizeOverLifetime;
        tsol.enabled = true;
        tsol.size = new ParticleSystem.MinMaxCurve(1f, MakeLinearCurve(1f, 0f));

        ParticleSystem sparks = CreateParticleNode("Sub_RuneSparks", root.transform, mat, 11);
        var sm = sparks.main;
        sm.loop = true;
        sm.simulationSpace = ParticleSystemSimulationSpace.World;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.5f);
        sm.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2f);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.14f);
        sm.startColor = (Color)new Color32(240, 195, 255, 255);
        var sem = sparks.emission;
        sem.rateOverTime = 20f;

        return root.gameObject;
    }

    private static GameObject BuildAoEExplosionGO(Material mat)
    {
        Color yellow = new Color32(255, 220, 60, 255);
        Color orange = new Color32(255, 110, 20, 255);

        ParticleSystem root = CreateParticleNode("VFX_AoEExplosion", null, mat, 10);
        var main = root.main;
        main.duration = 1f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
        main.startColor = orange;
        main.stopAction = ParticleSystemStopAction.Destroy;
        root.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 25) });
        var shape = root.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.8f;
        var col = root.colorOverLifetime;
        col.enabled = true;
        col.color = MakeFadeGradient(yellow, orange, 1f, 0f);

        ParticleSystem embers = CreateParticleNode("Sub_GroundScorchEmbers", root.transform, mat, 12);
        var em = embers.main;
        em.duration = 0.9f;
        em.loop = false;
        em.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
        em.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
        em.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.2f);
        em.startColor = (Color)new Color32(255, 200, 60, 255);
        em.gravityModifier = -0.3f;
        embers.emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0.05f, 30) });
        var es = embers.shape;
        es.enabled = true;
        es.shapeType = ParticleSystemShapeType.Circle;
        es.radius = 2.0f;

        return root.gameObject;
    }

    private static GameObject BuildBuffAuraGO(Material mat)
    {
        Color gold = new Color32(255, 215, 50, 255);
        ParticleSystem root = CreateParticleNode("VFX_BuffAura", null, mat, 10);
        var main = root.main;
        main.duration = 2f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.2f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.22f);
        main.startColor = gold;
        var em = root.emission;
        em.rateOverTime = 18f;
        var shape = root.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.6f;
        var vol = root.velocityOverLifetime;
        vol.enabled = true;
        vol.space = ParticleSystemSimulationSpace.Local;
        vol.y = 1.8f;
        vol.orbitalZ = 2.0f;

        Color pulse = new Color32(255, 240, 120, 160);
        ParticleSystem floor = CreateParticleNode("Sub_FloorPulse", root.transform, mat, -1);
        var fm = floor.main;
        fm.loop = true;
        fm.startLifetime = 1f;
        fm.startSpeed = 0f;
        fm.startSize = 1.2f;
        fm.startColor = pulse;
        var fem = floor.emission;
        fem.rateOverTime = 1.5f;
        var fsol = floor.sizeOverLifetime;
        fsol.enabled = true;
        fsol.size = new ParticleSystem.MinMaxCurve(1f, MakeLinearCurve(0.5f, 1.4f));
        var fcol = floor.colorOverLifetime;
        fcol.enabled = true;
        fcol.color = MakeFadeGradient(pulse, pulse, 0.7f, 0f);

        return root.gameObject;
    }

    private static LineRenderer SetupLineRenderer(GameObject go, Material mat, int order)
    {
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.alignment = LineAlignment.TransformZ;
        lr.sharedMaterial = mat;
        lr.sortingOrder = order;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        return lr;
    }

    private static GameObject BuildLinearLaserGO(Material mat)
    {
        GameObject go = new GameObject("VFX_LinearLaser");
        LineRenderer lr = SetupLineRenderer(go, mat, 12);
        lr.loop = false;
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.startWidth = 0.4f;
        lr.endWidth = 0.1f;
        lr.numCapVertices = 4;
        lr.colorGradient = MakeFadeGradient(new Color32(150, 240, 255, 255), new Color32(40, 120, 255, 220), 1f, 0.85f);

        LineVfxController ctrl = go.AddComponent<LineVfxController>();
        ctrl.effectType = LineVfxController.EffectType.LinearLaser;
        ctrl.beamDuration = 0.25f;
        return go;
    }

    private static GameObject BuildLinearLightningGO(Material mat)
    {
        GameObject go = new GameObject("VFX_LinearLightning");
        LineRenderer lr = SetupLineRenderer(go, mat, 12);
        lr.loop = false;
        lr.useWorldSpace = true;
        lr.positionCount = 14;
        lr.startWidth = 0.3f;
        lr.endWidth = 0.12f;
        lr.numCapVertices = 2;
        lr.numCornerVertices = 2;
        lr.colorGradient = MakeFadeGradient(new Color32(230, 250, 255, 255), new Color32(110, 180, 255, 255), 1f, 0.9f);

        LineVfxController ctrl = go.AddComponent<LineVfxController>();
        ctrl.effectType = LineVfxController.EffectType.LinearLightning;
        ctrl.lightningSegments = 14;
        ctrl.jitterAmount = 0.35f;
        ctrl.beamDuration = 0.3f;
        return go;
    }

    private static GameObject BuildCircularLoopRingGO(Material mat)
    {
        GameObject go = new GameObject("VFX_CircularLoopRing");
        LineRenderer lr = SetupLineRenderer(go, mat, 11);
        lr.loop = true;
        lr.useWorldSpace = false;
        lr.positionCount = 48;
        lr.startWidth = 0.15f;
        lr.endWidth = 0.15f;
        lr.numCornerVertices = 2;
        lr.colorGradient = MakeFadeGradient(new Color32(255, 215, 60, 255), new Color32(255, 140, 30, 255), 1f, 1f);

        LineVfxController ctrl = go.AddComponent<LineVfxController>();
        ctrl.effectType = LineVfxController.EffectType.CircularLoopRing;
        ctrl.circleSegments = 48;
        ctrl.startRadius = 0.3f;
        ctrl.targetRadius = 2.5f;
        ctrl.expandDuration = 0.4f;
        return go;
    }

    private static GameObject BuildEnemyGO(Sprite squareSprite, Material mat, GameObject hitPrefab, GameObject destroyPrefab)
    {
        GameObject go = new GameObject("SideViewEnemy2D");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.sharedMaterial = mat;
        sr.color = new Color(0.85f, 0.25f, 0.25f, 1f);
        sr.sortingOrder = 5;
        go.transform.localScale = new Vector3(1.0f, 1.3f, 1f);

        SideViewEnemy2D enemy = go.AddComponent<SideViewEnemy2D>();
        enemy.enemyHitVfxPrefab = hitPrefab;
        enemy.enemyDestroyVfxPrefab = destroyPrefab;
        return go;
    }

    private static void SetupSideViewBattleScene(
        Sprite squareSprite,
        Sprite circleSprite,
        Material litMat,
        GameObject pHitPrefab,
        GameObject meleePrefab,
        GameObject projPrefab,
        GameObject aoePrefab,
        GameObject buffPrefab,
        GameObject laserPrefab,
        GameObject lightningPrefab,
        GameObject loopRingPrefab,
        GameObject enemyPrefab)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5.5f;
            cam.backgroundColor = new Color(0.11f, 0.13f, 0.18f, 1f);
        }

        // Global Light 2D so Sprite-Lit-Default renders clearly
        GameObject lightGo = new GameObject("Global Light 2D");
        Light2D globalLight = lightGo.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.intensity = 1.15f;

        // Ground Platform
        GameObject ground = new GameObject("Ground");
        ground.tag = "Ground";
        ground.transform.position = new Vector3(0f, -3.2f, 0f);
        ground.transform.localScale = new Vector3(24f, 1.5f, 1f);
        SpriteRenderer gSr = ground.AddComponent<SpriteRenderer>();
        gSr.sprite = squareSprite;
        gSr.sharedMaterial = litMat;
        gSr.color = new Color(0.24f, 0.28f, 0.34f, 1f);
        ground.AddComponent<BoxCollider2D>();

        // Player Character (Side-View)
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(-4.5f, -1.6f, 0f);
        player.transform.localScale = new Vector3(0.95f, 1.45f, 1f);
        SpriteRenderer pSr = player.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.sharedMaterial = litMat;
        pSr.color = new Color(0.25f, 0.65f, 0.95f, 1f);
        pSr.sortingOrder = 6;

        // Player Visor child for clear facing direction
        GameObject visor = new GameObject("Visor");
        visor.transform.SetParent(player.transform, false);
        visor.transform.localPosition = new Vector3(0.32f, 0.25f, 0f);
        visor.transform.localScale = new Vector3(0.45f, 0.22f, 1f);
        SpriteRenderer vSr = visor.AddComponent<SpriteRenderer>();
        vSr.sprite = circleSprite;
        vSr.sharedMaterial = litMat;
        vSr.color = Color.cyan;
        vSr.sortingOrder = 7;

        SideViewPlayerCombat2D combat = player.AddComponent<SideViewPlayerCombat2D>();
        combat.playerHitVfxPrefab = pHitPrefab;
        combat.meleeSlashVfxPrefab = meleePrefab;
        combat.magicProjectileVfxPrefab = projPrefab;
        combat.aoeExplosionVfxPrefab = aoePrefab;
        combat.buffAuraVfxPrefab = buffPrefab;
        combat.linearLaserVfxPrefab = laserPrefab;
        combat.linearLightningVfxPrefab = lightningPrefab;
        combat.circularLoopRingVfxPrefab = loopRingPrefab;

        // Battle Game Loop Manager
        GameObject managerGo = new GameObject("BattleLoopManager");
        SideViewBattleLoopManager loopMgr = managerGo.AddComponent<SideViewBattleLoopManager>();
        loopMgr.enemyPrefab = enemyPrefab;
        loopMgr.playerTransform = player.transform;

        // Initial Enemy in Scene
        GameObject firstEnemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
        firstEnemy.transform.position = new Vector3(4.5f, -1.6f, 0f);
        SideViewEnemy2D enemyComp = firstEnemy.GetComponent<SideViewEnemy2D>();
        if (enemyComp != null) enemyComp.SetPlayerTarget(player.transform);

        Selection.activeGameObject = player;
        EditorSceneManager.MarkSceneDirty(scene);
    }
}
