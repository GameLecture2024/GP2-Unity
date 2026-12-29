using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class MiningGameHUDBuilderEditor : EditorWindow
{
    [MenuItem("Tools/Mining Game HUD/Build HUD Canvas")]
    public static void BuildHUDCanvas()
    {
        EnsureEventSystem();

        GameObject existing = GameObject.Find("HUD_Canvas");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        Sprite knobSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Sprite bgSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        Sprite uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // 1. Root Canvas
        GameObject canvasObj = new GameObject("HUD_Canvas");
        Undo.RegisterCreatedObjectUndo(canvasObj, "Build Mining Game HUD");

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();

        // 2. Build Regions
        BuildTopLeftGroup(canvasRect, knobSprite, bgSprite, uiSprite);
        BuildTopCenterResources(canvasRect, knobSprite, uiSprite);
        BuildTopRightGroup(canvasRect, knobSprite, bgSprite, uiSprite);
        BuildLootNotifications(canvasRect, knobSprite, bgSprite);
        BuildBottomLeftQuickSlots(canvasRect, knobSprite, bgSprite);
        BuildBottomCenterVitals(canvasRect, knobSprite, bgSprite);
        BuildBottomRightAction(canvasRect, knobSprite, uiSprite);

        Selection.activeGameObject = canvasObj;
        Debug.Log("[MiningGameHUDBuilder] HUD_Canvas 생성이 완료되었습니다.");
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    private static void BuildTopLeftGroup(Transform parent, Sprite knob, Sprite bg, Sprite uiSprite)
    {
        RectTransform group = CreateRect("TopLeft_Group", parent, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -18f), new Vector2(320f, 240f));

        // StatusIcon_Row
        RectTransform statusRow = CreateRect("StatusIcon_Row", group, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(288f, 38f));
        HorizontalLayoutGroup statusHlg = statusRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        statusHlg.spacing = 24f;
        statusHlg.childAlignment = TextAnchor.MiddleLeft;
        statusHlg.childControlWidth = false;
        statusHlg.childControlHeight = false;
        statusHlg.childForceExpandWidth = false;
        statusHlg.childForceExpandHeight = false;

        for (int i = 1; i <= 5; i++)
        {
            RectTransform slot = CreateRect($"Status_Slot_{i}", statusRow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(38f, 38f));
            AddImage(slot.gameObject, knob, Hex("#1C1C1C"), false);
            AddOutline(slot.gameObject, Hex("#595959"), 1.5f);
        }

        // UtilityIcon_Row
        RectTransform utilRow = CreateRect("UtilityIcon_Row", group, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -54f), new Vector2(180f, 42f));
        HorizontalLayoutGroup utilHlg = utilRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        utilHlg.spacing = 28f;
        utilHlg.childAlignment = TextAnchor.UpperLeft;
        utilHlg.childControlWidth = false;
        utilHlg.childControlHeight = false;
        utilHlg.childForceExpandWidth = false;
        utilHlg.childForceExpandHeight = false;

        CreateUtilityButton("Btn_Chat", utilRow, knob, false);
        RectTransform usersBtn = CreateUtilityButton("Btn_Users", utilRow, knob, true);
        CreateTMP("Txt_UserCount", usersBtn, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -2f), new Vector2(40f, 16f), "26", 12f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
        CreateUtilityButton("Btn_HideUI", utilRow, knob, false);

        // Chat_Window
        RectTransform chatWin = CreateRect("Chat_Window", group, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -108f), new Vector2(320f, 122f));
        Color chatBg = Hex("#0D0A08");
        chatBg.a = 0.55f;
        AddImage(chatWin.gameObject, bg, chatBg, false);
        AddOutline(chatWin.gameObject, Hex("#423529"), 1f);

        VerticalLayoutGroup chatVlg = chatWin.gameObject.AddComponent<VerticalLayoutGroup>();
        chatVlg.padding = new RectOffset(10, 10, 6, 6);
        chatVlg.spacing = 3f;
        chatVlg.childAlignment = TextAnchor.UpperLeft;
        chatVlg.childControlWidth = true;
        chatVlg.childControlHeight = false;
        chatVlg.childForceExpandWidth = true;
        chatVlg.childForceExpandHeight = false;

        string[] sampleLines = new string[]
        {
            "<color=#D9D9D9>광부 스플파이어에 오신 걸 환영합니다.</color>",
            "<color=#E68A8A>[전체]</color> 특모닝",
            "<color=#E68A8A>[전체]</color> 정해진시간에 들어오셔서 흑색돌 고렙 4호",
            "<color=#8AD48A>[친구]</color> ㅋㅋㅋ",
            "<color=#E68A8A>[전체]</color> 우와 ㅋㅋ"
        };

        for (int i = 0; i < sampleLines.Length; i++)
        {
            RectTransform lineRect = CreateRect($"Txt_ChatLine_{i + 1}", chatWin, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 19f));
            TextMeshProUGUI tmp = lineRect.gameObject.AddComponent<TextMeshProUGUI>();
            tmp.text = sampleLines[i];
            tmp.fontSize = 12f;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.overflowMode = TextOverflowModes.Truncate;
            tmp.richText = true;
            tmp.raycastTarget = false;
        }
    }

    private static RectTransform CreateUtilityButton(string name, Transform parent, Sprite sprite, bool isUsers)
    {
        RectTransform rect = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34f, 34f));
        Image img = AddImage(rect.gameObject, sprite, Color.white, true);
        Button btn = rect.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        return rect;
    }

    private static void BuildTopCenterResources(Transform parent, Sprite knob, Sprite uiSprite)
    {
        RectTransform group = CreateRect("TopCenter_Resources", parent, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(460f, 42f));
        HorizontalLayoutGroup hlg = group.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 18f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        CreateResourcePill("Pill_MiningPower", group, uiSprite, knob, 170f, Hex("#F5C956"), "채광력", "1");
        CreateResourcePill("Pill_Gold", group, uiSprite, knob, 120f, Hex("#F7D57C"), string.Empty, "0");
        CreateResourcePill("Pill_Gem", group, uiSprite, knob, 120f, Hex("#3DA5FF"), string.Empty, "0");
    }

    private static void CreateResourcePill(string name, Transform parent, Sprite pillSprite, Sprite iconSprite, float width, Color iconColor, string label, string initialValue)
    {
        RectTransform pill = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, 40f));
        Color panelColor = Hex("#1D1610");
        panelColor.a = 0.92f;
        AddImage(pill.gameObject, pillSprite, panelColor, false, Image.Type.Sliced);
        AddOutline(pill.gameObject, Hex("#6E5332"), 1.5f);

        RectTransform iconRect = CreateRect("Icon", pill, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(30f, 30f));
        Image iconImg = AddImage(iconRect.gameObject, iconSprite, iconColor, false);
        iconImg.preserveAspect = true;

        if (!string.IsNullOrEmpty(label))
        {
            CreateTMP("Txt_Label", pill, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(44f, 0f), new Vector2(60f, 30f), label, 15f, FontStyles.Bold, Hex("#F7D57C"), TextAlignmentOptions.MidlineLeft);
        }

        TextMeshProUGUI valTmp = CreateTMP("Txt_Value", pill, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-16f, 0f), new Vector2(64f, 30f), initialValue, 16f, FontStyles.Bold, Color.white, TextAlignmentOptions.MidlineRight);
        valTmp.margin = new Vector4(0f, 0f, 4f, 0f);
    }

    private static void BuildTopRightGroup(Transform parent, Sprite knob, Sprite bg, Sprite uiSprite)
    {
        RectTransform group = CreateRect("TopRight_Group", parent, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -18f), new Vector2(260f, 130f));

        // SystemButtons_Row
        RectTransform sysRow = CreateRect("SystemButtons_Row", group, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(150f, 36f));
        HorizontalLayoutGroup sysHlg = sysRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        sysHlg.spacing = 20f;
        sysHlg.childAlignment = TextAnchor.MiddleRight;
        sysHlg.childControlWidth = false;
        sysHlg.childControlHeight = false;

        string[] sysNames = { "Btn_More", "Btn_Friends", "Btn_Exit" };
        for (int i = 0; i < sysNames.Length; i++)
        {
            RectTransform btnRect = CreateRect(sysNames[i], sysRow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32f, 32f));
            Image img = AddImage(btnRect.gameObject, knob, Color.white, true);
            Button btn = btnRect.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
        }

        // Btn_QuestScroll
        RectTransform questRect = CreateRect("Btn_QuestScroll", group, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-184f, -52f), new Vector2(68f, 68f));
        Image questImg = AddImage(questRect.gameObject, knob, Hex("#2E1E0F"), true);
        AddOutline(questRect.gameObject, Hex("#F7D57C"), 3f);
        Button questBtn = questRect.gameObject.AddComponent<Button>();
        questBtn.targetGraphic = questImg;

        RectTransform scrollIcon = CreateRect("Img_ScrollIcon", questRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32f, 36f));
        AddImage(scrollIcon.gameObject, bg, Hex("#F5DEB3"), false, Image.Type.Sliced);

        // Panel_TimerDepth
        RectTransform tdPanel = CreateRect("Panel_TimerDepth", group, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, -52f), new Vector2(174f, 68f));
        Color panelDark = Hex("#1D1610");
        panelDark.a = 0.92f;
        AddImage(tdPanel.gameObject, bg, panelDark, false, Image.Type.Sliced);
        AddOutline(tdPanel.gameObject, Hex("#6E5332"), 1.5f);

        // Clock Icon + Txt_Timer
        RectTransform clockIcon = CreateRect("Icon_Clock", tdPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-42f, 12f), new Vector2(18f, 18f));
        AddImage(clockIcon.gameObject, knob, Hex("#F7D57C"), false);
        CreateTMP("Txt_Timer", tdPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-42f, -14f), new Vector2(64f, 24f), "00:15", 14f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

        // Depth Icon + Txt_Depth
        RectTransform depthIcon = CreateRect("Icon_Depth", tdPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, 12f), new Vector2(18f, 18f));
        AddImage(depthIcon.gameObject, uiSprite, Hex("#F7D57C"), false);
        CreateTMP("Txt_Depth", tdPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, -14f), new Vector2(56f, 24f), "2 m", 14f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

        // Depth_ProgressBar
        CreateSlider("Depth_ProgressBar", tdPanel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(72f, 0f), new Vector2(14f, 52f), Slider.Direction.TopToBottom, 0f, 100f, 30f, Hex("#1A130B"), Hex("#F5C942"), bg);
    }

    private static void BuildLootNotifications(Transform parent, Sprite knob, Sprite bg)
    {
        RectTransform group = CreateRect("LootNotification_Group", parent, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-250f, -10f), new Vector2(330f, 96f));
        VerticalLayoutGroup vlg = group.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 5f;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        string[] lootMessages = new string[]
        {
            "[광석] 사암 파편 1개 획득",
            "[광석] 예쁜 자갈돌 1개 획득",
            "[광석] 작은 돌멩이 1개 획득"
        };

        Color bannerColor = Hex("#3D2C1E");
        bannerColor.a = 0.85f;

        for (int i = 0; i < lootMessages.Length; i++)
        {
            RectTransform item = CreateRect($"LootBanner_Item_{i + 1}", group, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 28f));
            LayoutElement le = item.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 28f;

            AddImage(item.gameObject, bg, bannerColor, false, Image.Type.Sliced);
            AddOutline(item.gameObject, Hex("#705538"), 1f);
            item.gameObject.AddComponent<CanvasGroup>();

            RectTransform icon = CreateRect("Icon_Ore", item, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, 0f), new Vector2(20f, 20f));
            AddImage(icon.gameObject, knob, Hex("#C79E6B"), false);

            CreateTMP("Txt_LootMsg", item, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 0f), new Vector2(-40f, 24f), lootMessages[i], 13f, FontStyles.Bold, Color.white, TextAlignmentOptions.MidlineLeft);
        }
    }

    private static void BuildBottomLeftQuickSlots(Transform parent, Sprite knob, Sprite bg)
    {
        RectTransform group = CreateRect("BottomLeft_QuickSlots", parent, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(34f, 44f), new Vector2(328f, 82f));
        HorizontalLayoutGroup hlg = group.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;

        Color[] itemPlaceholderColors = { Hex("#B5834D"), Hex("#F7C85C"), Hex("#E85826"), Hex("#E63939") };

        for (int i = 1; i <= 4; i++)
        {
            RectTransform slot = CreateRect($"QuickSlot_{i}", group, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(76f, 82f));
            Image slotBg = AddImage(slot.gameObject, bg, Hex("#241911"), true, Image.Type.Sliced);
            AddOutline(slot.gameObject, Hex("#D9A84E"), 2.5f);
            Button btn = slot.gameObject.AddComponent<Button>();
            btn.targetGraphic = slotBg;

            RectTransform itemIcon = CreateRect("Img_ItemIcon", slot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f));
            Image iconImg = AddImage(itemIcon.gameObject, knob, itemPlaceholderColors[i - 1], false);
            iconImg.preserveAspect = true;

            RectTransform badge = CreateRect("Badge_Hotkey", slot, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-9f, -9f), new Vector2(20f, 20f));
            AddImage(badge.gameObject, knob, Hex("#D9A84E"), false);
            AddOutline(badge.gameObject, Hex("#4A310D"), 1.2f);
            CreateTMP("Txt_Hotkey", badge, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, i.ToString(), 11f, FontStyles.Bold, Hex("#241604"), TextAlignmentOptions.Center);

            CreateTMP("Txt_Quantity", slot, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-8f, 6f), new Vector2(40f, 22f), "0", 15f, FontStyles.Bold, Color.white, TextAlignmentOptions.BottomRight);
        }
    }

    private static void BuildBottomCenterVitals(Transform parent, Sprite knob, Sprite bg)
    {
        RectTransform group = CreateRect("BottomCenter_Vitals", parent, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 44f), new Vector2(540f, 116f));

        // Icon_ActiveBuff
        RectTransform buffIcon = CreateRect("Icon_ActiveBuff", group, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, 0f), new Vector2(28f, 28f));
        AddImage(buffIcon.gameObject, bg, Hex("#1D1826"), false, Image.Type.Sliced);
        AddOutline(buffIcon.gameObject, Hex("#8574A8"), 1.5f);

        // 1) Bar_HP (Placed BEFORE Gauge_TreasureChest so chest overlaps on top)
        RectTransform hpBar = CreateSlider("Bar_HP", group, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(262f, 30f), Slider.Direction.LeftToRight, 0f, 150f, 135f, Hex("#2B1212"), Hex("#D63C3C"), bg);
        AddOutline(hpBar.gameObject, Hex("#87663E"), 2f);
        CreateTMP("Txt_Label", hpBar, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(44f, 26f), "HP", 14f, FontStyles.Bold, Hex("#F7D57C"), TextAlignmentOptions.MidlineLeft);
        CreateTMP("Txt_Value", hpBar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(18f, 0f), new Vector2(140f, 26f), "135 / 150", 14f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

        // 2) Bar_Stamina (Placed BEFORE Gauge_TreasureChest so chest overlaps on top)
        RectTransform stamBar = CreateSlider("Bar_Stamina", group, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(262f, 30f), Slider.Direction.LeftToRight, 0f, 55f, 55f, Hex("#1B290D"), Hex("#8FD13B"), bg);
        AddOutline(stamBar.gameObject, Hex("#87663E"), 2f);
        CreateTMP("Txt_Label", stamBar, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(44f, 26f), "기력", 14f, FontStyles.Bold, Hex("#F7D57C"), TextAlignmentOptions.MidlineLeft);
        CreateTMP("Txt_Value", stamBar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(24f, 0f), new Vector2(140f, 26f), "55 / 55", 14f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);

        // 3) Gauge_TreasureChest (Placed LAST in Hierarchy to render above both bars)
        RectTransform chestGauge = CreateRect("Gauge_TreasureChest", group, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(78f, 78f));
        AddImage(chestGauge.gameObject, knob, Hex("#24170C"), false);
        AddOutline(chestGauge.gameObject, Hex("#F7D57C"), 3f);

        RectTransform chestImg = CreateRect("Img_Chest", chestGauge, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(36f, 28f));
        AddImage(chestImg.gameObject, bg, Hex("#9C5A25"), false, Image.Type.Sliced);
        AddOutline(chestImg.gameObject, Hex("#F7D57C"), 1.2f);

        CreateTMP("Txt_Percent", chestGauge, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -18f), new Vector2(68f, 22f), "10.00%", 13f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
    }

    private static void BuildBottomRightAction(Transform parent, Sprite knob, Sprite uiSprite)
    {
        RectTransform dashBtnRect = CreateRect("Btn_DashAction", parent, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-326f, 84f), new Vector2(88f, 88f));
        Image ringImg = AddImage(dashBtnRect.gameObject, knob, Hex("#1C140D"), true);
        AddOutline(dashBtnRect.gameObject, Hex("#F7D57C"), 3.5f);

        Button btn = dashBtnRect.gameObject.AddComponent<Button>();
        btn.targetGraphic = ringImg;
        btn.transition = Selectable.Transition.Animation;

        RectTransform dashIcon = CreateRect("Img_DashIcon", dashBtnRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(58f, 58f));
        AddImage(dashIcon.gameObject, knob, Hex("#7ED941"), false);

        RectTransform keycap = CreateRect("Badge_Keycap", dashBtnRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(52f, 20f));
        AddImage(keycap.gameObject, uiSprite, Hex("#8F6329"), false, Image.Type.Sliced);
        AddOutline(keycap.gameObject, Hex("#F7D57C"), 1.2f);
        CreateTMP("Txt_Keycap", keycap, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, "Shift", 12f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center);
    }

    // ==================== HELPER METHODS ====================

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;
        return rect;
    }

    private static Image AddImage(GameObject go, Sprite sprite, Color color, bool raycastTarget, Image.Type type = Image.Type.Simple)
    {
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.type = type;
        img.raycastTarget = raycastTarget;
        return img;
    }

    private static void AddOutline(GameObject go, Color color, float thickness)
    {
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(thickness, -thickness);
    }

    private static TextMeshProUGUI CreateTMP(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, string text, float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
    {
        RectTransform rect = CreateRect(name, parent, anchorMin, anchorMax, pivot, anchoredPos, sizeDelta);
        TextMeshProUGUI tmp = rect.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static RectTransform CreateSlider(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, Slider.Direction dir, float min, float max, float val, Color bgColor, Color fillColor, Sprite barSprite)
    {
        RectTransform sliderRect = CreateRect(name, parent, anchorMin, anchorMax, pivot, anchoredPos, sizeDelta);
        AddImage(sliderRect.gameObject, barSprite, bgColor, false, Image.Type.Sliced);

        RectTransform fillArea = CreateRect("Fill Area", sliderRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-6f, -6f));
        RectTransform fillRect = CreateRect("Fill", fillArea, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        AddImage(fillRect.gameObject, barSprite, fillColor, false, Image.Type.Sliced);

        Slider slider = sliderRect.gameObject.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.direction = dir;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = val;
        slider.fillRect = fillRect;

        return sliderRect;
    }

    private static Color Hex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color c))
        {
            return c;
        }
        return Color.white;
    }
}
