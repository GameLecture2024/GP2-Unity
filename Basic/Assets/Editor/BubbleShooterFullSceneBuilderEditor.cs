using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

public class BubbleShooterFullSceneBuilderEditor : EditorWindow
{
    [MenuItem("Tools/Bubble Shooter/Build Full Game Scene")]
    public static void BuildFullGameScene()
    {
        // 런타임 스크립트 컴파일 여부 확인
        System.Type managerType = System.Type.GetType("BubbleShooterGameManager, Assembly-CSharp");
        if (managerType == null)
        {
            Debug.LogError("[BubbleShooterFullSceneBuilder] 'BubbleShooterGameManager.cs'를 먼저 Assets/Scripts 폴더에 추가하고 컴파일이 완료된 후 실행해 주세요!");
            return;
        }

        // 1. EventSystem 확인 및 생성
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(esObj, "Create EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
        }

        // 기존 MainCanvas 제거 후 재생성
        GameObject existingCanvas = GameObject.Find("MainCanvas");
        if (existingCanvas != null)
        {
            Undo.DestroyObjectImmediate(existingCanvas);
        }

        // 2. MainCanvas 생성 (1080 x 1920 세로형 모바일 기준)
        GameObject canvasObj = new GameObject("MainCanvas");
        Undo.RegisterCreatedObjectUndo(canvasObj, "Build Full Bubble Shooter Scene");

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        Sprite circleSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Sprite rectSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // 3. Background_Panel (하늘, 언덕, 좌우 벽면)
        RectTransform bgPanel = CreateUIObject("Background_Panel", canvasObj.transform);
        SetStretch(bgPanel, 0, 0, 0, 0);
        Image bgImg = bgPanel.gameObject.AddComponent<Image>();
        bgImg.color = new Color32(45, 145, 235, 255);
        bgImg.raycastTarget = false;

        RectTransform hillRect = CreateUIObject("BottomHill_BG", bgPanel);
        hillRect.anchorMin = new Vector2(0f, 0f);
        hillRect.anchorMax = new Vector2(1f, 0f);
        hillRect.pivot = new Vector2(0.5f, 0f);
        hillRect.anchoredPosition = Vector2.zero;
        hillRect.sizeDelta = new Vector2(0f, 460f);
        Image hillImg = hillRect.gameObject.AddComponent<Image>();
        hillImg.color = new Color32(85, 195, 55, 255);
        hillImg.raycastTarget = false;

        RectTransform leftWall = CreateUIObject("LeftWall_UI", bgPanel);
        leftWall.anchorMin = new Vector2(0f, 0f);
        leftWall.anchorMax = new Vector2(0f, 1f);
        leftWall.pivot = new Vector2(0f, 0.5f);
        leftWall.offsetMin = new Vector2(0f, 0f);
        leftWall.offsetMax = new Vector2(40f, -140f);
        Image leftWallImg = leftWall.gameObject.AddComponent<Image>();
        leftWallImg.color = new Color32(210, 225, 245, 255);
        leftWallImg.raycastTarget = false;

        RectTransform rightWall = CreateUIObject("RightWall_UI", bgPanel);
        rightWall.anchorMin = new Vector2(1f, 0f);
        rightWall.anchorMax = new Vector2(1f, 1f);
        rightWall.pivot = new Vector2(1f, 0.5f);
        rightWall.offsetMin = new Vector2(-40f, 0f);
        rightWall.offsetMax = new Vector2(0f, -140f);
        Image rightWallImg = rightWall.gameObject.AddComponent<Image>();
        rightWallImg.color = new Color32(210, 225, 245, 255);
        rightWallImg.raycastTarget = false;

        // 4. TopHUD_Panel (상단 목표, 스테이지, 점수, 일시정지)
        RectTransform topHud = CreateUIObject("TopHUD_Panel", canvasObj.transform);
        topHud.anchorMin = new Vector2(0f, 1f);
        topHud.anchorMax = new Vector2(1f, 1f);
        topHud.pivot = new Vector2(0.5f, 1f);
        topHud.anchoredPosition = Vector2.zero;
        topHud.sizeDelta = new Vector2(0f, 140f);
        Image topHudImg = topHud.gameObject.AddComponent<Image>();
        topHudImg.color = new Color32(0, 0, 0, 128);

        // Goal_Group
        RectTransform goalGroup = CreateUIObject("Goal_Group", topHud);
        goalGroup.anchorMin = new Vector2(0f, 0.5f);
        goalGroup.anchorMax = new Vector2(0f, 0.5f);
        goalGroup.pivot = new Vector2(0.5f, 0.5f);
        goalGroup.anchoredPosition = new Vector2(170f, 0f);
        goalGroup.sizeDelta = new Vector2(280f, 100f);

        CreateLegacyText("Goal_Label", goalGroup, "클리어 목표", 24, TextAnchor.UpperLeft, Color.white, new Vector2(0f, 25f), new Vector2(260f, 40f));

        RectTransform starIcon = CreateUIObject("GoalStar_Icon", goalGroup);
        starIcon.anchoredPosition = new Vector2(-105f, -18f);
        starIcon.sizeDelta = new Vector2(46f, 46f);
        Image starImg = starIcon.gameObject.AddComponent<Image>();
        starImg.sprite = circleSprite;
        starImg.color = new Color32(80, 180, 255, 255);
        starImg.raycastTarget = false;

        CreateLegacyText("GoalScore_Text", goalGroup, "1000", 40, TextAnchor.MiddleLeft, Color.white, new Vector2(30f, -18f), new Vector2(200f, 55f), FontStyle.Bold);

        // Stage_Banner
        RectTransform stageBanner = CreateUIObject("Stage_Banner", topHud);
        stageBanner.anchorMin = new Vector2(0.5f, 0.5f);
        stageBanner.anchorMax = new Vector2(0.5f, 0.5f);
        stageBanner.pivot = new Vector2(0.5f, 0.5f);
        stageBanner.anchoredPosition = Vector2.zero;
        stageBanner.sizeDelta = new Vector2(320f, 88f);
        Image bannerImg = stageBanner.gameObject.AddComponent<Image>();
        bannerImg.sprite = rectSprite;
        bannerImg.type = Image.Type.Sliced;
        bannerImg.color = new Color32(245, 222, 179, 255);
        bannerImg.raycastTarget = false;

        CreateLegacyText("Stage_Text", stageBanner, "스테이지 1", 36, TextAnchor.MiddleCenter, new Color32(59, 36, 20, 255), Vector2.zero, new Vector2(300f, 80f), FontStyle.Bold);

        // CurrentScore_Text
        CreateLegacyText("CurrentScore_Text", topHud, "0", 46, TextAnchor.MiddleRight, Color.white, new Vector2(320f, 0f), new Vector2(220f, 80f), FontStyle.Bold);

        // Pause_Button
        RectTransform pauseBtnRect = CreateUIObject("Pause_Button", topHud);
        pauseBtnRect.anchorMin = new Vector2(1f, 0.5f);
        pauseBtnRect.anchorMax = new Vector2(1f, 0.5f);
        pauseBtnRect.pivot = new Vector2(0.5f, 0.5f);
        pauseBtnRect.anchoredPosition = new Vector2(-65f, 0f);
        pauseBtnRect.sizeDelta = new Vector2(90f, 90f);
        Image pauseImg = pauseBtnRect.gameObject.AddComponent<Image>();
        pauseImg.sprite = rectSprite;
        pauseImg.type = Image.Type.Sliced;
        pauseImg.color = new Color32(115, 210, 65, 255);
        pauseBtnRect.gameObject.AddComponent<Button>();
        CreateLegacyText("Pause_Icon", pauseBtnRect, "II", 40, TextAnchor.MiddleCenter, Color.white, Vector2.zero, new Vector2(80f, 80f), FontStyle.Bold);

        // 5. Playfield_Area (버블 그리드 + 런타임 매니저 부착)
        RectTransform playfield = CreateUIObject("Playfield_Area", canvasObj.transform);
        playfield.anchorMin = new Vector2(0.5f, 1f);
        playfield.anchorMax = new Vector2(0.5f, 1f);
        playfield.pivot = new Vector2(0.5f, 1f);
        playfield.anchoredPosition = new Vector2(0f, -140f);
        playfield.sizeDelta = new Vector2(1000f, 1480f);
        Image pfImg = playfield.gameObject.AddComponent<Image>();
        pfImg.color = new Color(1f, 1f, 1f, 0f);
        pfImg.raycastTarget = true;

        // 런타임 게임 매니저 컴포넌트 자동 부착
        playfield.gameObject.AddComponent(managerType);

        // BubbleGrid_Container
        RectTransform gridContainer = CreateUIObject("BubbleGrid_Container", playfield);
        gridContainer.anchorMin = new Vector2(0.5f, 1f);
        gridContainer.anchorMax = new Vector2(0.5f, 1f);
        gridContainer.pivot = new Vector2(0.5f, 1f);
        gridContainer.anchoredPosition = new Vector2(0f, -20f);
        gridContainer.sizeDelta = new Vector2(1000f, 1100f);

        BuildSampleHexBubbles(gridContainer, circleSprite);

        // ActiveBubble_Layer
        RectTransform activeLayer = CreateUIObject("ActiveBubble_Layer", playfield);
        SetStretch(activeLayer, 0, 0, 0, 0);

        // 6. BottomLauncher_Panel (하단 발사대 및 캐릭터 UI)
        RectTransform bottomPanel = CreateUIObject("BottomLauncher_Panel", canvasObj.transform);
        bottomPanel.anchorMin = new Vector2(0f, 0f);
        bottomPanel.anchorMax = new Vector2(1f, 0f);
        bottomPanel.pivot = new Vector2(0.5f, 0f);
        bottomPanel.anchoredPosition = Vector2.zero;
        bottomPanel.sizeDelta = new Vector2(0f, 340f);

        RectTransform groundBar = CreateUIObject("LauncherGround_UI", bottomPanel);
        groundBar.anchorMin = new Vector2(0.5f, 0f);
        groundBar.anchorMax = new Vector2(0.5f, 0f);
        groundBar.pivot = new Vector2(0.5f, 0f);
        groundBar.anchoredPosition = new Vector2(0f, 0f);
        groundBar.sizeDelta = new Vector2(960f, 130f);
        Image groundImg = groundBar.gameObject.AddComponent<Image>();
        groundImg.sprite = rectSprite;
        groundImg.type = Image.Type.Sliced;
        groundImg.color = new Color32(180, 110, 45, 255);
        groundImg.raycastTarget = false;

        // RemainingBubble_Sign
        RectTransform remainSign = CreateUIObject("RemainingBubble_Sign", bottomPanel);
        remainSign.anchorMin = new Vector2(0f, 0f);
        remainSign.anchorMax = new Vector2(0f, 0f);
        remainSign.pivot = new Vector2(0.5f, 0.5f);
        remainSign.anchoredPosition = new Vector2(230f, 250f);
        remainSign.sizeDelta = new Vector2(250f, 145f);
        remainSign.localEulerAngles = new Vector3(0f, 0f, 6f);
        Image signImg = remainSign.gameObject.AddComponent<Image>();
        signImg.sprite = rectSprite;
        signImg.type = Image.Type.Sliced;
        signImg.color = new Color32(245, 222, 175, 255);
        signImg.raycastTarget = false;

        CreateLegacyText("RemainLabel_Text", remainSign, "남은 버블", 26, TextAnchor.UpperCenter, new Color32(74, 37, 17, 255), new Vector2(0f, -15f), new Vector2(230f, 45f), FontStyle.Bold);
        CreateLegacyText("RemainCount_Text", remainSign, "25", 56, TextAnchor.LowerCenter, new Color32(74, 37, 17, 255), new Vector2(0f, 10f), new Vector2(230f, 75f), FontStyle.Bold);

        // SubCharacter_Image
        RectTransform subChar = CreateUIObject("SubCharacter_Image", bottomPanel);
        subChar.anchorMin = new Vector2(0f, 0f);
        subChar.anchorMax = new Vector2(0f, 0f);
        subChar.pivot = new Vector2(0.5f, 0.5f);
        subChar.anchoredPosition = new Vector2(250f, 130f);
        subChar.sizeDelta = new Vector2(150f, 140f);
        Image subCharImg = subChar.gameObject.AddComponent<Image>();
        subCharImg.sprite = rectSprite;
        subCharImg.color = new Color32(45, 165, 235, 255);
        subCharImg.raycastTarget = false;

        RectTransform nextBubble = CreateUIObject("NextBubble_Image", subChar);
        nextBubble.anchoredPosition = new Vector2(20f, -20f);
        nextBubble.sizeDelta = new Vector2(85f, 85f);
        Image nextBubbleImg = nextBubble.gameObject.AddComponent<Image>();
        nextBubbleImg.sprite = circleSprite;
        nextBubbleImg.color = new Color32(255, 105, 180, 255);
        nextBubbleImg.raycastTarget = false;

        // Swap_Button
        RectTransform swapBtn = CreateUIObject("Swap_Button", bottomPanel);
        swapBtn.anchorMin = new Vector2(0f, 0f);
        swapBtn.anchorMax = new Vector2(0f, 0f);
        swapBtn.pivot = new Vector2(0.5f, 0.5f);
        swapBtn.anchoredPosition = new Vector2(375f, 125f);
        swapBtn.sizeDelta = new Vector2(75f, 75f);
        Image swapImg = swapBtn.gameObject.AddComponent<Image>();
        swapImg.sprite = circleSprite;
        swapImg.color = new Color32(255, 145, 40, 255);
        swapBtn.gameObject.AddComponent<Button>();
        CreateLegacyText("Swap_Icon", swapBtn, "⇄", 38, TextAnchor.MiddleCenter, Color.white, Vector2.zero, new Vector2(70f, 70f), FontStyle.Bold);

        // MainLauncher_Root
        RectTransform mainLauncher = CreateUIObject("MainLauncher_Root", bottomPanel);
        mainLauncher.anchorMin = new Vector2(0.5f, 0f);
        mainLauncher.anchorMax = new Vector2(0.5f, 0f);
        mainLauncher.pivot = new Vector2(0.5f, 0.5f);
        mainLauncher.anchoredPosition = new Vector2(0f, 145f);
        mainLauncher.sizeDelta = new Vector2(170f, 160f);
        Image mainCharImg = mainLauncher.gameObject.AddComponent<Image>();
        mainCharImg.sprite = rectSprite;
        mainCharImg.color = new Color32(85, 200, 60, 255);
        mainCharImg.raycastTarget = false;

        // AimLine_UI
        RectTransform aimLine = CreateUIObject("AimLine_UI", mainLauncher);
        aimLine.anchorMin = new Vector2(0.5f, 0.5f);
        aimLine.anchorMax = new Vector2(0.5f, 0.5f);
        aimLine.pivot = new Vector2(0.5f, 0f);
        aimLine.anchoredPosition = new Vector2(0f, 20f);
        aimLine.sizeDelta = new Vector2(12f, 520f);
        Image aimImg = aimLine.gameObject.AddComponent<Image>();
        aimImg.color = new Color(1f, 1f, 1f, 0.55f);
        aimImg.raycastTarget = false;

        // CurrentBubble_Image
        RectTransform currentBubble = CreateUIObject("CurrentBubble_Image", mainLauncher);
        currentBubble.anchoredPosition = new Vector2(0f, 10f);
        currentBubble.sizeDelta = new Vector2(110f, 110f);
        Image curBubbleImg = currentBubble.gameObject.AddComponent<Image>();
        curBubbleImg.sprite = circleSprite;
        curBubbleImg.color = new Color32(255, 225, 45, 255);
        curBubbleImg.raycastTarget = false;

        Selection.activeGameObject = playfield.gameObject;
        Debug.Log("[BubbleShooterFullSceneBuilder] UI 씬 구성 및 BubbleShooterGameManager 연결 완료! 바로 Play 버튼을 눌러 테스트하세요.");
    }

    private static void BuildSampleHexBubbles(RectTransform container, Sprite circleSprite)
    {
        int[,] pattern = new int[,]
        {
            { 0, 1, 1, 0, 2, 2, 0, 1, 1 },
            { 1, 1, 1, 2, 2, 2, 1, 1, 1 },
            { 0, 1, 1, 0, 2, 2, 0, 1, 1 },
            { 0, 2, 2, 0, 3, 3, 0, 2, 2 },
            { 2, 2, 0, 3, 3, 3, 0, 2, 2 },
            { 1, 1, 0, 2, 2, 0, 0, 1, 1 },
            { 1, 1, 1, 2, 2, 2, 1, 1, 1 },
            { 3, 3, 3, 3, 3, 3, 3, 3, 3 }
        };

        float diameter = 110f;
        float rowHeight = 95f;
        float startX = 60f;
        float startY = -55f;

        for (int r = 0; r < pattern.GetLength(0); r++)
        {
            int cols = (r % 2 == 0) ? 9 : 8;
            float rowOffsetX = (r % 2 == 1) ? diameter * 0.5f : 0f;

            for (int c = 0; c < cols; c++)
            {
                int type = pattern[r, c];
                if (type == 0) continue;

                RectTransform bRect = CreateUIObject($"Bubble_{r}_{c}", container);
                bRect.anchorMin = new Vector2(0f, 1f);
                bRect.anchorMax = new Vector2(0f, 1f);
                bRect.pivot = new Vector2(0.5f, 0.5f);
                bRect.anchoredPosition = new Vector2(startX + rowOffsetX + (c * diameter), startY - (r * rowHeight));
                bRect.sizeDelta = new Vector2(diameter, diameter);

                Image img = bRect.gameObject.AddComponent<Image>();
                img.sprite = circleSprite;
                img.raycastTarget = false;

                switch (type)
                {
                    case 1: img.color = new Color32(255, 110, 185, 255); break; // Pink
                    case 2: img.color = new Color32(50, 175, 255, 255); break;  // Blue
                    case 3: img.color = new Color32(255, 225, 45, 255); break;  // Yellow
                }
            }
        }
    }

    private static RectTransform CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.AddComponent<RectTransform>();
    }

    private static void SetStretch(RectTransform rect, float left, float bottom, float right, float top)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }

    private static Text CreateLegacyText(string name, Transform parent, string content, int fontSize, TextAnchor alignment, Color color, Vector2 anchoredPos, Vector2 size, FontStyle style = FontStyle.Normal)
    {
        RectTransform rect = CreateUIObject(name, parent);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        Text txt = rect.gameObject.AddComponent<Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (txt.font == null) txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = color;
        txt.fontStyle = style;
        txt.raycastTarget = false;
        return txt;
    }
}
