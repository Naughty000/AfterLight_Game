using UnityEngine;
using UnityEngine.UI;

public class StoryAndRules : MonoBehaviour
{
    const string SeenKey = "Afterlight.SeenIntro";

    const string Story =
        "THE SUN IS SETTING ON THE LAST CITY.\n" +
        "You are its runner. Carry energy through the streets\n" +
        "and keep the lights on until night is over.";

    const string Rules =
        "GOAL:  each level asks you to reach a distance, collect energy or survive\n" +
        "RESOURCES:  Lives (3, or 4 with the upgrade), energy, power-ups\n" +
        "DANGER:  wheels, spikes, beams, drones, falling rocks\n" +
        "LIMITS:  you can move only within your part of the street\n" +
        "OUTCOME:  reach the goal to win; lose every life and the run ends\n" +
        "Jump: Space / W / Up, or tap right\n" +
        "Slide: S / Down, or tap left\n" +
        "Move: A / D or arrows        Pause: Esc / P";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { new GameObject("StoryAndRules", typeof(StoryAndRules)); }

    GameObject openButton, panel;
    Font font;

    void Start()
    {
        font = Font.CreateDynamicFontFromOSFont("Arial", 28);

        var canvas = new GameObject("StoryCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 100;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvas.transform;

        // ---------- Open button — anchored bottom-left, 20 px margin ----------
        openButton = Box("OpenButton", root, new Color(0.20f, 0.55f, 0.85f, 0.95f), Vector2.zero, new Vector2(230, 56));
        var obr = openButton.GetComponent<RectTransform>();
        obr.anchorMin = new Vector2(0f, 0f);
        obr.anchorMax = new Vector2(0f, 0f);
        obr.pivot = new Vector2(0f, 0f);
        obr.anchoredPosition = new Vector2(20f, 20f);

        var obImg = openButton.GetComponent<Image>();
        obImg.sprite = UIGraphics.RoundedRect;
        obImg.type = Image.Type.Sliced;

        openButton.AddComponent<Button>().onClick.AddListener(() => panel.SetActive(true));
        openButton.AddComponent<UIButtonAnim>();

        var obText = Label(openButton.transform, "STORY & RULES", 22, Color.white, Vector2.zero);
        obText.fontStyle = FontStyle.Bold;

        // ---------- Full-screen dim backdrop + centered card ----------
        panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(root, false);
        var pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = Vector2.zero;
        pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero;
        pr.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.08f, 0.85f);

        // Card inside the dim backdrop
        var card = Box("Card", panel.transform, new Color(0.08f, 0.10f, 0.18f, 0.98f), Vector2.zero, new Vector2(1100, 660));
        card.transform.SetParent(panel.transform, false);

        var cardImg = card.GetComponent<Image>();
        cardImg.sprite = UIGraphics.RoundedRect;
        cardImg.type = Image.Type.Sliced;

        // Accent stripe on top
        var accent = Box("Accent", card.transform, new Color(0.35f, 0.75f, 1f, 0.9f), Vector2.zero, new Vector2(1060, 3));
        var accr = accent.GetComponent<RectTransform>();
        accr.anchorMin = new Vector2(0.5f, 1f);
        accr.anchorMax = new Vector2(0.5f, 1f);
        accr.pivot = new Vector2(0.5f, 1f);
        accr.anchoredPosition = new Vector2(0, -20);

        // Story header
        var storyHeader = Label(card.transform, "— STORY —", 22, new Color(0.55f, 0.85f, 1f, 0.9f), Vector2.zero);
        storyHeader.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 220);

        // Story body
        var storyBody = Label(card.transform, Story, 32, new Color(1f, 0.85f, 0.45f), Vector2.zero);
        storyBody.lineSpacing = 1.15f;
        storyBody.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 150);
        storyBody.GetComponent<RectTransform>().sizeDelta = new Vector2(1000, 140);

        // Divider
        var divider = Box("Divider", card.transform, new Color(1f, 1f, 1f, 0.15f), Vector2.zero, new Vector2(900, 2));
        divider.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 65);

        // Rules header
        var rulesHeader = Label(card.transform, "— RULES —", 22, new Color(0.55f, 0.85f, 1f, 0.9f), Vector2.zero);
        rulesHeader.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 35);

        // Rules body
        var rulesBody = Label(card.transform, Rules, 22, Color.white, Vector2.zero);
        rulesBody.lineSpacing = 1.2f;
        rulesBody.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -95);
        rulesBody.GetComponent<RectTransform>().sizeDelta = new Vector2(1000, 260);

        // GOT IT button
        var gotIt = Box("GotItButton", card.transform, new Color(0.20f, 0.65f, 0.35f, 1f), Vector2.zero, new Vector2(240, 60));
        var gir = gotIt.GetComponent<RectTransform>();
        gir.anchoredPosition = new Vector2(0, -280);
        var giImg = gotIt.GetComponent<Image>();
        giImg.sprite = UIGraphics.RoundedRect;
        giImg.type = Image.Type.Sliced;
        gotIt.AddComponent<Button>().onClick.AddListener(Close);
        gotIt.AddComponent<UIButtonAnim>();
        var giText = Label(gotIt.transform, "GOT IT", 24, Color.white, Vector2.zero);
        giText.fontStyle = FontStyle.Bold;

        // Shown automatically only the first time
        panel.SetActive(PlayerPrefs.GetInt(SeenKey, 0) == 0);
    }

    void Close()
    {
        panel.SetActive(false);
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
    }

    void Update()
    {
        bool inMenu = GameManager.Instance != null && GameManager.Instance.State == GameState.MainMenu;

        // Only on the main menu itself, not over Shop, Settings or level select
        openButton.SetActive(inMenu && !panel.activeSelf);
        if (!inMenu) panel.SetActive(false);
    }

    // ---------- Helpers ----------

    GameObject Box(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        return go;
    }

    Text Label(Transform parent, string text, int size, Color color, Vector2 pos)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(1200, 100);
        var t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.color = color; t.text = text;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}