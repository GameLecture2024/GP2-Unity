#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using FishingClicker;

public class FishingBootstrapProjectBuilderEditor : EditorWindow
{
    private const string SceneFolder = "Assets/Scenes";

    [MenuItem("Tools/Fishing Clicker/Build All 5 Scenes (Bootstrap + 4 Scenes)")]
    public static void BuildAllScenes()
    {
        if (!Directory.Exists(SceneFolder))
        {
            Directory.CreateDirectory(SceneFolder);
            AssetDatabase.Refresh();
        }

        string p0 = BuildBootstrapScene();
        string p1 = BuildTitleScene();
        string p2 = BuildPlayScene();
        string p3 = BuildResultScene();
        string p4 = BuildShopScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(p0, true),
            new EditorBuildSettingsScene(p1, true),
            new EditorBuildSettingsScene(p2, true),
            new EditorBuildSettingsScene(p3, true),
            new EditorBuildSettingsScene(p4, true)
        };

        EditorSceneManager.OpenScene(p0);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[FishingClicker] Bootstrap 및 4개 씬(Title, Play, Result, Shop)과 Build Settings 구성이 완료되었습니다!");
    }

    private static string BuildBootstrapScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var dataGo = new GameObject("GameDataManager");
        dataGo.AddComponent<GameDataManager>();

        var inputGo = new GameObject("FishingInputManager");
        inputGo.AddComponent<FishingInputManager>();

        var flowGo = new GameObject("SceneFlowManager");
        flowGo.AddComponent<SceneFlowManager>();

        var runnerGo = new GameObject("BootstrapRunner");
        runnerGo.AddComponent<BootstrapRunner>();

        string path = $"{SceneFolder}/0_BootstrapScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildTitleScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.11f, 0.23f, 0.35f));
        CreateNewInputEventSystem();
        var canvas = CreateCanvas("TitleCanvas");

        CreateTMP(canvas.transform, "TitleText", "DEEP SEA CLICKER", new Vector2(0, 320), new Vector2(850, 160), 72, Color.white);
        var startBtn = CreateButton(canvas.transform, "StartButton", "게임 시작", new Vector2(0, -80), new Vector2(440, 110), new Color(0.18f, 0.55f, 0.34f), out _);

        var ctrlGo = new GameObject("TitleSceneController");
        var ctrl = ctrlGo.AddComponent<TitleSceneController>();
        SetPrivateField(ctrl, "startButton", startBtn);

        string path = $"{SceneFolder}/1_TitleScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildPlayScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.06f, 0.30f, 0.51f));
        CreateNewInputEventSystem();

        Sprite squareSprite = CreateSolidSprite();

        var water = new GameObject("WaterBackground");
        var waterSr = water.AddComponent<SpriteRenderer>();
        waterSr.sprite = squareSprite;
        waterSr.color = new Color(0.11f, 0.64f, 0.93f);
        water.transform.position = new Vector3(0f, -1.5f, 0f);
        water.transform.localScale = new Vector3(12f, 8f, 1f);

        var fisher = new GameObject("FisherVisual");
        var fisherSr = fisher.AddComponent<SpriteRenderer>();
        fisherSr.sprite = squareSprite;
        fisherSr.color = new Color(1.0f, 0.82f, 0.40f);
        fisher.transform.position = new Vector3(0f, 2.6f, 0f);
        fisher.transform.localScale = new Vector3(1.2f, 1.2f, 1f);

        var bobber = new GameObject("BobberVisual");
        var bobberSr = bobber.AddComponent<SpriteRenderer>();
        bobberSr.sprite = squareSprite;
        bobberSr.color = new Color(0.94f, 0.28f, 0.44f);
        bobber.transform.position = new Vector3(0f, -0.5f, 0f);
        bobber.transform.localScale = new Vector3(0.6f, 0.6f, 1f);

        var canvas = CreateCanvas("PlayCanvas");
        var timerTxt = CreateTMP(canvas.transform, "TimerText", "남은 시간: 15.0초", new Vector2(0, 820), new Vector2(650, 90), 52, Color.white);
        var fishTxt = CreateTMP(canvas.transform, "FishCountText", "이번 조업 물고기: 0마리", new Vector2(0, 720), new Vector2(700, 80), 44, Color.yellow);
        var logTxt = CreateTMP(canvas.transform, "CatchLogText", "화면을 좌클릭하여 낚시하세요!", new Vector2(0, -520), new Vector2(880, 100), 38, Color.white);

        var ctrlGo = new GameObject("PlaySceneController");
        var ctrl = ctrlGo.AddComponent<PlaySceneController>();
        SetPrivateField(ctrl, "timerText", timerTxt);
        SetPrivateField(ctrl, "fishCountText", fishTxt);
        SetPrivateField(ctrl, "catchLogText", logTxt);
        SetPrivateField(ctrl, "bobberTransform", bobber.transform);

        string path = $"{SceneFolder}/2_PlayScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildResultScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.09f, 0.14f, 0.28f));
        CreateNewInputEventSystem();
        var canvas = CreateCanvas("ResultCanvas");

        CreateTMP(canvas.transform, "ResultHeaderText", "조업 결과", new Vector2(0, 540), new Vector2(700, 120), 64, Color.white);
        var summaryTxt = CreateTMP(canvas.transform, "ResultSummaryText", "정산 내역", new Vector2(0, 180), new Vector2(880, 360), 40, Color.white);

        var shopBtn = CreateButton(canvas.transform, "ToShopButton", "상점으로 이동", new Vector2(0, -180), new Vector2(480, 110), new Color(0.88f, 0.48f, 0.37f), out _);
        var retryBtn = CreateButton(canvas.transform, "RetryButton", "바로 다시 낚시하기", new Vector2(0, -340), new Vector2(480, 110), new Color(0.24f, 0.25f, 0.36f), out _);

        var ctrlGo = new GameObject("ResultSceneController");
        var ctrl = ctrlGo.AddComponent<ResultSceneController>();
        SetPrivateField(ctrl, "summaryText", summaryTxt);
        SetPrivateField(ctrl, "toShopButton", shopBtn);
        SetPrivateField(ctrl, "retryButton", retryBtn);

        string path = $"{SceneFolder}/3_ResultScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildShopScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(new Color(0.12f, 0.25f, 0.41f));
        CreateNewInputEventSystem();
        var canvas = CreateCanvas("ShopCanvas");

        var statusTxt = CreateTMP(canvas.transform, "StatusText", "보유 골드: 0 G", new Vector2(0, 760), new Vector2(940, 180), 36, Color.white);
        var feedbackTxt = CreateTMP(canvas.transform, "FeedbackText", "물고기를 판매하고 장비를 강화하세요.", new Vector2(0, 600), new Vector2(900, 80), 34, Color.yellow);

        var sellBtn = CreateButton(canvas.transform, "SellAllFishButton", "보유 물고기 일괄 판매", new Vector2(0, 420), new Vector2(720, 110), new Color(0.96f, 0.64f, 0.38f), out var sellLbl);
        var timeBtn = CreateButton(canvas.transform, "UpgradeTimeButton", "조업 시간 연장 (+3초)", new Vector2(0, 220), new Vector2(720, 110), new Color(0.16f, 0.62f, 0.56f), out var timeLbl);
        var powerBtn = CreateButton(canvas.transform, "UpgradePowerButton", "낚싯대 파워 강화 (+1)", new Vector2(0, 60), new Vector2(720, 110), new Color(0.16f, 0.62f, 0.56f), out var powerLbl);
        var rareBtn = CreateButton(canvas.transform, "UpgradeRareButton", "희귀 미끼 강화 (+5%)", new Vector2(0, -100), new Vector2(720, 110), new Color(0.16f, 0.62f, 0.56f), out var rareLbl);
        var playBtn = CreateButton(canvas.transform, "NextPlayButton", "다시 낚시하러 가기", new Vector2(0, -380), new Vector2(520, 110), new Color(0.27f, 0.48f, 0.62f), out _);

        var ctrlGo = new GameObject("ShopSceneController");
        var ctrl = ctrlGo.AddComponent<ShopSceneController>();
        SetPrivateField(ctrl, "statusText", statusTxt);
        SetPrivateField(ctrl, "feedbackText", feedbackTxt);
        SetPrivateField(ctrl, "sellAllButton", sellBtn);
        SetPrivateField(ctrl, "upgradeTimeButton", timeBtn);
        SetPrivateField(ctrl, "upgradePowerButton", powerBtn);
        SetPrivateField(ctrl, "upgradeRareButton", rareBtn);
        SetPrivateField(ctrl, "nextPlayButton", playBtn);
        SetPrivateField(ctrl, "sellAllLabel", sellLbl);
        SetPrivateField(ctrl, "upgradeTimeLabel", timeLbl);
        SetPrivateField(ctrl, "upgradePowerLabel", powerLbl);
        SetPrivateField(ctrl, "upgradeRareLabel", rareLbl);

        string path = $"{SceneFolder}/4_ShopScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static void CreateCamera(Color bgColor)
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgColor;
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        camGo.transform.position = new Vector3(0f, 0f, -10f);
    }

    private static void CreateNewInputEventSystem()
    {
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateCanvas(string name)
    {
        var canvasGo = new GameObject(name);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static TextMeshProUGUI CreateTMP(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, float fontSize, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        return tmp;
    }

    private static Button CreateButton(Transform parent, string name, string labelText, Vector2 anchoredPos, Vector2 size, Color bgColor, out TextMeshProUGUI labelTmp)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = bgColor;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        labelTmp = CreateTMP(go.transform, name + "Text", labelText, Vector2.zero, size, 36, Color.white);
        var lblRect = labelTmp.GetComponent<RectTransform>();
        lblRect.anchorMin = Vector2.zero;
        lblRect.anchorMax = Vector2.one;
        lblRect.sizeDelta = Vector2.zero;

        return btn;
    }

    private static Sprite CreateSolidSprite()
    {
        Texture2D tex = new Texture2D(2, 2);
        tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(target, value);
        }
    }
}
#endif
