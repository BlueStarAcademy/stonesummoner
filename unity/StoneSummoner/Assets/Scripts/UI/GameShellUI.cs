using System.Collections.Generic;
using StoneSummoner.Board;
using StoneSummoner.Combat;
using StoneSummoner.Core;
using StoneSummoner.Data;
using StoneSummoner.Home;
using StoneSummoner.Loop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    public sealed class GameShellUI : MonoBehaviour
    {
        enum HomeTab { Hub, Summon, Party, Enhance, Stages, Shop, Wish, Glory, Guild, Fusion, Dojo }

        Canvas canvas;
        RectTransform safeRoot;
        GameObject titlePanel;
        GameObject homePanel;
        GameObject battlePanel;
        GameObject endPanel;

        HomeTab homeTab = HomeTab.Hub;
        Transform homeBody;
        RectTransform homeStaticRoot;
        RectTransform homeFooter;
        UiScrollList homeList;
        Text homeTitle;
        readonly List<Button> navTabButtons = new List<Button>();
        readonly HomeTab[] navTabIds =
            { HomeTab.Hub, HomeTab.Summon, HomeTab.Party, HomeTab.Enhance, HomeTab.Stages };
        Text statusMsg;
        readonly List<GameObject> homeDynamic = new List<GameObject>();
        IslandMapPan islandPan;
        GameObject facilityOverlay;
        readonly Dictionary<IslandBuildingId, Text> buildingBubbles = new Dictionary<IslandBuildingId, Text>();

        // HUD chips
        Text goldText;
        Text crystalText;
        Text energyText;
        Text scrollText;

        // Battle
        Image battleBg;
        Text amplifyText;
        Text manaText;
        Image manaFill;
        Text battleLog;
        GameObject boardHost;
        readonly List<Image> cellImages = new List<Image>();
        readonly List<FighterSlot> enemySlots = new List<FighterSlot>();
        readonly List<FighterSlot> allySlots = new List<FighterSlot>();
        readonly Dictionary<string, int> lastUnitHp = new Dictionary<string, int>();
        readonly List<Image> skillIcons = new List<Image>();
        readonly List<Button> skillButtons = new List<Button>();
        readonly List<Text> skillLabels = new List<Text>();
        Button ultButton;
        int boardSize = 5;

        SummonRevealFX summonFx;
        BattleFX battleFx;

        sealed class FighterSlot
        {
            public GameObject Root;
            public RectTransform Rt;
            public Image Still;
            public Image Frame;
            public Image HpFill;
            public Image AtbFill;
            public Text NameText;
        }

        Text endTitle;
        Text endBody;

        public void Build()
        {
            MonsterCatalog.Ensure();
            StageCatalog.Ensure();
            EnsureEventSystem();
            canvas = CreateCanvas();
            safeRoot = CreateSafeRoot(canvas.transform);
            titlePanel = BuildTitle(safeRoot);
            homePanel = BuildHome(safeRoot);
            battlePanel = BuildBattle(safeRoot);
            endPanel = BuildEnd(safeRoot);

            summonFx = gameObject.AddComponent<SummonRevealFX>();
            summonFx.Init(safeRoot);

            GameLoop.Instance.StateChanged += OnState;
            OnState(GameLoop.Instance.State);
        }

        void OnDestroy()
        {
            if (GameLoop.Instance != null) GameLoop.Instance.StateChanged -= OnState;
        }

        void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        Canvas CreateCanvas()
        {
            var go = new GameObject("UICanvas");
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        RectTransform CreateSafeRoot(Transform parent)
        {
            var go = new GameObject("SafeArea", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            Stretch(rt);
            go.AddComponent<SafeAreaFitter>();
            return rt;
        }

        GameObject BuildTitle(Transform parent)
        {
            var panel = Panel("Title", parent, Palette.Shadow);
            var bg = ImageChild(panel.transform, "TitleBg");
            Stretch(bg.rectTransform);
            ArtSprites.Apply(bg, ArtSprites.HomeSky() ?? ArtSprites.Hub("hub-chamber-bg"), Palette.Shadow);

            var island = ImageChild(panel.transform, "TitleIsland");
            island.rectTransform.anchorMin = new Vector2(0.05f, 0.28f);
            island.rectTransform.anchorMax = new Vector2(0.95f, 0.78f);
            ArtSprites.Apply(island, ArtSprites.HomeIsland(), Palette.UiPanel);

            var name = Label(panel.transform, "StoneSummoner", 64, Palette.Accent, FontStyle.Bold);
            name.rectTransform.anchorMin = new Vector2(0.1f, 0.82f);
            name.rectTransform.anchorMax = new Vector2(0.9f, 0.94f);

            var login = Button(panel.transform, "시작", () => GameLoop.Instance.GoHome());
            UiLayout.SetAnchors(login.GetComponent<RectTransform>(), 0.12f, 0.06f, 0.88f, 0.16f);
            login.GetComponent<Image>().color = new Color(0.55f, 0.38f, 0.12f, 0.95f);
            return panel;
        }

        GameObject BuildHome(Transform parent)
        {
            var panel = Panel("Home", parent, Palette.Floor);

            // Fixed sky (does not pan) — painted island bg
            var sky = ImageChild(panel.transform, "Sky");
            Stretch(sky.rectTransform);
            ArtSprites.Apply(sky, ArtSprites.HomeSky() ?? ArtSprites.Hub("hub-chamber-bg"), Palette.Floor);
            sky.preserveAspect = false;
            sky.raycastTarget = false;

            // Map viewport (between HUD and bottom nav)
            var viewportGo = new GameObject("MapViewport", typeof(RectTransform), typeof(RectMask2D));
            viewportGo.transform.SetParent(panel.transform, false);
            var viewport = viewportGo.GetComponent<RectTransform>();
            viewport.anchorMin = new Vector2(0f, UiLayout.MapViewportBottom);
            viewport.anchorMax = new Vector2(1f, UiLayout.MapViewportTop);
            viewport.offsetMin = Vector2.zero;
            viewport.offsetMax = Vector2.zero;

            // Match home-island-tri PNG (1366×2048; same aspect as legacy 1867×2800 layout %)
            const float mapW = 1366f;
            const float mapH = 2048f;
            var contentGo = new GameObject("IslandMap", typeof(RectTransform), typeof(Image));
            contentGo.transform.SetParent(viewportGo.transform, false);
            var content = contentGo.GetComponent<RectTransform>();
            content.anchorMin = content.anchorMax = new Vector2(0.5f, 0.5f);
            content.pivot = new Vector2(0.5f, 0.5f);
            content.sizeDelta = new Vector2(mapW, mapH);
            content.anchoredPosition = Vector2.zero;
            content.localScale = Vector3.one;

            var islandArt = contentGo.GetComponent<Image>();
            islandArt.preserveAspect = false;
            islandArt.raycastTarget = true;
            ArtSprites.Apply(islandArt, ArtSprites.HomeIsland(), new Color(0.15f, 0.22f, 0.38f, 1f));
            islandArt.preserveAspect = false; // fill map rect exactly so % pads match paint

            islandPan = contentGo.AddComponent<IslandMapPan>();
            islandPan.Content = content;
            islandPan.Viewport = viewport;
            islandPan.MinZoom = 0.5f;
            islandPan.MaxZoom = 2.6f;

            // Spot size tracks map width (SW-style relative pads)
            var spotW = mapW * 0.118f;
            var spotH = spotW * 1.18f;

            buildingBubbles.Clear();
            foreach (var spot in IslandLayout.Spots)
            {
                var id = spot.Id;
                var go = new GameObject(spot.ArtStem, typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(contentGo.transform, false);
                var rt = go.GetComponent<RectTransform>();
                var nx = spot.XPct / 100f;
                var ny = spot.YPct / 100f;
                rt.anchorMin = rt.anchorMax = new Vector2(nx, 1f - ny);
                rt.pivot = new Vector2(0.5f, 0.12f);
                rt.sizeDelta = new Vector2(spotW, spotH);

                var hit = go.GetComponent<Image>();
                hit.color = new Color(1, 1, 1, 0.001f);
                hit.raycastTarget = true;

                var art = ImageChild(go.transform, "art");
                art.rectTransform.anchorMin = new Vector2(0.02f, 0.18f);
                art.rectTransform.anchorMax = new Vector2(0.98f, 1f);
                art.raycastTarget = false;
                ArtSprites.Apply(art, ArtSprites.Hub(spot.ArtStem), Palette.UiPanel);
                art.preserveAspect = true;

                var name = UiLayout.LabelAnchored(go.transform, spot.LabelKo, 24, Palette.UiText, FontStyle.Bold,
                    0f, 0f, 1f, 0.2f);
                name.raycastTarget = false;

                var bubble = UiLayout.LabelAnchored(go.transform, "", 22, Palette.Accent, FontStyle.Bold,
                    0.15f, 0.92f, 0.85f, 1.08f);
                bubble.raycastTarget = false;
                buildingBubbles[id] = bubble;

                go.GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (islandPan != null && islandPan.DidDrag) return;
                    OnIslandBuilding(id);
                });
            }

            // Top resource HUD
            var hud = new GameObject("HUD", typeof(RectTransform));
            hud.transform.SetParent(panel.transform, false);
            var hudRt = hud.GetComponent<RectTransform>();
            hudRt.anchorMin = new Vector2(0.03f, UiLayout.HudBottom);
            hudRt.anchorMax = new Vector2(0.97f, UiLayout.HudTop);
            hudRt.offsetMin = Vector2.zero;
            hudRt.offsetMax = Vector2.zero;
            goldText = ResChip(hud.transform, "gold", 0);
            crystalText = ResChip(hud.transform, "crystal", 1);
            energyText = ResChip(hud.transform, "energy", 2);
            scrollText = ResChip(hud.transform, "scroll", 3);

            statusMsg = UiLayout.LabelAnchored(panel.transform, "", 22, Palette.UiText, FontStyle.Normal,
                0.08f, 0.835f, 0.92f, 0.872f);

            // Soft facility overlay (keeps island visible behind light dim)
            facilityOverlay = new GameObject("FacilityOverlay", typeof(RectTransform), typeof(Image), typeof(Button));
            facilityOverlay.transform.SetParent(panel.transform, false);
            var foRt = facilityOverlay.GetComponent<RectTransform>();
            Stretch(foRt);
            facilityOverlay.GetComponent<Image>().color = UiLayout.ModalScrim;
            facilityOverlay.GetComponent<Button>().onClick.AddListener(CloseFacility);
            facilityOverlay.SetActive(false);

            var sheet = new GameObject("Sheet", typeof(RectTransform), typeof(Image));
            sheet.transform.SetParent(facilityOverlay.transform, false);
            var sheetRt = sheet.GetComponent<RectTransform>();
            UiLayout.SetAnchors(sheetRt, 0.04f, 0.12f, 0.96f, 0.86f);
            sheet.GetComponent<Image>().color = UiLayout.SheetFill;
            sheet.AddComponent<Button>().onClick.AddListener(() => { });

            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(sheet.transform, false);
            UiLayout.SetAnchors(header.GetComponent<RectTransform>(), 0f, 0.88f, 1f, 1f);
            header.GetComponent<Image>().color = new Color(0.12f, 0.1f, 0.18f, 0.55f);

            homeTitle = UiLayout.LabelAnchored(header.transform, "", 34, Palette.Accent, FontStyle.Bold,
                0.05f, 0.1f, 0.68f, 0.9f, TextAnchor.MiddleLeft);

            var close = Button(header.transform, "닫기", CloseFacility);
            UiLayout.SetAnchors(close.GetComponent<RectTransform>(), 0.68f, 0.12f, 0.96f, 0.88f);

            var footerGo = new GameObject("Footer", typeof(RectTransform));
            footerGo.transform.SetParent(sheet.transform, false);
            homeFooter = footerGo.GetComponent<RectTransform>();
            UiLayout.SetAnchors(homeFooter, 0.04f, 0.03f, 0.96f, 0.11f);

            var body = new GameObject("Body", typeof(RectTransform));
            body.transform.SetParent(sheet.transform, false);
            var brt = body.GetComponent<RectTransform>();
            UiLayout.SetAnchors(brt, 0.04f, 0.12f, 0.96f, 0.87f);
            homeBody = body.transform;

            homeList = new UiScrollList(homeBody);
            homeList.Scroll.gameObject.SetActive(false);

            var staticGo = new GameObject("StaticBody", typeof(RectTransform));
            staticGo.transform.SetParent(homeBody, false);
            homeStaticRoot = staticGo.GetComponent<RectTransform>();
            UiLayout.Stretch(homeStaticRoot);
            homeStaticRoot.gameObject.SetActive(false);

            var dock = new GameObject("NavDock", typeof(RectTransform), typeof(Image));
            dock.transform.SetParent(panel.transform, false);
            UiLayout.SetAnchors(dock.GetComponent<RectTransform>(), 0f, UiLayout.NavBottomMin, 1f, UiLayout.NavBottomMax);
            dock.GetComponent<Image>().color = UiLayout.DockFill;

            string[] tabs = { "섬", "소환", "파티", "강화", "출정" };
            navTabButtons.Clear();
            for (var i = 0; i < tabs.Length; i++)
            {
                var tab = navTabIds[i];
                var b = Button(dock.transform, tabs[i], () => OpenFacility(tab));
                var rt = b.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(i / 5f, 0.06f);
                rt.anchorMax = new Vector2((i + 1) / 5f, 0.94f);
                rt.offsetMin = new Vector2(6, 0);
                rt.offsetMax = new Vector2(-6, 0);
                b.GetComponent<Image>().color = UiLayout.NavIdle;
                navTabButtons.Add(b);
            }

            return panel;
        }

        System.Collections.IEnumerator FitIslandNextFrame()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            islandPan?.FitAndCenter(1.7f, 0.47f, 0.40f);
        }

        void CloseFacility()
        {
            homeTab = HomeTab.Hub;
            if (facilityOverlay != null) facilityOverlay.SetActive(false);
            ClearHomeDynamic();
            RefreshHomeHud();
            RefreshNavTabs();
        }

        void OpenFacility(HomeTab tab)
        {
            if (tab == HomeTab.Hub)
            {
                CloseFacility();
                return;
            }
            homeTab = tab;
            if (facilityOverlay != null) facilityOverlay.SetActive(true);
            RefreshNavTabs();
            RefreshHome();
        }

        void RefreshNavTabs()
        {
            for (var i = 0; i < navTabButtons.Count; i++)
            {
                var active = facilityOverlay != null && facilityOverlay.activeSelf && homeTab == navTabIds[i];
                navTabButtons[i].GetComponent<Image>().color = active ? UiLayout.NavActive : UiLayout.NavIdle;
            }
        }

        void OnIslandBuilding(IslandBuildingId id)
        {
            var island = GameDirector.Instance.Island;
            switch (id)
            {
                case IslandBuildingId.SummonHearth:
                case IslandBuildingId.Shop:
                    OpenFacility(id == IslandBuildingId.Shop ? HomeTab.Shop : HomeTab.Summon);
                    break;
                case IslandBuildingId.PowerCircle:
                    OpenFacility(HomeTab.Enhance);
                    break;
                case IslandBuildingId.Gateway:
                case IslandBuildingId.ChallengeTower:
                    OpenFacility(HomeTab.Stages);
                    break;
                case IslandBuildingId.Party:
                    OpenFacility(HomeTab.Party);
                    break;
                case IslandBuildingId.ManaPond:
                {
                    var n = island.CollectPond();
                    GameDirector.Instance.StatusMessage = n > 0 ? $"+{n}" : "";
                    RefreshHomeHud();
                    break;
                }
                case IslandBuildingId.CrystalMine:
                {
                    var n = island.CollectMine();
                    GameDirector.Instance.StatusMessage = n > 0 ? $"+{n}" : "";
                    RefreshHomeHud();
                    break;
                }
                case IslandBuildingId.Wish:
                    OpenFacility(HomeTab.Wish);
                    break;
                case IslandBuildingId.Dojo:
                    OpenFacility(HomeTab.Dojo);
                    break;
                case IslandBuildingId.Glory:
                    OpenFacility(HomeTab.Glory);
                    break;
                case IslandBuildingId.Guild:
                    OpenFacility(HomeTab.Guild);
                    break;
                case IslandBuildingId.Fusion:
                    OpenFacility(HomeTab.Fusion);
                    break;
            }
        }

        Text ResChip(Transform parent, string resStem, int index)
        {
            var iconStem = resStem == "scroll" ? "scroll-mystic" : resStem;
            var go = new GameObject(resStem, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(index * 0.25f, 0.08f);
            rt.anchorMax = new Vector2((index + 1) * 0.25f, 0.92f);
            rt.offsetMin = new Vector2(6, 0);
            rt.offsetMax = new Vector2(-6, 0);
            go.GetComponent<Image>().color = UiLayout.ChipFill;

            var ico = ImageChild(go.transform, "ico");
            UiLayout.SetAnchors(ico.rectTransform, 0.06f, 0.18f, 0.34f, 0.82f);
            ArtSprites.Apply(ico, ArtSprites.Res(iconStem), Palette.Accent);

            var t = UiLayout.LabelAnchored(go.transform, "0", 24, Palette.UiText, FontStyle.Bold,
                0.36f, 0f, 0.96f, 1f, TextAnchor.MiddleLeft);
            return t;
        }

        GameObject BuildBattle(Transform parent)
        {
            var panel = Panel("Battle", parent, Palette.Floor);
            battleBg = ImageChild(panel.transform, "BattleBg");
            Stretch(battleBg.rectTransform);
            battleBg.preserveAspect = false;
            battleBg.color = Color.white;
            battleBg.raycastTarget = false;

            // Subtle top/bottom vignette so units & HUD read cleanly over painted BG
            var topBar = new GameObject("TopHud", typeof(RectTransform), typeof(Image));
            topBar.transform.SetParent(panel.transform, false);
            var topRt = topBar.GetComponent<RectTransform>();
            topRt.anchorMin = new Vector2(0.03f, 0.92f);
            topRt.anchorMax = new Vector2(0.97f, 0.985f);
            topRt.offsetMin = Vector2.zero;
            topRt.offsetMax = Vector2.zero;
            topBar.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.08f, 0.65f);

            amplifyText = Label(topBar.transform, "Amp 1.00", 26, Palette.Accent, FontStyle.Bold);
            amplifyText.alignment = TextAnchor.MiddleLeft;
            amplifyText.rectTransform.anchorMin = new Vector2(0.03f, 0f);
            amplifyText.rectTransform.anchorMax = new Vector2(0.55f, 1f);
            amplifyText.rectTransform.offsetMin = Vector2.zero;
            amplifyText.rectTransform.offsetMax = Vector2.zero;

            // Mana gauge in top right
            var manaBg = new GameObject("ManaBar", typeof(RectTransform), typeof(Image));
            manaBg.transform.SetParent(topBar.transform, false);
            var mRt = manaBg.GetComponent<RectTransform>();
            mRt.anchorMin = new Vector2(0.58f, 0.22f);
            mRt.anchorMax = new Vector2(0.97f, 0.78f);
            mRt.offsetMin = Vector2.zero;
            mRt.offsetMax = Vector2.zero;
            manaBg.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.22f, 0.9f);

            var manaFillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            manaFillGo.transform.SetParent(manaBg.transform, false);
            manaFill = manaFillGo.GetComponent<Image>();
            manaFill.color = new Color(0.32f, 0.72f, 1f, 0.95f);
            var mfRt = manaFill.rectTransform;
            mfRt.anchorMin = Vector2.zero;
            mfRt.anchorMax = new Vector2(0f, 1f);
            mfRt.offsetMin = Vector2.zero;
            mfRt.offsetMax = Vector2.zero;

            manaText = Label(manaBg.transform, "마나 0/100", 20, Palette.UiText, FontStyle.Bold);
            Stretch(manaText.rectTransform);

            // Enemy lineup (top arena)
            enemySlots.Clear();
            var enemyRow = new GameObject("Enemies", typeof(RectTransform));
            enemyRow.transform.SetParent(panel.transform, false);
            var erRt = enemyRow.GetComponent<RectTransform>();
            erRt.anchorMin = new Vector2(0.03f, 0.73f);
            erRt.anchorMax = new Vector2(0.97f, 0.91f);
            erRt.offsetMin = Vector2.zero;
            erRt.offsetMax = Vector2.zero;
            for (var i = 0; i < 4; i++)
                enemySlots.Add(BuildFighterSlot(enemyRow.transform, i, false));

            battleLog = Label(panel.transform, "", 22, Palette.Accent, FontStyle.Bold);
            battleLog.rectTransform.anchorMin = new Vector2(0.05f, 0.69f);
            battleLog.rectTransform.anchorMax = new Vector2(0.95f, 0.73f);
            battleLog.rectTransform.offsetMin = Vector2.zero;
            battleLog.rectTransform.offsetMax = Vector2.zero;

            // Center magic circle board
            var circleBg = ImageChild(panel.transform, "BoardCircle");
            circleBg.rectTransform.anchorMin = new Vector2(0.08f, 0.31f);
            circleBg.rectTransform.anchorMax = new Vector2(0.92f, 0.69f);
            circleBg.rectTransform.offsetMin = Vector2.zero;
            circleBg.rectTransform.offsetMax = Vector2.zero;
            circleBg.raycastTarget = false;
            ArtSprites.Apply(circleBg, ArtSprites.Hub("forge-circle"), new Color(0.15f, 0.12f, 0.24f, 0.35f));
            circleBg.color = new Color(1f, 0.92f, 0.75f, 0.45f);

            boardHost = new GameObject("Board", typeof(RectTransform));
            boardHost.transform.SetParent(circleBg.transform, false);
            var boardRt = boardHost.GetComponent<RectTransform>();
            UiLayout.SetAnchors(boardRt, 0.08f, 0.08f, 0.92f, 0.92f);
            RebuildBoard(5);

            // Ally lineup (bottom arena)
            allySlots.Clear();
            var allyRow = new GameObject("Allies", typeof(RectTransform));
            allyRow.transform.SetParent(panel.transform, false);
            var arRt = allyRow.GetComponent<RectTransform>();
            arRt.anchorMin = new Vector2(0.03f, 0.13f);
            arRt.anchorMax = new Vector2(0.97f, 0.31f);
            arRt.offsetMin = Vector2.zero;
            arRt.offsetMax = Vector2.zero;
            for (var i = 0; i < 4; i++)
                allySlots.Add(BuildFighterSlot(allyRow.transform, i, true));

            // Skill bar + Jinmun ult (bottom dock)
            var skillBar = new GameObject("SkillBar", typeof(RectTransform));
            skillBar.transform.SetParent(panel.transform, false);
            var sRt = skillBar.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.03f, 0.025f);
            sRt.anchorMax = new Vector2(0.73f, 0.125f);
            sRt.offsetMin = Vector2.zero;
            sRt.offsetMax = Vector2.zero;
            skillButtons.Clear();
            skillLabels.Clear();
            skillIcons.Clear();
            for (var i = 0; i < 3; i++)
            {
                var idx = i;
                var btn = Button(skillBar.transform, "", () =>
                {
                    GameDirector.Instance.Battle?.TryUseSkill(idx);
                    RefreshBattle();
                });
                var brt = btn.GetComponent<RectTransform>();
                brt.anchorMin = new Vector2(i / 3f, 0);
                brt.anchorMax = new Vector2((i + 1) / 3f, 1);
                brt.offsetMin = new Vector2(5, 0);
                brt.offsetMax = new Vector2(-5, 0);

                var ico = ImageChild(btn.transform, "SkillIco");
                ico.rectTransform.anchorMin = new Vector2(0.06f, 0.12f);
                ico.rectTransform.anchorMax = new Vector2(0.42f, 0.88f);
                skillIcons.Add(ico);

                var lab = Label(btn.transform, $"S{i + 1}", 20, Palette.UiText, FontStyle.Bold);
                lab.rectTransform.anchorMin = new Vector2(0.44f, 0.08f);
                lab.rectTransform.anchorMax = new Vector2(0.96f, 0.92f);
                skillButtons.Add(btn);
                skillLabels.Add(lab);
            }

            ultButton = Button(panel.transform, "진문", () =>
            {
                if (GameDirector.Instance.Battle != null && GameDirector.Instance.Battle.TrySummonerUlt())
                {
                    battleFx?.Flash(new Color(1f, 0.85f, 0.3f, 0.72f), 0.35f);
                    battleFx?.ScreenShake(22f, 0.30f);
                }
                RefreshBattle();
            });
            var urt = ultButton.GetComponent<RectTransform>();
            urt.anchorMin = new Vector2(0.74f, 0.025f);
            urt.anchorMax = new Vector2(0.97f, 0.125f);
            urt.offsetMin = Vector2.zero;
            urt.offsetMax = Vector2.zero;
            ultButton.GetComponent<Image>().color = new Color(0.55f, 0.38f, 0.12f, 0.95f);

            battleFx = gameObject.AddComponent<BattleFX>();
            battleFx.Init(panel.GetComponent<RectTransform>(), panel.transform);

            return panel;
        }

        FighterSlot BuildFighterSlot(Transform parent, int index, bool ally)
        {
            var root = new GameObject($"slot_{index}", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(parent, false);
            var rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(index * 0.25f, 0f);
            rt.anchorMax = new Vector2((index + 1) * 0.25f, 1f);
            rt.offsetMin = new Vector2(5, 4);
            rt.offsetMax = new Vector2(-5, -4);
            var frame = root.GetComponent<Image>();
            frame.color = new Color(0.05f, 0.04f, 0.1f, 0.45f);

            var still = ImageChild(root.transform, "Still");
            still.rectTransform.anchorMin = new Vector2(0.04f, 0.24f);
            still.rectTransform.anchorMax = new Vector2(0.96f, 0.98f);
            still.rectTransform.offsetMin = Vector2.zero;
            still.rectTransform.offsetMax = Vector2.zero;
            still.raycastTarget = false;

            var name = Label(root.transform, "", 18, Palette.UiText, FontStyle.Bold);
            name.rectTransform.anchorMin = new Vector2(0.04f, 0.14f);
            name.rectTransform.anchorMax = new Vector2(0.96f, 0.25f);
            name.rectTransform.offsetMin = Vector2.zero;
            name.rectTransform.offsetMax = Vector2.zero;

            var hpBg = new GameObject("HpBg", typeof(RectTransform), typeof(Image));
            hpBg.transform.SetParent(root.transform, false);
            var hbr = hpBg.GetComponent<RectTransform>();
            hbr.anchorMin = new Vector2(0.06f, 0.08f);
            hbr.anchorMax = new Vector2(0.94f, 0.14f);
            hbr.offsetMin = Vector2.zero;
            hbr.offsetMax = Vector2.zero;
            hpBg.GetComponent<Image>().color = new Color(0.12f, 0.06f, 0.08f, 0.9f);

            var hpFillGo = new GameObject("HpFill", typeof(RectTransform), typeof(Image));
            hpFillGo.transform.SetParent(hpBg.transform, false);
            var hpFill = hpFillGo.GetComponent<Image>();
            hpFill.color = ally ? Palette.Heal : Palette.Danger;
            hpFill.rectTransform.anchorMin = Vector2.zero;
            hpFill.rectTransform.anchorMax = Vector2.one;
            hpFill.rectTransform.offsetMin = Vector2.zero;
            hpFill.rectTransform.offsetMax = Vector2.zero;

            var atbBg = new GameObject("AtbBg", typeof(RectTransform), typeof(Image));
            atbBg.transform.SetParent(root.transform, false);
            var abr = atbBg.GetComponent<RectTransform>();
            abr.anchorMin = new Vector2(0.06f, 0.03f);
            abr.anchorMax = new Vector2(0.94f, 0.07f);
            abr.offsetMin = Vector2.zero;
            abr.offsetMax = Vector2.zero;
            atbBg.GetComponent<Image>().color = new Color(0.08f, 0.1f, 0.18f, 0.9f);

            var atbFillGo = new GameObject("AtbFill", typeof(RectTransform), typeof(Image));
            atbFillGo.transform.SetParent(atbBg.transform, false);
            var atbFill = atbFillGo.GetComponent<Image>();
            atbFill.color = new Color(0.35f, 0.78f, 1f, 0.95f);
            atbFill.rectTransform.anchorMin = Vector2.zero;
            atbFill.rectTransform.anchorMax = new Vector2(0f, 1f);
            atbFill.rectTransform.offsetMin = Vector2.zero;
            atbFill.rectTransform.offsetMax = Vector2.zero;

            return new FighterSlot
            {
                Root = root,
                Rt = rt,
                Still = still,
                Frame = frame,
                HpFill = hpFill,
                AtbFill = atbFill,
                NameText = name
            };
        }

        void RebuildBoard(int size)
        {
            boardSize = size;
            foreach (Transform c in boardHost.transform) Destroy(c.gameObject);
            cellImages.Clear();
            for (var y = 0; y < boardSize; y++)
            for (var x = 0; x < boardSize; x++)
            {
                var ix = x;
                var iy = y;
                var cell = new GameObject($"c{x}_{y}", typeof(RectTransform), typeof(Image), typeof(Button));
                cell.transform.SetParent(boardHost.transform, false);
                var rt = cell.GetComponent<RectTransform>();
                var step = 1f / boardSize;
                rt.anchorMin = new Vector2(ix * step, 1f - (iy + 1) * step);
                rt.anchorMax = new Vector2((ix + 1) * step, 1f - iy * step);
                rt.offsetMin = new Vector2(3, 3);
                rt.offsetMax = new Vector2(-3, -3);
                var img = cell.GetComponent<Image>();
                img.color = Palette.Board;
                cell.GetComponent<Button>().onClick.AddListener(() => OnCell(ix, iy));
                cellImages.Add(img);
            }
        }

        GameObject BuildEnd(Transform parent)
        {
            var panel = Panel("End", parent, UiLayout.ModalScrim);
            var card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(panel.transform, false);
            UiLayout.SetAnchors(card.GetComponent<RectTransform>(), 0.08f, 0.28f, 0.92f, 0.78f);
            card.GetComponent<Image>().color = UiLayout.SheetFill;

            endTitle = UiLayout.LabelAnchored(card.transform, "", 52, Palette.Accent, FontStyle.Bold,
                0.06f, 0.72f, 0.94f, 0.96f);
            endBody = UiLayout.LabelAnchored(card.transform, "", 26, Palette.UiText, FontStyle.Normal,
                0.08f, 0.42f, 0.92f, 0.7f);

            var homeBtn = Button(card.transform, "홈", () => GameDirector.Instance.ReturnHome());
            UiLayout.SetAnchors(homeBtn.GetComponent<RectTransform>(), 0.1f, 0.22f, 0.9f, 0.38f);

            var retryBtn = Button(card.transform, "재전투", () => GameDirector.Instance.RestartBattleFromResult());
            UiLayout.SetAnchors(retryBtn.GetComponent<RectTransform>(), 0.1f, 0.05f, 0.9f, 0.2f);
            return panel;
        }

        void OnCell(int x, int y)
        {
            var battle = GameDirector.Instance.Battle;
            if (battle == null || battle.Finished || battle.WaitingForSkill) return;
            battle.TryPlayerPlace(new Point(x, y));
            RefreshBattle();
        }

        void OnState(RunState state)
        {
            titlePanel.SetActive(state == RunState.Title);
            homePanel.SetActive(state == RunState.Home);
            battlePanel.SetActive(state == RunState.Battle);
            endPanel.SetActive(state == RunState.Won || state == RunState.Lost);
            if (state == RunState.Home)
            {
                CloseFacility();
                RefreshHomeHud();
                StartCoroutine(FitIslandNextFrame());
            }
            if (state == RunState.Battle)
            {
                lastUnitHp.Clear();
                if (GameDirector.Instance.Battle != null)
                {
                    GameDirector.Instance.Battle.Changed += RefreshBattle;
                    if (GameDirector.Instance.Battle.Board.Size != boardSize)
                        RebuildBoard(GameDirector.Instance.Battle.Board.Size);
                }
                RefreshBattle();
            }
            if (state == RunState.Won || state == RunState.Lost)
            {
                endTitle.text = state == RunState.Won ? "승리" : "패배";
                endTitle.color = state == RunState.Won ? Palette.Heal : Palette.Danger;
                var b = GameDirector.Instance.Battle;
                var island = GameDirector.Instance.Island;
                var stageName = GameDirector.Instance.CurrentStage?.name ?? "";
                endBody.text = b == null
                    ? ""
                    : $"{stageName}\nAmp {b.Amplify:0.00} · 포획 {b.AllyCaptures}\n골드 {island.Gold} · 스크롤 {island.Roster.Scrolls}";
            }
        }

        void ClearHomeDynamic()
        {
            foreach (var go in homeDynamic)
                if (go != null) Destroy(go);
            homeDynamic.Clear();
            if (homeList?.Content != null)
            {
                for (var i = homeList.Content.childCount - 1; i >= 0; i--)
                    Destroy(homeList.Content.GetChild(i).gameObject);
            }
            if (homeStaticRoot != null)
            {
                for (var i = homeStaticRoot.childCount - 1; i >= 0; i--)
                    Destroy(homeStaticRoot.GetChild(i).gameObject);
            }
            if (homeFooter != null)
            {
                for (var i = homeFooter.childCount - 1; i >= 0; i--)
                    Destroy(homeFooter.GetChild(i).gameObject);
                homeFooter.gameObject.SetActive(false);
            }
            if (homeList != null) homeList.Scroll.gameObject.SetActive(false);
            if (homeStaticRoot != null) homeStaticRoot.gameObject.SetActive(false);
        }

        void SetSheetListMode(bool list)
        {
            if (homeList != null) homeList.Scroll.gameObject.SetActive(list);
            if (homeStaticRoot != null) homeStaticRoot.gameObject.SetActive(!list);
            if (homeFooter != null) homeFooter.gameObject.SetActive(!list);
        }

        void RefreshHomeHud()
        {
            var island = GameDirector.Instance.Island;
            island.TickProduction();
            goldText.text = island.Gold.ToString();
            crystalText.text = island.Crystal.ToString();
            energyText.text = $"{island.Energy}/{island.EnergyMax}";
            scrollText.text = island.Roster.Scrolls.ToString();
            statusMsg.text = GameDirector.Instance.StatusMessage ?? "";

            if (buildingBubbles.TryGetValue(IslandBuildingId.ManaPond, out var pondBubble))
            {
                var n = Mathf.FloorToInt(island.PondStored);
                pondBubble.text = n > 0 ? n.ToString() : "";
            }
            if (buildingBubbles.TryGetValue(IslandBuildingId.CrystalMine, out var mineBubble))
            {
                var n = Mathf.FloorToInt(island.MineStored);
                mineBubble.text = n > 0 ? n.ToString() : "";
            }
        }

        void RefreshHome()
        {
            RefreshHomeHud();
            if (homeTab == HomeTab.Hub || facilityOverlay == null || !facilityOverlay.activeSelf)
            {
                ClearHomeDynamic();
                return;
            }

            ClearHomeDynamic();
            var island = GameDirector.Instance.Island;
            RefreshNavTabs();
            switch (homeTab)
            {
                case HomeTab.Summon:
                case HomeTab.Shop:
                    FillSummon(island);
                    break;
                case HomeTab.Party: FillParty(island); break;
                case HomeTab.Enhance: FillEnhance(island); break;
                case HomeTab.Stages:
                case HomeTab.Dojo:
                    FillStages(island);
                    break;
                case HomeTab.Wish: FillWish(island); break;
                case HomeTab.Glory: FillSimpleSheet("영광 광장", "bldg-glory"); break;
                case HomeTab.Guild: FillSimpleSheet("길드", "bldg-guild"); break;
                case HomeTab.Fusion: FillSimpleSheet("융합의 별", "bldg-fusion"); break;
            }
        }

        void FillSimpleSheet(string title, string artStem)
        {
            homeTitle.text = title;
            SetSheetListMode(false);
            homeFooter.gameObject.SetActive(false);
            var art = ImageChild(homeStaticRoot, "art");
            homeDynamic.Add(art.gameObject);
            UiLayout.SetAnchors(art.rectTransform, 0.12f, 0.08f, 0.88f, 0.96f);
            ArtSprites.Apply(art, ArtSprites.Hub(artStem), Palette.UiPanel);
        }

        void FillWish(IslandState island)
        {
            homeTitle.text = "소원의 사당";
            SetSheetListMode(false);
            homeFooter.gameObject.SetActive(true);
            var art = ImageChild(homeStaticRoot, "art");
            homeDynamic.Add(art.gameObject);
            UiLayout.SetAnchors(art.rectTransform, 0.12f, 0.12f, 0.88f, 0.98f);
            ArtSprites.Apply(art, ArtSprites.Hub("bldg-wish"), Palette.UiPanel);

            var wish = Button(homeFooter, "소원", () =>
            {
                GameDirector.Instance.StatusMessage = island.TryWish() ? "+200 · +1" : "";
                RefreshHome();
            });
            homeDynamic.Add(wish.gameObject);
            PlaceFooterAction(wish.GetComponent<RectTransform>(), 0, 1);
        }

        void FillSummon(IslandState island)
        {
            homeTitle.text = homeTab == HomeTab.Shop ? "상점" : "소환";
            SetSheetListMode(false);
            homeFooter.gameObject.SetActive(true);
            var preview = ImageChild(homeStaticRoot, "preview");
            homeDynamic.Add(preview.gameObject);
            UiLayout.SetAnchors(preview.rectTransform, 0.1f, 0.06f, 0.9f, 0.98f);
            var last = island.Roster.Owned.Count > 0 ? island.Roster.Owned[island.Roster.Owned.Count - 1] : null;
            ArtSprites.Apply(preview,
                homeTab == HomeTab.Shop
                    ? ArtSprites.Hub("bldg-shop")
                    : (last != null ? ArtSprites.Portrait(last.Def.ArtKey) : ArtSprites.Hub("bldg-summon")),
                Palette.UiPanel);

            var buy = Button(homeFooter, "", () =>
            {
                GameDirector.Instance.StatusMessage = GameDirector.Instance.TryBuyScroll();
                RefreshHome();
            });
            homeDynamic.Add(buy.gameObject);
            var buySlots = homeTab == HomeTab.Shop ? 1 : 2;
            PlaceFooterAction(buy.GetComponent<RectTransform>(), 0, buySlots);
            DecorateCostButton(buy, "스크롤", "gold", IslandState.ScrollGoldCost);

            if (homeTab == HomeTab.Shop) return;

            var sum = Button(homeFooter, "", () =>
            {
                var before = island.Roster.Owned.Count;
                GameDirector.Instance.StatusMessage = GameDirector.Instance.TrySummon();
                if (island.Roster.Owned.Count > before && summonFx != null)
                {
                    var summoned = island.Roster.Owned[island.Roster.Owned.Count - 1];
                    summonFx.Play(summoned, RefreshHome);
                }
                RefreshHome();
            });
            homeDynamic.Add(sum.gameObject);
            PlaceFooterAction(sum.GetComponent<RectTransform>(), 1, 2);
            DecorateCostButton(sum, "소환", "scroll", 1);
        }

        void FillParty(IslandState island)
        {
            homeTitle.text = "파티";
            SetSheetListMode(true);
            foreach (var m in island.Roster.Owned)
            {
                var uid = m.Uid;
                var rowRt = homeList.AddRow(uid);
                homeDynamic.Add(rowRt.gameObject);
                var row = rowRt.gameObject;
                var inParty = island.Roster.PartyUids.Contains(uid);
                row.GetComponent<Image>().color = inParty ? UiLayout.RowParty : UiLayout.RowFill;

                var portrait = ImageChild(row.transform, "p");
                UiLayout.SetAnchors(portrait.rectTransform, 0.02f, 0.12f, 0.16f, 0.88f);
                ArtSprites.Apply(portrait, ArtSprites.Portrait(m.Def.ArtKey), Palette.UiPanel);

                UiLayout.LabelAnchored(row.transform,
                    $"{(inParty ? "[P] " : "")}{m.Def.Name} {m.Def.Stars}★ Lv{m.Level}",
                    24, Palette.UiText, FontStyle.Bold, 0.18f, 0f, 0.98f, 1f, TextAnchor.MiddleLeft);

                row.GetComponent<Button>().onClick.AddListener(() =>
                {
                    island.Roster.ToggleParty(uid);
                    RefreshHome();
                });
            }
        }

        void FillEnhance(IslandState island)
        {
            homeTitle.text = "강화";
            SetSheetListMode(true);
            foreach (var m in island.Roster.Owned)
            {
                var uid = m.Uid;
                var rowRt = homeList.AddRow(uid);
                homeDynamic.Add(rowRt.gameObject);
                var row = rowRt.gameObject;
                row.GetComponent<Image>().color = UiLayout.RowFill;

                var portrait = ImageChild(row.transform, "p");
                UiLayout.SetAnchors(portrait.rectTransform, 0.02f, 0.12f, 0.16f, 0.88f);
                ArtSprites.Apply(portrait, ArtSprites.Portrait(m.Def.ArtKey), Palette.UiPanel);

                UiLayout.LabelAnchored(row.transform, $"{m.Def.Name} Lv{m.Level} → {m.Level + 1}", 22, Palette.UiText,
                    FontStyle.Normal, 0.18f, 0f, 0.58f, 1f, TextAnchor.MiddleLeft);

                UiLayout.ApplyResCostChip(row.transform, "gold", IslandState.EnhanceGoldCost, 0.62f, 0.22f, 0.96f, 0.78f);

                row.GetComponent<Button>().onClick.AddListener(() =>
                {
                    GameDirector.Instance.StatusMessage = GameDirector.Instance.TryEnhance(uid);
                    RefreshHome();
                });
            }
        }

        void FillStages(IslandState island)
        {
            homeTitle.text = homeTab == HomeTab.Dojo ? "진문 수련장" : "출정";
            SetSheetListMode(true);
            var stages = StageCatalog.All;
            var start = Mathf.Max(0, island.ClearedStageIndex);
            for (var i = start; i < stages.Count; i++)
            {
                var idx = i;
                var st = stages[i];
                var unlocked = island.IsStageUnlocked(idx);
                var rowRt = homeList.AddRow(st.id, 120f);
                homeDynamic.Add(rowRt.gameObject);
                var row = rowRt.gameObject;
                row.GetComponent<Image>().color = unlocked
                    ? new Color(0.12f, 0.1f, 0.18f, 0.85f)
                    : new Color(0.05f, 0.05f, 0.08f, 0.7f);

                var bg = ImageChild(row.transform, "bgico");
                UiLayout.SetAnchors(bg.rectTransform, 0.02f, 0.12f, 0.16f, 0.88f);
                ArtSprites.Apply(bg, ArtSprites.BattleBg(st.battleBg), Palette.UiPanel);

                UiLayout.LabelAnchored(row.transform, $"{st.name}  [{st.boardSize}×{st.boardSize}]", 22, Palette.UiText,
                    FontStyle.Bold, 0.18f, 0.38f, 0.72f, 1f, TextAnchor.MiddleLeft);

                UiLayout.ApplyResCostChip(row.transform, "energy", st.energy, 0.74f, 0.28f, 0.96f, 0.72f);

                var id = st.id;
                row.GetComponent<Button>().interactable = unlocked;
                row.GetComponent<Button>().onClick.AddListener(() =>
                {
                    GameDirector.Instance.BeginBattle(id);
                    if (GameLoop.Instance.State != RunState.Battle)
                        RefreshHome();
                });
            }
        }

        void PlaceFooterAction(RectTransform rt, int index, int count)
        {
            var pad = 0.03f;
            var w = (1f - pad * 2f) / Mathf.Max(1, count);
            var minX = pad + index * w;
            rt.anchorMin = new Vector2(minX + w * 0.04f, 0.12f);
            rt.anchorMax = new Vector2(minX + w * 0.96f, 0.88f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        void DecorateCostButton(Button btn, string label, string res, int amount)
        {
            foreach (Transform c in btn.transform) Destroy(c.gameObject);
            UiLayout.LabelAnchored(btn.transform, label, 24, Palette.UiText, FontStyle.Bold,
                0.06f, 0.1f, 0.46f, 0.9f, TextAnchor.MiddleLeft);
            var resStem = res == "scroll" ? "scroll-mystic" : res;
            UiLayout.ApplyResCostChip(btn.transform, resStem, amount, 0.5f, 0.14f, 0.94f, 0.86f);
        }

        void RefreshBattle()
        {
            var battle = GameDirector.Instance?.Battle;
            if (battle == null) return;

            ArtSprites.Apply(battleBg, ArtSprites.BattleBg(battle.BattleBgId), Palette.Floor);
            battleBg.preserveAspect = false;
            amplifyText.text = $"Amp {battle.Amplify:0.00} · {(battle.WaitingForSkill ? "스킬 선택" : battle.NextPlayerColor == StoneColor.Black ? "착수" : "적 턴")}";
            var sm = battle.AllySummoner;
            manaText.text = sm == null ? "" : $"마나 {sm.Mana}/{sm.ManaMax}";
            if (manaFill != null && sm != null)
                manaFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(sm.Mana / (float)Mathf.Max(1, sm.ManaMax)), 1f);
            battleLog.text = battle.LastLog;

            if (battle.Board.Size != boardSize) RebuildBoard(battle.Board.Size);

            for (var y = 0; y < boardSize; y++)
            for (var x = 0; x < boardSize; x++)
            {
                var img = cellImages[y * boardSize + x];
                var stone = battle.Board.At(new Point(x, y));
                if (stone == null) img.color = new Color(Palette.Board.r, Palette.Board.g, Palette.Board.b, 0.68f);
                else if (stone == StoneColor.Black) img.color = Palette.AllyStone;
                else img.color = Palette.EnemyStone;
            }

            var showSkills = battle.WaitingForSkill;
            for (var i = 0; i < skillButtons.Count; i++)
                skillButtons[i].gameObject.SetActive(showSkills);

            if (showSkills && battle.PendingActor != null)
            {
                var actor = battle.PendingActor;
                for (var i = 0; i < skillButtons.Count; i++)
                {
                    var ready = actor.CanUse(i);
                    skillButtons[i].interactable = ready;
                    var skill = i < actor.Skills.Length ? actor.Skills[i] : null;
                    skillLabels[i].text = skill == null
                        ? $"S{i + 1}"
                        : $"{skill.Name}{(ready ? "" : $" ({actor.SkillCd[i]})")}";
                    var def = MonsterCatalog.Get(string.IsNullOrEmpty(actor.MonsterId) ? actor.Id : actor.MonsterId);
                    ArtSprites.Apply(skillIcons[i],
                        ArtSprites.Skill(def.FamilyId, def.Element, i + 1),
                        Palette.UiPanel);
                }
            }

            if (ultButton != null)
            {
                var ultReady = sm != null && sm.Mana >= sm.ManaMax && !battle.WaitingForSkill && !battle.Finished;
                ultButton.interactable = ultReady;
                ultButton.GetComponent<Image>().color = ultReady
                    ? new Color(0.85f, 0.62f, 0.16f, 1f)
                    : new Color(0.28f, 0.22f, 0.18f, 0.7f);
            }

            var enemies = new List<BattleUnit>();
            var allies = new List<BattleUnit>();
            foreach (var u in battle.Units)
            {
                if (u.Kind != UnitKind.Monster) continue;
                if (u.Team == TeamId.Enemy) enemies.Add(u);
                else allies.Add(u);
            }

            BindFighterRow(enemySlots, enemies, battle.PendingActor, true);
            BindFighterRow(allySlots, allies, battle.PendingActor, false);
        }

        void BindFighterRow(List<FighterSlot> slots, List<BattleUnit> units, BattleUnit pendingActor, bool topSide)
        {
            for (var i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (i >= units.Count)
                {
                    slot.Root.SetActive(false);
                    continue;
                }
                slot.Root.SetActive(true);
                var u = units[i];
                var mid = string.IsNullOrEmpty(u.MonsterId) ? u.Id : u.MonsterId;
                var def = MonsterCatalog.Get(mid);
                var artKey = def?.ArtKey ?? mid;
                ArtSprites.Apply(slot.Still, ArtSprites.BattleFront(artKey) ?? ArtSprites.Portrait(artKey), Palette.UiPanel);
                slot.Still.color = u.Hp > 0 ? Color.white : new Color(0.35f, 0.35f, 0.35f, 0.45f);
                slot.NameText.text = u.Name;

                var hpPct = Mathf.Clamp01(u.Hp / (float)Mathf.Max(1, u.Stats.Hp));
                slot.HpFill.rectTransform.anchorMax = new Vector2(hpPct, 1f);
                var atbPct = Mathf.Clamp01(u.Atb / 100f);
                slot.AtbFill.rectTransform.anchorMax = new Vector2(atbPct, 1f);

                var isPending = pendingActor != null && pendingActor.Id == u.Id;
                slot.Frame.color = isPending
                    ? new Color(0.95f, 0.78f, 0.28f, 0.55f)
                    : new Color(0.05f, 0.04f, 0.1f, 0.45f);

                // Trigger hit/heal FX when HP changes
                if (lastUnitHp.TryGetValue(u.Id, out var prevHp) && prevHp != u.Hp)
                {
                    var delta = u.Hp - prevHp;
                    var heal = delta > 0;
                    battleFx?.PunchUnit(slot.Rt, slot.Still, heal);
                    var xOff = (i - 1.5f) * 230f;
                    var yOff = topSide ? 580f : -520f;
                    battleFx?.SpawnPopup(
                        new Vector2(xOff, yOff),
                        heal ? $"+{delta}" : delta.ToString(),
                        heal ? Palette.Heal : (delta <= -350 ? Palette.Accent : Palette.Danger),
                        delta <= -350 ? 44 : 34);
                    if (!heal && delta <= -300)
                        battleFx?.ScreenShake(12f, 0.18f);
                }
                lastUnitHp[u.Id] = u.Hp;
            }
        }

        static GameObject Panel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>());
            go.GetComponent<Image>().color = color;
            return go;
        }

        static Image ImageChild(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.preserveAspect = true;
            return img;
        }

        static Text Label(Transform parent, string text, int size, Color color, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var rt = t.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(900, 120);
            return t;
        }

        static Button Button(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(string.IsNullOrEmpty(label) ? "Hit" : label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = Palette.UiPanel;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(420, 100);
            if (!string.IsNullOrEmpty(label))
            {
                var t = Label(go.transform, label, 28, Palette.UiText, FontStyle.Bold);
                Stretch(t.rectTransform);
            }
            return btn;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    sealed class PulseAlpha : MonoBehaviour
    {
        Text text;
        void Awake() => text = GetComponent<Text>();
        void Update()
        {
            if (text == null) return;
            var a = 0.5f + 0.5f * Mathf.PingPong(Time.unscaledTime / 1.6f, 1f);
            var c = text.color;
            c.a = a;
            text.color = c;
        }
    }
}
