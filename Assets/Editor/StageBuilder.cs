using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class StageBuilder
{
    const int GridW = 16;
    const int GridH = 10;

    static readonly Color SandColor = new Color(0.86f, 0.72f, 0.55f);
    static readonly Color SandColorAlt = new Color(0.82f, 0.68f, 0.51f);
    static readonly Color PathColor = new Color(0.55f, 0.55f, 0.58f);
    static readonly Color PathColorAlt = new Color(0.47f, 0.47f, 0.5f);
    static readonly Color SlotHoverColor = new Color(1f, 1f, 1f, 0f);
    static Sprite uiSprite;
    static Sprite UiSprite() { if (uiSprite == null) uiSprite = SpriteFactory.Square(Color.white, 4); return uiSprite; }

    [MenuItem("TowerDefense/Build Stage 1")]
    public static void Build()
    {
        var scene = SceneManager.GetActiveScene();
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        BuildCamera();
        var pathCells = ComputePathCells();
        BuildMap(pathCells);
        var path = BuildPath();
        BuildSlots(pathCells);
        var enemiesParent = new GameObject("Enemies").transform;
        new GameObject("Towers");

        var gmGo = new GameObject("GameManager");
        gmGo.AddComponent<GameManager>();

        var wmGo = new GameObject("WaveManager");
        var wm = wmGo.AddComponent<WaveManager>();
        wm.Path = path;
        wm.EnemyParent = enemiesParent;
        wm.EnemiesInWave = 4;
        wm.EnemyHP = 10f;
        wm.EnemySpeed = 2f;
        wm.SpawnInterval = 1.5f;
        wm.WaveStartDelay = 8f;
        wm.TotalWaves = 1;

        BuildUI(wm);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Stage 1 built. Press Play.");
    }

    static void BuildCamera()
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.transform.position = new Vector3(7.5f, 4.5f, -10f);
        cam.backgroundColor = new Color(0.78f, 0.62f, 0.45f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camGo.AddComponent<AudioListener>();
    }

    static HashSet<Vector2Int> ComputePathCells()
    {
        var cells = new HashSet<Vector2Int>();
        AddSegment(cells, 0, 8, 12, 8);
        AddSegment(cells, 12, 8, 12, 5);
        AddSegment(cells, 12, 5, 3, 5);
        AddSegment(cells, 3, 5, 3, 2);
        AddSegment(cells, 3, 2, 15, 2);
        return cells;
    }

    static void AddSegment(HashSet<Vector2Int> cells, int x0, int y0, int x1, int y1)
    {
        int sx = x0 < x1 ? 1 : x0 > x1 ? -1 : 0;
        int sy = y0 < y1 ? 1 : y0 > y1 ? -1 : 0;
        int x = x0, y = y0;
        cells.Add(new Vector2Int(x, y));
        while (x != x1 || y != y1)
        {
            x += sx; y += sy;
            cells.Add(new Vector2Int(x, y));
        }
    }

    static void BuildMap(HashSet<Vector2Int> pathCells)
    {
        var mapParent = new GameObject("Map").transform;
        var sandSprite = SpriteFactory.Square(Color.white, 32);

        for (int y = 0; y < GridH; y++)
        {
            for (int x = 0; x < GridW; x++)
            {
                var go = new GameObject($"Tile_{x}_{y}");
                go.transform.SetParent(mapParent, false);
                go.transform.position = new Vector3(x, y, 0);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sandSprite;
                bool isPath = pathCells.Contains(new Vector2Int(x, y));
                bool checker = (x + y) % 2 == 0;
                if (isPath)
                {
                    sr.color = checker ? PathColor : PathColorAlt;
                    sr.sortingOrder = 1;
                }
                else
                {
                    sr.color = checker ? SandColor : SandColorAlt;
                    sr.sortingOrder = 0;
                }
            }
        }
    }

    static EnemyPath BuildPath()
    {
        var pathGo = new GameObject("Path");
        var path = pathGo.AddComponent<EnemyPath>();
        var pts = new[]
        {
            new Vector3(-1, 8, 0),
            new Vector3(12, 8, 0),
            new Vector3(12, 5, 0),
            new Vector3(3, 5, 0),
            new Vector3(3, 2, 0),
            new Vector3(16, 2, 0),
        };
        var waypoints = new Transform[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            var wp = new GameObject($"WP_{i}");
            wp.transform.SetParent(pathGo.transform, false);
            wp.transform.position = pts[i];
            waypoints[i] = wp.transform;
        }
        path.Waypoints = waypoints;
        return path;
    }

    static void BuildSlots(HashSet<Vector2Int> pathCells)
    {
        var slotsParent = new GameObject("Slots").transform;
        var slotSprite = SpriteFactory.Square(Color.white, 32);
        for (int y = 0; y < GridH; y++)
        {
            for (int x = 0; x < GridW; x++)
            {
                if (pathCells.Contains(new Vector2Int(x, y))) continue;
                var go = new GameObject($"Slot_{x}_{y}");
                go.transform.SetParent(slotsParent, false);
                go.transform.position = new Vector3(x, y, 0);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = slotSprite;
                sr.color = SlotHoverColor;
                sr.sortingOrder = 2;
                var col = go.AddComponent<BoxCollider2D>();
                col.size = Vector2.one;
                go.AddComponent<TowerSlot>();
            }
        }
    }

    static void BuildUI(WaveManager wm)
    {
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();

        // Top bar
        var topBar = MakeRect("TopBar", canvasGo.transform);
        Anchor(topBar, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1));
        topBar.sizeDelta = new Vector2(0, 80);
        topBar.anchoredPosition = new Vector2(0, -40);
        var topBg = topBar.gameObject.AddComponent<Image>();
        topBg.sprite = UiSprite();
        topBg.color = new Color(0, 0, 0, 0.55f);

        var livesText = MakeText("Lives", topBar, "♥ 10", 36, TextAnchor.MiddleLeft);
        Anchor(livesText.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f));
        livesText.rectTransform.sizeDelta = new Vector2(220, 60);
        livesText.rectTransform.anchoredPosition = new Vector2(140, 0);
        livesText.color = new Color(1f, 0.55f, 0.55f);

        var moneyText = MakeText("Money", topBar, "$130", 36, TextAnchor.MiddleCenter);
        Anchor(moneyText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        moneyText.rectTransform.sizeDelta = new Vector2(240, 60);
        moneyText.rectTransform.anchoredPosition = Vector2.zero;
        moneyText.color = new Color(1f, 0.92f, 0.4f);

        var waveText = MakeText("Wave", topBar, "Wave 1/1", 30, TextAnchor.MiddleRight);
        Anchor(waveText.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f));
        waveText.rectTransform.sizeDelta = new Vector2(380, 60);
        waveText.rectTransform.anchoredPosition = new Vector2(-200, 0);
        waveText.color = Color.white;

        // Tower buttons panel (right side)
        var panel = MakeRect("TowerPanel", canvasGo.transform);
        Anchor(panel, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f));
        panel.sizeDelta = new Vector2(160, 360);
        panel.anchoredPosition = new Vector2(-90, 0);
        var panelBg = panel.gameObject.AddComponent<Image>();
        panelBg.sprite = UiSprite();
        panelBg.color = new Color(0, 0, 0, 0.55f);

        var defs = TowerCatalog.All;
        var buttons = new Button[defs.Length];
        var highlights = new Image[defs.Length];
        for (int i = 0; i < defs.Length; i++)
        {
            var def = defs[i];
            var btn = MakeButton($"Tower_{def.Name}", panel, def.BaseColor);
            Anchor(((RectTransform)btn.transform), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1));
            ((RectTransform)btn.transform).sizeDelta = new Vector2(120, 120);
            ((RectTransform)btn.transform).anchoredPosition = new Vector2(0, -20 - i * 140);

            var label = MakeText("Label", ((RectTransform)btn.transform), $"{def.Name}\n${def.Cost}", 22, TextAnchor.MiddleCenter);
            Anchor(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
            label.color = Color.white;

            var highlightGo = MakeRect("Selected", ((RectTransform)btn.transform));
            Anchor(highlightGo, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
            highlightGo.offsetMin = new Vector2(-4, -4);
            highlightGo.offsetMax = new Vector2(4, 4);
            var hImg = highlightGo.gameObject.AddComponent<Image>();
            hImg.sprite = UiSprite();
            hImg.color = new Color(1f, 0.9f, 0.3f, 0.9f);
            hImg.raycastTarget = false;
            hImg.enabled = false;
            highlightGo.SetAsFirstSibling();

            buttons[i] = btn;
            highlights[i] = hImg;
        }

        // Send Now button (bottom right)
        var sendBtn = MakeButton("SendNow", canvasGo.transform, new Color(0.2f, 0.55f, 0.25f));
        Anchor(((RectTransform)sendBtn.transform), new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0));
        ((RectTransform)sendBtn.transform).sizeDelta = new Vector2(220, 80);
        ((RectTransform)sendBtn.transform).anchoredPosition = new Vector2(-130, 60);
        var sendLabel = MakeText("Label", ((RectTransform)sendBtn.transform), "SEND NOW (N)", 24, TextAnchor.MiddleCenter);
        Anchor(sendLabel.rectTransform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
        sendLabel.rectTransform.offsetMin = Vector2.zero;
        sendLabel.rectTransform.offsetMax = Vector2.zero;
        sendLabel.color = Color.white;

        // Game Over panel
        var goPanel = MakeRect("GameOverPanel", canvasGo.transform);
        Anchor(goPanel, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
        goPanel.offsetMin = Vector2.zero;
        goPanel.offsetMax = Vector2.zero;
        var goBg = goPanel.gameObject.AddComponent<Image>();
        goBg.sprite = UiSprite();
        goBg.color = new Color(0, 0, 0, 0.7f);
        var goText = MakeText("Text", goPanel, "GAME OVER", 96, TextAnchor.MiddleCenter);
        Anchor(goText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        goText.rectTransform.sizeDelta = new Vector2(900, 200);
        goText.rectTransform.anchoredPosition = Vector2.zero;
        goText.color = Color.white;
        goPanel.gameObject.SetActive(false);

        // UIManager
        var uiGo = new GameObject("UIManager");
        var ui = uiGo.AddComponent<UIManager>();
        ui.LivesText = livesText;
        ui.MoneyText = moneyText;
        ui.WaveText = waveText;
        ui.TowerButtons = buttons;
        ui.TowerButtonHighlights = highlights;
        ui.SendNowButton = sendBtn;
        ui.GameOverPanel = goPanel.gameObject;
        ui.GameOverText = goText;
        ui.Wave = wm;
    }

    static RectTransform MakeRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Anchor(RectTransform rt, Vector2 min, Vector2 max, Vector2 pivot)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = pivot;
    }

    static Text MakeText(string name, Transform parent, string text, int fontSize, TextAnchor align)
    {
        var rt = MakeRect(name, parent);
        var t = rt.gameObject.AddComponent<Text>();
        t.text = text;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = fontSize;
        t.alignment = align;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static Button MakeButton(string name, Transform parent, Color color)
    {
        var rt = MakeRect(name, parent);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = UiSprite();
        img.color = color;
        var btn = rt.gameObject.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.2f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.2f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = Color.gray;
        btn.colors = colors;
        return btn;
    }
}
