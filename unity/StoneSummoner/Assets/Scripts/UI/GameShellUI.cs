using System.Collections.Generic;
using StoneSummoner.Board;
using StoneSummoner.Combat;
using StoneSummoner.Core;
using StoneSummoner.Data;
using StoneSummoner.Loop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    public sealed class GameShellUI : MonoBehaviour
    {
        Canvas canvas;
        RectTransform safeRoot;
        GameObject titlePanel;
        GameObject homePanel;
        GameObject battlePanel;
        GameObject endPanel;
        Text homeStatus;
        Text battleLog;
        Text amplifyText;
        Text endTitle;
        Text endBody;
        readonly List<Image> cellImages = new List<Image>();
        readonly List<Text> unitLines = new List<Text>();
        int boardSize = 5;

        public void Build()
        {
            EnsureEventSystem();
            canvas = CreateCanvas();
            safeRoot = CreateSafeRoot(canvas.transform);
            titlePanel = BuildTitle(safeRoot);
            homePanel = BuildHome(safeRoot);
            battlePanel = BuildBattle(safeRoot);
            endPanel = BuildEnd(safeRoot);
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
            var name = Label(panel.transform, "StoneSummoner", 72, Palette.Accent, FontStyle.Bold);
            var nameRt = name.rectTransform;
            nameRt.anchorMin = new Vector2(0.1f, 0.55f);
            nameRt.anchorMax = new Vector2(0.9f, 0.7f);

            var prompt = Label(panel.transform, "TAP TO BEGIN", 28, Palette.UiText);
            var pRt = prompt.rectTransform;
            pRt.anchorMin = new Vector2(0.2f, 0.22f);
            pRt.anchorMax = new Vector2(0.8f, 0.3f);
            prompt.gameObject.AddComponent<PulseAlpha>();

            var btn = Button(panel.transform, "", () => GameLoop.Instance.GoHome());
            Stretch(btn.GetComponent<RectTransform>());
            btn.GetComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            return panel;
        }

        GameObject BuildHome(Transform parent)
        {
            var panel = Panel("Home", parent, Palette.Floor);
            Label(panel.transform, "HOME ISLAND", 40, Palette.Accent, FontStyle.Bold)
                .rectTransform.anchoredPosition = new Vector2(0, 700);

            homeStatus = Label(panel.transform, "", 30, Palette.UiText);
            homeStatus.rectTransform.anchoredPosition = new Vector2(0, 500);
            homeStatus.alignment = TextAnchor.UpperCenter;

            Button(panel.transform, "Collect Pond", () =>
            {
                var n = GameDirector.Instance.Island.CollectPond();
                RefreshHome();
                homeStatus.text += n > 0 ? $"\n+{n} gold" : "\nEmpty";
            }).GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 120);

            Button(panel.transform, "Enter Battle (−5 Energy)", () =>
            {
                GameDirector.Instance.BeginBattle();
            }).GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -40);

            return panel;
        }

        GameObject BuildBattle(Transform parent)
        {
            var panel = Panel("Battle", parent, Palette.Floor);
            amplifyText = Label(panel.transform, "Amp 1.00", 28, Palette.Accent, FontStyle.Bold);
            amplifyText.rectTransform.anchoredPosition = new Vector2(0, 820);

            battleLog = Label(panel.transform, "Place a stone", 24, Palette.UiText);
            battleLog.rectTransform.anchoredPosition = new Vector2(0, 740);

            var boardHost = new GameObject("Board", typeof(RectTransform));
            boardHost.transform.SetParent(panel.transform, false);
            var boardRt = boardHost.GetComponent<RectTransform>();
            boardRt.anchorMin = new Vector2(0.5f, 0.5f);
            boardRt.anchorMax = new Vector2(0.5f, 0.5f);
            boardRt.sizeDelta = new Vector2(900, 900);
            boardRt.anchoredPosition = new Vector2(0, 40);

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
                rt.offsetMin = new Vector2(4, 4);
                rt.offsetMax = new Vector2(-4, -4);
                var img = cell.GetComponent<Image>();
                img.color = Palette.Board;
                cell.GetComponent<Button>().onClick.AddListener(() => OnCell(ix, iy));
                cellImages.Add(img);
            }

            var roster = new GameObject("Roster", typeof(RectTransform));
            roster.transform.SetParent(panel.transform, false);
            var rRt = roster.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.05f, 0.02f);
            rRt.anchorMax = new Vector2(0.95f, 0.22f);
            unitLines.Clear();
            for (var i = 0; i < 4; i++)
            {
                var line = Label(roster.transform, "", 22, Palette.UiText);
                line.alignment = TextAnchor.MiddleLeft;
                var lrt = line.rectTransform;
                lrt.anchorMin = new Vector2(0, 0.75f - i * 0.25f);
                lrt.anchorMax = new Vector2(1, 1f - i * 0.25f);
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                unitLines.Add(line);
            }

            return panel;
        }

        GameObject BuildEnd(Transform parent)
        {
            var panel = Panel("End", parent, new Color(Palette.Shadow.r, Palette.Shadow.g, Palette.Shadow.b, 0.92f));
            endTitle = Label(panel.transform, "", 56, Palette.Accent, FontStyle.Bold);
            endTitle.rectTransform.anchoredPosition = new Vector2(0, 200);
            endBody = Label(panel.transform, "", 28, Palette.UiText);
            endBody.rectTransform.anchoredPosition = new Vector2(0, 40);
            Button(panel.transform, "Home", () => GameDirector.Instance.ReturnHome())
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -160);
            Button(panel.transform, "Battle Again", () => GameDirector.Instance.RestartBattleFromResult())
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -300);
            return panel;
        }

        void OnCell(int x, int y)
        {
            var battle = GameDirector.Instance.Battle;
            if (battle == null || battle.Finished) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                // UI button is the cell itself; always allow
            }
            battle.TryPlayerPlace(new Point(x, y));
            RefreshBattle();
        }

        void OnState(RunState state)
        {
            titlePanel.SetActive(state == RunState.Title);
            homePanel.SetActive(state == RunState.Home);
            battlePanel.SetActive(state == RunState.Battle);
            endPanel.SetActive(state == RunState.Won || state == RunState.Lost);
            if (state == RunState.Home) RefreshHome();
            if (state == RunState.Battle)
            {
                if (GameDirector.Instance.Battle != null)
                    GameDirector.Instance.Battle.Changed += RefreshBattle;
                RefreshBattle();
            }
            if (state == RunState.Won || state == RunState.Lost)
            {
                endTitle.text = state == RunState.Won ? "VICTORY" : "DEFEAT";
                endTitle.color = state == RunState.Won ? Palette.Heal : Palette.Danger;
                var b = GameDirector.Instance.Battle;
                endBody.text = b == null
                    ? ""
                    : $"Amp {b.Amplify:0.00}\nCaptures {b.AllyCaptures}\nGold {GameDirector.Instance.Island.Gold}";
            }
        }

        void RefreshHome()
        {
            var island = GameDirector.Instance.Island;
            island.TickProduction();
            homeStatus.text =
                $"Gold {island.Gold}\nCrystal {island.Crystal}\nEnergy {island.Energy}/{island.EnergyMax}\nPond {Mathf.FloorToInt(island.PondStored)}/{island.PondCap:0}";
        }

        void RefreshBattle()
        {
            var battle = GameDirector.Instance?.Battle;
            if (battle == null) return;
            amplifyText.text = $"Amp {battle.Amplify:0.00} · {(battle.NextPlayerColor == StoneColor.Black ? "Your turn" : "Enemy...")}";
            battleLog.text = battle.LastLog;
            for (var y = 0; y < boardSize; y++)
            for (var x = 0; x < boardSize; x++)
            {
                var img = cellImages[y * boardSize + x];
                var stone = battle.Board.At(new Point(x, y));
                if (stone == null) img.color = Palette.Board;
                else if (stone == StoneColor.Black) img.color = Palette.AllyStone;
                else img.color = Palette.EnemyStone;
            }

            var monsters = new List<BattleUnit>();
            foreach (var u in battle.Units)
                if (u.Kind == UnitKind.Monster) monsters.Add(u);
            for (var i = 0; i < unitLines.Count; i++)
            {
                if (i >= monsters.Count)
                {
                    unitLines[i].text = "";
                    continue;
                }
                var u = monsters[i];
                var side = u.Team == TeamId.Ally ? "ALLY" : "ENEMY";
                unitLines[i].color = u.Team == TeamId.Ally ? Palette.CharacterSecondary : Palette.EnemyPrimary;
                unitLines[i].text = $"{side} {u.Name}  HP {u.Hp}/{u.Stats.Hp}  ATB {Mathf.FloorToInt(u.Atb)}";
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
            rt.sizeDelta = new Vector2(720, 110);
            if (!string.IsNullOrEmpty(label))
            {
                var t = Label(go.transform, label, 32, Palette.UiText, FontStyle.Bold);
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
