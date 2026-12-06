using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Built at runtime so existing scene references and artwork remain intact.
public sealed class ProfileMenuUI : MonoBehaviour
{
    private GameObject overlay;
    private TMP_InputField nickname;
    private TMP_Text status;
    private TMP_Text summary;
    private TMP_Text resetLabel;
    private bool confirmReset;
    private readonly Color navy = new Color32(22, 49, 67, 255);
    private readonly Color teal = new Color32(16, 104, 108, 255);
    private readonly Color gold = new Color32(246, 194, 73, 255);

    private void Start()
    {
        var root = new GameObject("Player profile canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var safe = Rect("Safe area", root.transform, Vector2.zero, Vector2.zero);
        var area = Screen.safeArea;
        safe.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
        safe.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
        safe.sizeDelta = Vector2.zero;

        var open = Button(safe, "Player profile", new Vector2(-250, 150), new Vector2(420, 80), teal, Open);
        open.GetComponent<RectTransform>().anchorMin = open.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0);

        overlay = Rect("Profile dialog", root.transform, Vector2.zero, Vector2.zero).gameObject;
        var overlayRect = (RectTransform)overlay.transform;
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlay.AddComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        var panel = Rect("Profile card", overlay.transform, Vector2.zero, new Vector2(940, 860));
        panel.gameObject.AddComponent<Image>().color = navy;
        Label(panel, "PLAYER PROFILE", new Vector2(0, 355), new Vector2(820, 70), 44, gold);
        summary = Label(panel, "", new Vector2(0, 275), new Vector2(820, 70), 32, Color.white);
        Label(panel, "Choose a nickname, not your real name.\nOne profile on this device. No account or cloud sync.",
            new Vector2(0, 185), new Vector2(820, 100), 28, Color.white);
        Label(panel, "Nickname (2-20 characters)", new Vector2(0, 95), new Vector2(820, 45), 26, gold);

        var field = Rect("Nickname", panel, new Vector2(0, 25), new Vector2(800, 80));
        var background = field.gameObject.AddComponent<Image>();
        background.color = Color.white;
        nickname = field.gameObject.AddComponent<TMP_InputField>();
        var text = Label(field, "", Vector2.zero, new Vector2(750, 70), 32, navy);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        var placeholder = Label(field, "e.g. SipaStar", Vector2.zero, new Vector2(750, 70), 32, new Color32(90, 105, 115, 255));
        placeholder.alignment = TextAlignmentOptions.MidlineLeft;
        nickname.textViewport = (RectTransform)text.transform;
        nickname.textComponent = text;
        nickname.placeholder = placeholder;
        nickname.targetGraphic = background;
        nickname.characterLimit = LocalProfileStore.MaxNicknameLength;
        nickname.lineType = TMP_InputField.LineType.SingleLine;
        nickname.onValueChanged.AddListener(_ => CancelReset());
        status = Label(panel, "", new Vector2(0, -85), new Vector2(820, 110), 27, gold);
        Button(panel, "Save nickname", new Vector2(-205, -190), new Vector2(390, 80), teal, Save);
        Button(panel, "Close", new Vector2(205, -190), new Vector2(390, 80), teal, () => overlay.SetActive(false));
        var reset = Button(panel, "Reset profile", new Vector2(0, -290), new Vector2(800, 70),
            new Color32(139, 53, 52, 255), Reset);
        resetLabel = reset.GetComponentInChildren<TMP_Text>();
        Label(panel, "Reset removes the nickname and best score from this game.",
            new Vector2(0, -365), new Vector2(820, 55), 24, Color.white);
        overlay.SetActive(false);
        var credits = Rect("Credits dialog", root.transform, Vector2.zero, new Vector2(1120, 830)).gameObject;
        credits.AddComponent<Image>().color = navy;
        Label(credits.transform, "SIPA CHALLENGE 3D", new Vector2(0, 330), new Vector2(1040, 70), 44, gold);
        Label(credits.transform, "Version " + Application.version + " | Week 17 release candidate\n\nClifford John B. Fernandez | 23-10477\nPhilippine Games and Sports\n\nArtwork and code assistance: ChatGPT / Codex\nEngine and packages: Unity Technologies\nLiberation Sans font: SIL Open Font License 1.1\n\nOffline local profile; no account or cloud sync.\nSee the included credits and license records.", Vector2.zero, new Vector2(1040, 540), 30, Color.white);
        Button(credits.transform, "Close credits", new Vector2(0, -330), new Vector2(420, 80), teal, () => credits.SetActive(false));
        credits.SetActive(false);
        var creditsButton = Button(safe, "Credits", new Vector2(250, 150), new Vector2(420, 80), teal, () => credits.SetActive(true));
        creditsButton.GetComponent<RectTransform>().anchorMin = creditsButton.GetComponent<RectTransform>().anchorMax = new Vector2(0, 0);
        if (!string.IsNullOrEmpty(PlayerProfile.Store.Notice)) Open();
    }

    private void Open()
    {
        overlay.SetActive(true);
        nickname.text = PlayerProfile.Store.Nickname;
        CancelReset();
        Refresh();
        status.text = PlayerProfile.Store.Notice;
    }

    private void Refresh()
    {
        var store = PlayerProfile.Store;
        summary.text = (store.HasProfile ? store.Nickname : "Guest") + "  |  Best score: " + store.BestScore;
    }

    private void Save()
    {
        CancelReset();
        string error;
        status.text = PlayerProfile.Store.SaveNickname(nickname.text, out error) ? "Nickname saved on this device." : error;
        Refresh();
    }

    private void CancelReset()
    {
        confirmReset = false;
        if (resetLabel != null) resetLabel.text = "Reset profile";
    }

    private void Reset()
    {
        if (!confirmReset)
        {
            confirmReset = true;
            resetLabel.text = "Confirm reset";
            status.text = "Delete your nickname and best score? Tap Confirm reset, or Close to cancel.";
            return;
        }
        string error;
        bool success = PlayerProfile.Store.Reset(out error);
        if (success) nickname.text = "";
        CancelReset();
        status.text = success ? "Profile reset. You can play as a guest or save a new nickname." : error;
        Refresh();
    }

    private static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text Label(Transform parent, string content, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        var label = Rect(content.Length < 30 ? content : "Label", parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = content;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.richText = false;
        label.raycastTarget = false;
        return label;
    }

    private static GameObject Button(Transform parent, string title, Vector2 position, Vector2 size, Color color, UnityEngine.Events.UnityAction action)
    {
        var rect = Rect(title, parent, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        var button = rect.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        Label(rect, title, Vector2.zero, size - new Vector2(24, 8), 30, Color.white);
        return rect.gameObject;
    }
}
