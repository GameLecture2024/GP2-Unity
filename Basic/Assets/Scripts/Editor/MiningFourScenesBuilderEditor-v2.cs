#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using MiningGame;

public class MiningFourScenesBuilderEditor : EditorWindow
{
    private const string ScenesFolder = "Assets/Scenes";

    [MenuItem("Tools/Mining Game/Build All 4 Scenes")]
    public static void BuildAllFourScenes()
    {
        if (!AssetDatabase.IsValidFolder(ScenesFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        string titlePath = $"{ScenesFolder}/{GameSessionData.TitleSceneName}.unity";
        string gamePath = $"{ScenesFolder}/{GameSessionData.GameSceneName}.unity";
        string resultPath = $"{ScenesFolder}/{GameSessionData.ResultSceneName}.unity";
        string shopPath = $"{ScenesFolder}/{GameSessionData.ShopSceneName}.unity";

        BuildTitleScene(titlePath);
        BuildGameScene(gamePath);
        BuildResultScene(resultPath);
        BuildShopScene(shopPath);

        RegisterScenesInBuildSettings(new[] { titlePath, gamePath, resultPath, shopPath });

        EditorSceneManager.OpenScene(titlePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[MiningGame] TitleScene, GameScene, ResultScene, ShopScene 4개 씬 생성 및 Build Settings 등록이 완료되었습니다!");
    }

    private static void BuildTitleScene(string savePath)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndEventSystem(new Color(0.08f, 0.09f, 0.12f));

        GameObject managerObj = new GameObject("TitleManager");
        TitleSceneController controller = managerObj.AddComponent<TitleSceneController>();

        GameObject canvasObj = CreateMainCanvas();
        CreateTMP(canvasObj.transform, "TitleText", "DEEP MINE CLICKER", 76, FontStyles.Bold, new Vector2(0f, 200f), new Vector2(900f, 120f), Color.white);
        Button startBtn = CreateButton(canvasObj.transform, "StartButton", "START", 38, new Vector2(0f, -10f), new Vector2(360f, 90f), new Color(0.18f, 0.55f, 0.34f));
        Button settingsBtn = CreateButton(canvasObj.transform, "SettingsButton", "SETTINGS", 34, new Vector2(0f, -125f), new Vector2(360f, 90f), new Color(0.28f, 0.33f, 0.40f));

        GameObject settingsModal = CreateCenteredBox(canvasObj.transform, "SettingsModal", new Vector2(640f, 440f), new Color(0.12f, 0.15f, 0.19f, 1f));
        CreateTMP(settingsModal.transform, "SettingsTitle", "SETTINGS", 42, FontStyles.Bold, new Vector2(0f, 150f), new Vector2(400f, 60f), Color.white);
        CreateTMP(settingsModal.transform, "VolumeLabel", "Master Volume", 28, FontStyles.Normal, new Vector2(0f, 75f), new Vector2(400f, 40f), Color.white);
        Slider volumeSlider = CreateSlider(settingsModal.transform, "VolumeSlider", new Vector2(0f, 30f), new Vector2(440f, 32f));
        Toggle hitToggle = CreateToggle(settingsModal.transform, "HitEffectToggle", "Hit Scale Effect", new Vector2(0f, -45f), new Vector2(340f, 45f));
        Button closeSettingsBtn = CreateButton(settingsModal.transform, "CloseSettingsButton", "CLOSE", 30, new Vector2(0f, -140f), new Vector2(240f, 65f), new Color(0.75f, 0.25f, 0.25f));
        settingsModal.SetActive(false);

        controller.startButton = startBtn;
        controller.settingsButton = settingsBtn;
        controller.settingsModal = settingsModal;
        controller.closeSettingsButton = closeSettingsBtn;
        controller.volumeSlider = volumeSlider;
        controller.hitEffectToggle = hitToggle;

        EditorSceneManager.SaveScene(scene, savePath);
    }

    private static void BuildGameScene(string savePath)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndEventSystem(new Color(0.10f, 0.11f, 0.14f));

        Sprite circleSprite = CreateCircleSpriteAsset();

        GameObject inputObj = new GameObject("InputController");
        MiningInputReader inputReader = inputObj.AddComponent<MiningInputReader>();

        GameObject miningObj = new GameObject("MiningManager");
        GameSceneController controller = miningObj.AddComponent<GameSceneController>();

        GameObject mineField = new GameObject("MineField");
        GameObject pickaxeObj = new GameObject("PickaxeCursor");
        pickaxeObj.transform.SetParent(mineField.transform);
        SpriteRenderer pickaxeSr = pickaxeObj.AddComponent<SpriteRenderer>();
        pickaxeSr.sprite = circleSprite;
        pickaxeSr.color = new Color(1f, 0.88f, 0.2f, 0.25f);
        pickaxeSr.sortingOrder = 5;
        PickaxeRangeVisualizer rangeVisualizer = pickaxeObj.AddComponent<PickaxeRangeVisualizer>();

        GameObject canvasObj = CreateMainCanvas();
        GameObject topBar = CreateUIGameObject("TopBar", canvasObj.transform);
        Image topBarImg = topBar.AddComponent<Image>();
        topBarImg.color = new Color(0f, 0f, 0f, 0.55f);
        RectTransform topBarRt = topBar.GetComponent<RectTransform>();
        topBarRt.anchorMin = new Vector2(0f, 1f);
        topBarRt.anchorMax = new Vector2(1f, 1f);
        topBarRt.pivot = new Vector2(0.5f, 1f);
        topBarRt.anchoredPosition = Vector2.zero;
        topBarRt.sizeDelta = new Vector2(0f, 100f);

        TMP_Text timerText = CreateTMP(topBar.transform, "TimerText", "TIME: 15.0s", 40, FontStyles.Bold, new Vector2(-500f, 0f), new Vector2(380f, 70f), Color.white);
        TMP_Text sessionGoldText = CreateTMP(topBar.transform, "SessionGoldText", "ORE: 0 G", 42, FontStyles.Bold, new Vector2(0f, 0f), new Vector2(420f, 70f), new Color(1f, 0.84f, 0f));
        TMP_Text statsText = CreateTMP(topBar.transform, "StatsText", "ATK: 10 | RNG: 0.80", 30, FontStyles.Normal, new Vector2(520f, 0f), new Vector2(460f, 70f), new Color(0.8f, 0.9f, 1f));

        controller.inputReader = inputReader;
        controller.rangeVisualizer = rangeVisualizer;
        controller.oreSprite = circleSprite;
        controller.mineFieldParent = mineField.transform;
        controller.timerText = timerText;
        controller.sessionGoldText = sessionGoldText;
        controller.statsText = statsText;

        EditorSceneManager.SaveScene(scene, savePath);
    }

    private static void BuildResultScene(string savePath)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndEventSystem(new Color(0.06f, 0.07f, 0.10f));

        GameObject managerObj = new GameObject("ResultManager");
        ResultSceneController controller = managerObj.AddComponent<ResultSceneController>();

        GameObject canvasObj = CreateMainCanvas();
        GameObject resultCard = CreateCenteredBox(canvasObj.transform, "ResultCard", new Vector2(740f, 540f), new Color(0.12f, 0.15f, 0.20f, 1f));
        CreateTMP(resultCard.transform, "ResultHeader", "MINING COMPLETE", 52, FontStyles.Bold, new Vector2(0f, 180f), new Vector2(620f, 80f), Color.white);
        TMP_Text earnedText = CreateTMP(resultCard.transform, "EarnedGoldText", "EARNED: +0 G", 42, FontStyles.Bold, new Vector2(0f, 60f), new Vector2(600f, 70f), new Color(1f, 0.84f, 0f));
        TMP_Text totalText = CreateTMP(resultCard.transform, "TotalGoldText", "TOTAL GOLD: 0 G", 34, FontStyles.Normal, new Vector2(0f, -15f), new Vector2(600f, 60f), Color.white);
        Button toShopBtn = CreateButton(resultCard.transform, "ToShopButton", "SHOP", 34, new Vector2(-170f, -155f), new Vector2(290f, 85f), new Color(0.85f, 0.47f, 0.04f));
        Button retryBtn = CreateButton(resultCard.transform, "RetryButton", "PLAY AGAIN", 34, new Vector2(170f, -155f), new Vector2(290f, 85f), new Color(0.15f, 0.39f, 0.92f));

        controller.earnedGoldText = earnedText;
        controller.totalGoldText = totalText;
        controller.toShopButton = toShopBtn;
        controller.retryButton = retryBtn;

        EditorSceneManager.SaveScene(scene, savePath);
    }

    private static void BuildShopScene(string savePath)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCameraAndEventSystem(new Color(0.08f, 0.10f, 0.13f));

        GameObject managerObj = new GameObject("ShopManager");
        ShopSceneController controller = managerObj.AddComponent<ShopSceneController>();

        GameObject canvasObj = CreateMainCanvas();
        CreateTMP(canvasObj.transform, "ShopHeader", "UPGRADE SHOP", 58, FontStyles.Bold, new Vector2(0f, 390f), new Vector2(700f, 90f), Color.white);
        TMP_Text shopGoldText = CreateTMP(canvasObj.transform, "ShopGoldText", "GOLD: 0 G", 40, FontStyles.Bold, new Vector2(0f, 300f), new Vector2(600f, 65f), new Color(1f, 0.84f, 0f));

        Button upgTimeBtn = CreateButton(canvasObj.transform, "UpgradeTimeButton", "MINING TIME +3.0s\nLv.1\nCost: 50 G", 30, new Vector2(-430f, 40f), new Vector2(390f, 270f), new Color(0.18f, 0.23f, 0.30f));
        Button upgPowerBtn = CreateButton(canvasObj.transform, "UpgradePowerButton", "PICKAXE POWER +5\nLv.1\nCost: 40 G", 30, new Vector2(0f, 40f), new Vector2(390f, 270f), new Color(0.18f, 0.23f, 0.30f));
        Button upgRangeBtn = CreateButton(canvasObj.transform, "UpgradeRangeButton", "PICKAXE RANGE +0.25\nLv.1\nCost: 60 G", 30, new Vector2(430f, 40f), new Vector2(390f, 270f), new Color(0.18f, 0.23f, 0.30f));

        Button shopTitleBtn = CreateButton(canvasObj.transform, "ShopTitleButton", "TITLE", 34, new Vector2(-180f, -260f), new Vector2(310f, 85f), new Color(0.30f, 0.35f, 0.41f));
        Button shopStartBtn = CreateButton(canvasObj.transform, "ShopStartButton", "NEXT MINE", 34, new Vector2(180f, -260f), new Vector2(310f, 85f), new Color(0.18f, 0.55f, 0.34f));

        controller.shopGoldText = shopGoldText;
        controller.upgradeTimeButton = upgTimeBtn;
        controller.upgradeTimeText = upgTimeBtn.GetComponentInChildren<TMP_Text>();
        controller.upgradePowerButton = upgPowerBtn;
        controller.upgradePowerText = upgPowerBtn.GetComponentInChildren<TMP_Text>();
        controller.upgradeRangeButton = upgRangeBtn;
        controller.upgradeRangeText = upgRangeBtn.GetComponentInChildren<TMP_Text>();
        controller.titleButton = shopTitleBtn;
        controller.nextMineButton = shopStartBtn;

        EditorSceneManager.SaveScene(scene, savePath);
    }

    private static void RegisterScenesInBuildSettings(string[] scenePaths)
    {
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        foreach (string path in scenePaths)
        {
            buildScenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    private static void SetupCameraAndEventSystem(Color bgColor)
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.backgroundColor = bgColor;
        cam.clearFlags = CameraClearFlags.SolidColor;
        camObj.transform.position = new Vector3(0f, 0f, -10f);
        camObj.AddComponent<AudioListener>();

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();
    }

    private static GameObject CreateMainCanvas()
    {
        GameObject canvasObj = new GameObject("MainCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();
        return canvasObj;
    }

    private static GameObject CreateUIGameObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static Sprite CreateCircleSpriteAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
        {
            AssetDatabase.CreateFolder("Assets", "Sprites");
        }

        string pngPath = "Assets/Sprites/MiningCircle.png";
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;
        float radius = size * 0.48f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = size;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
    }

    private static GameObject CreateCenteredBox(Transform parent, string name, Vector2 size, Color bgColor)
    {
        GameObject box = CreateUIGameObject(name, parent);
        Image img = box.AddComponent<Image>();
        img.color = bgColor;

        RectTransform rt = box.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
        return box;
    }

    private static TMP_Text CreateTMP(Transform parent, string name, string content, float fontSize, FontStyles style, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = CreateUIGameObject(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = color;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return tmp;
    }

    private static Button CreateButton(Transform parent, string name, string label, float fontSize, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject btnObj = CreateUIGameObject(name, parent);
        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnObj.AddComponent<Button>();
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TMP_Text txt = CreateTMP(btnObj.transform, "Label", label, fontSize, FontStyles.Bold, Vector2.zero, size - new Vector2(20f, 20f), Color.white);
        txt.raycastTarget = false;
        return btn;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        GameObject sliderObj = CreateUIGameObject(name, parent);
        RectTransform rt = sliderObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.8f;

        GameObject bg = CreateUIGameObject("Background", sliderObj.transform);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.28f, 0.32f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        GameObject fillArea = CreateUIGameObject("Fill Area", sliderObj.transform);
        RectTransform faRt = fillArea.GetComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.offsetMin = Vector2.zero;
        faRt.offsetMax = Vector2.zero;

        GameObject fill = CreateUIGameObject("Fill", fillArea.transform);
        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.20f, 0.65f, 0.40f);
        RectTransform fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        GameObject handleArea = CreateUIGameObject("Handle Slide Area", sliderObj.transform);
        RectTransform haRt = handleArea.GetComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.offsetMin = Vector2.zero;
        haRt.offsetMax = Vector2.zero;

        GameObject handle = CreateUIGameObject("Handle", handleArea.transform);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        RectTransform hRt = handle.GetComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(28f, size.y + 8f);

        slider.fillRect = fillRt;
        slider.handleRect = hRt;
        slider.targetGraphic = handleImg;
        return slider;
    }

    private static Toggle CreateToggle(Transform parent, string name, string label, Vector2 pos, Vector2 size)
    {
        GameObject toggleObj = CreateUIGameObject(name, parent);
        RectTransform rt = toggleObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Toggle toggle = toggleObj.AddComponent<Toggle>();
        toggle.isOn = true;

        GameObject bg = CreateUIGameObject("Background", toggleObj.transform);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.28f, 0.32f);
        RectTransform bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.5f);
        bgRt.anchorMax = new Vector2(0f, 0.5f);
        bgRt.anchoredPosition = new Vector2(22f, 0f);
        bgRt.sizeDelta = new Vector2(36f, 36f);

        GameObject check = CreateUIGameObject("Checkmark", bg.transform);
        Image checkImg = check.AddComponent<Image>();
        checkImg.color = new Color(0.20f, 0.75f, 0.45f);
        RectTransform cRt = check.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.15f, 0.15f);
        cRt.anchorMax = new Vector2(0.85f, 0.85f);
        cRt.offsetMin = Vector2.zero;
        cRt.offsetMax = Vector2.zero;

        TMP_Text txt = CreateTMP(toggleObj.transform, "Label", label, 28, FontStyles.Normal, new Vector2(30f, 0f), new Vector2(size.x - 60f, size.y), Color.white);
        txt.alignment = TextAlignmentOptions.MidlineLeft;

        toggle.targetGraphic = bgImg;
        toggle.graphic = checkImg;
        return toggle;
    }
}
#endif
