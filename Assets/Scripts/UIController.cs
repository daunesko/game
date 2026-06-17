using UnityEngine;
using UnityEngine.UI;

// Весь интерфейс: главное меню, счёт в игре и экран Game Over.
public class UIController : MonoBehaviour
{
    private Text scoreText;
    private GameObject menuPanel;
    private GameObject gameOverPanel;
    private Text resultText;

    private Font font;

    private void Awake()
    {
        font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Liberation Sans" }, 24);
    }

    private void Start()
    {
        BuildUI();
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        GameManager.GameState s = GameManager.Instance.State;

        menuPanel.SetActive(s == GameManager.GameState.Menu);
        gameOverPanel.SetActive(s == GameManager.GameState.GameOver);
        scoreText.gameObject.SetActive(s == GameManager.GameState.Playing);

        if (s == GameManager.GameState.Playing)
        {
            scoreText.text = "Время: " + GameManager.Instance.SurvivalTime.ToString("0.0") + " с";
        }
        else if (s == GameManager.GameState.GameOver)
        {
            resultText.text =
                "<color=#FF5555>GAME OVER</color>\n\n" +
                "Ваш результат: " + GameManager.Instance.SurvivalTime.ToString("0.0") + " с\n" +
                "Рекорд: " + GameManager.Instance.BestTime.ToString("0.0") + " с";
        }
    }

    private void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
    }

    // ================= построение UI =================
    private void BuildUI()
    {
        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasGO.AddComponent<GraphicRaycaster>();

        BuildScore(canvasGO.transform);
        BuildMenu(canvasGO.transform);
        BuildGameOver(canvasGO.transform);
    }

    private void BuildScore(Transform parent)
    {
        scoreText = CreateText("ScoreText", parent, "Время: 0.0 с", 30, TextAnchor.UpperLeft);
        RectTransform rt = scoreText.rectTransform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(20, -20);
        rt.sizeDelta = new Vector2(400, 50);
    }

    private void BuildMenu(Transform parent)
    {
        menuPanel = CreatePanel("MenuPanel", parent, new Color(0.03f, 0.03f, 0.1f, 0.92f));

        Text title = CreateText("Title", menuPanel.transform, "METEOR DODGE", 64, TextAnchor.MiddleCenter);
        title.color = new Color(0.4f, 0.85f, 1f);
        Place(title.rectTransform, new Vector2(0, 150), new Vector2(800, 120));

        Text hint = CreateText("Hint", menuPanel.transform,
            "Уворачивайся от метеоритов!\nУправление: ← →  или  A / D", 26, TextAnchor.MiddleCenter);
        Place(hint.rectTransform, new Vector2(0, 30), new Vector2(800, 100));

        CreateButton("StartBtn", menuPanel.transform, "СТАРТ", new Vector2(0, -80),
            new Color(0.2f, 0.7f, 0.4f), () => { Click(); GameManager.Instance.StartGame(); });

        CreateButton("QuitBtn", menuPanel.transform, "ВЫХОД", new Vector2(0, -170),
            new Color(0.8f, 0.3f, 0.3f), () => { Click(); GameManager.Instance.QuitGame(); });
    }

    private void BuildGameOver(Transform parent)
    {
        gameOverPanel = CreatePanel("GameOverPanel", parent, new Color(0, 0, 0, 0.75f));

        resultText = CreateText("Result", gameOverPanel.transform, "", 40, TextAnchor.MiddleCenter);
        Place(resultText.rectTransform, new Vector2(0, 120), new Vector2(700, 250));

        CreateButton("AgainBtn", gameOverPanel.transform, "ЗАНОВО", new Vector2(0, -40),
            new Color(0.2f, 0.7f, 0.4f), () => { Click(); GameManager.Instance.PlayAgain(); });

        CreateButton("MenuBtn", gameOverPanel.transform, "В МЕНЮ", new Vector2(0, -130),
            new Color(0.25f, 0.5f, 0.8f), () => { Click(); GameManager.Instance.GoToMenu(); });

        CreateButton("QuitBtn2", gameOverPanel.transform, "ВЫХОД", new Vector2(0, -220),
            new Color(0.8f, 0.3f, 0.3f), () => { Click(); GameManager.Instance.QuitGame(); });

        gameOverPanel.SetActive(false);
    }

    // ================= маленькие хелперы =================
    private GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go;
    }

    private void CreateButton(string name, Transform parent, string label, Vector2 pos,
        Color color, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = color;
        Button btn = go.AddComponent<Button>();
        btn.onClick.AddListener(onClick);
        Place(go.GetComponent<RectTransform>(), pos, new Vector2(260, 70));

        Text t = CreateText(name + "Text", go.transform, label, 30, TextAnchor.MiddleCenter);
        RectTransform trt = t.rectTransform;
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
    }

    private Text CreateText(string name, Transform parent, string content, int fontSize, TextAnchor anchor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.text = content;
        t.font = font;
        t.fontSize = fontSize;
        t.color = Color.white;
        t.alignment = anchor;
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    // ставим элемент по центру с заданным смещением и размером
    private void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
