using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Stage2Game : MonoBehaviour
{
    public static Stage2Game Instance { get; private set; }
    public bool IsGameOver { get; private set; }
    public int Score { get; private set; }

    private Text scoreText;
    private Text finalScoreText;
    private GameObject overlay;
    private bool restarting;

    private static readonly Color Panel = new Color(0.055f, 0.09f, 0.15f, 0.94f);
    private static readonly Color Muted = new Color(0.68f, 0.77f, 0.87f);
    private static readonly Color Gold = new Color(1f, 0.76f, 0.23f);
    private static readonly Color Red = new Color(1f, 0.25f, 0.29f);
    private static readonly Color Blue = new Color(0.12f, 0.56f, 0.95f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
            new GameObject("Stage 2 Game").AddComponent<Stage2Game>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        CreateDisplay();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
        Time.timeScale = 1f;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Score = 0;
        IsGameOver = false;
        restarting = false;
        Time.timeScale = 1f;
        scoreText.text = "0";
        overlay.SetActive(false);
    }

    public bool TryCollect()
    {
        if (IsGameOver) return false;
        Score++;
        scoreText.text = Score.ToString();
        return true;
    }

    public void EndRun()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Time.timeScale = 0f;
        finalScoreText.text = "Final score  •  " + Score;
        overlay.SetActive(true);
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void Update()
    {
        if (IsGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    private void CreateDisplay()
    {
        var canvasObject = new GameObject("Scoreboard", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        var root = canvasObject.transform;

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("Stage 2 UI Input", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(transform, false);
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        var score = Box(root, "Score", Panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(26, -26), new Vector2(230, 98));
        Box(score, "Gold accent", Gold, new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(6, 0));
        Label(score, "COINS COLLECTED", 17, Muted, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(20, -12), new Vector2(195, 26));
        scoreText = Label(score, "0", 36, Gold, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(20, -40), new Vector2(195, 48));

        var warning = Box(root, "Zone warning", Panel, Vector2.one, Vector2.one, new Vector2(-26, -26), new Vector2(268, 64));
        Box(warning, "Red accent", Red, new Vector2(0, 0), new Vector2(0, 1), Vector2.zero, new Vector2(6, 0));
        Label(warning, "AVOID THE RED ZONE", 18, Color.white, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(20, -10), new Vector2(240, 44));

        var shade = Box(root, "Game over overlay", new Color(0.015f, 0.025f, 0.05f, 0.78f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        overlay = shade.gameObject;
        var card = Box(shade, "Game over card", Panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 244));
        Label(card, "OUT!", 42, Red, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(24, -18), new Vector2(372, 60));
        finalScoreText = Label(card, "Final score  •  0", 24, Color.white, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(24, -84), new Vector2(372, 40));
        var buttonRect = Box(card, "Play again", Blue, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -144), new Vector2(210, 48));
        var button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonRect.GetComponent<Image>();
        button.onClick.AddListener(Restart);
        Label(buttonRect, "PLAY AGAIN", 19, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, true);
        Label(card, "or press R", 15, Muted, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(24, -198), new Vector2(372, 30));
        overlay.SetActive(false);
    }

    private static RectTransform Box(Transform parent, string name, Color color, Vector2 min, Vector2 max, Vector2 position, Vector2 size)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = min == max ? min : new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        obj.GetComponent<Image>().color = color;
        return rect;
    }

    private static Text Label(Transform parent, string value, int size, Color color, FontStyle style, TextAnchor alignment, Vector2 position, Vector2 dimensions, bool stretch = false)
    {
        var obj = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        var rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = stretch ? Vector2.zero : new Vector2(0, 1);
        rect.anchorMax = stretch ? Vector2.one : new Vector2(0, 1);
        rect.pivot = stretch ? new Vector2(0.5f, 0.5f) : new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        var label = obj.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = value;
        label.fontSize = size;
        label.fontStyle = style;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        return label;
    }
}
