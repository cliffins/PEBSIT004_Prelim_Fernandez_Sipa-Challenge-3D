using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Week 14: readable scores, explicit kick feedback and consistent button contrast.
public sealed class GameUsabilityUI : MonoBehaviour
{
    public static GameUsabilityUI Instance { get; private set; }
    private TMP_Text feedback;
    private float hideAt;
    private static readonly Color Navy = new Color32(22, 49, 67, 255);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnScene;
        SceneManager.sceneLoaded += OnScene;
        OnScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }
    private static void OnScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "StartScene" || scene.name == "GameScene")
            new GameObject("Week14 usability").AddComponent<GameUsabilityUI>();
    }
    private void Start()
    {
        Instance = this;
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include))
        {
            if (button.image != null) button.image.color = Navy;
            foreach (var label in button.GetComponentsInChildren<TMP_Text>(true))
            {
                label.color = Color.white;
                label.fontSize = Mathf.Max(label.fontSize, 34);
            }
        }
        foreach (var text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (text.name == "InstructionsText")
            {
                text.text = "GOAL: Keep the sipa off the ground.\n\nPHONE: Hold LEFT / RIGHT to move. Tap KICK near the sipa.\n\nPC: A / D or arrow keys to move. SPACE to kick.\n\nA successful kick earns 1 point.\nGround contact ends the round.\n\nUse PAUSE for a break and RESTART to try again.";
                text.fontSize = 34;
                text.enableAutoSizing = false;
                text.rectTransform.sizeDelta = new Vector2(1100, 650);
            }
            if (text.name == "ScoreText")
            {
                text.color = Color.white;
                text.fontSize = 42;
                text.alignment = TextAlignmentOptions.MidlineLeft;
                text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0, 1);
                text.rectTransform.pivot = new Vector2(0, 1);
                text.rectTransform.anchoredPosition = new Vector2(20, -25);
                text.rectTransform.sizeDelta = new Vector2(700, 90);
                Backplate(text);
            }
            if (text.name == "FinalScoreText")
            {
                text.rectTransform.sizeDelta = new Vector2(1000, 160);
                text.enableAutoSizing = true;
                text.fontSizeMin = 26;
                text.fontSizeMax = 56;
            }
        }
        if (SceneManager.GetActiveScene().name != "GameScene") return;
        var canvas = FindAnyObjectByType<Canvas>();
        var obj = new GameObject("Kick feedback", typeof(RectTransform));
        obj.transform.SetParent(canvas.transform, false);
        feedback = obj.AddComponent<TextMeshProUGUI>();
        feedback.fontSize = 34;
        feedback.color = Color.white;
        feedback.alignment = TextAlignmentOptions.Center;
        feedback.raycastTarget = false;
        feedback.rectTransform.anchorMin = feedback.rectTransform.anchorMax = new Vector2(.5f, 1);
        feedback.rectTransform.anchoredPosition = new Vector2(0, -150);
        feedback.rectTransform.sizeDelta = new Vector2(850, 75);
        Backplate(feedback);
        feedback.transform.parent.gameObject.SetActive(false);
    }
    private static void Backplate(TMP_Text text)
    {
        var old = text.rectTransform;
        var plate = new GameObject(text.name + " background", typeof(RectTransform), typeof(Image));
        var rect = plate.GetComponent<RectTransform>();
        rect.SetParent(old.parent, false);
        rect.SetSiblingIndex(old.GetSiblingIndex());
        rect.anchorMin = old.anchorMin; rect.anchorMax = old.anchorMax;
        rect.pivot = old.pivot; rect.sizeDelta = old.sizeDelta;
        rect.anchoredPosition = old.anchoredPosition;
        plate.GetComponent<Image>().color = Navy;
        plate.GetComponent<Image>().raycastTarget = false;
        old.SetParent(rect, false);
        old.anchorMin = Vector2.zero; old.anchorMax = Vector2.one;
        old.offsetMin = new Vector2(16, 4); old.offsetMax = new Vector2(-16, -4);
    }
    public void ShowKickFeedback(bool success)
    {
        if (feedback == null) return;
        feedback.text = success ? "GOOD KICK! +1" : "MISSED - move closer and kick near your feet.";
        feedback.transform.parent.gameObject.SetActive(true);
        hideAt = Time.unscaledTime + 1.4f;
    }
    private void Update()
    {
        if (feedback != null && Time.unscaledTime > hideAt)
            feedback.transform.parent.gameObject.SetActive(false);
    }
    private void OnDestroy() { if (Instance == this) Instance = null; }
}
