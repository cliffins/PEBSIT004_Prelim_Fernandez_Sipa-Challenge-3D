#if UNITY_EDITOR || SIPA_EVIDENCE
using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Opt-in development-build verification. Absent from the Android submission build.
public sealed class Week15EvidenceRunner : MonoBehaviour
{
    private string output;
    private int failures;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-week15Evidence");
        if (index < 0 || index + 1 >= args.Length) return;
        var runner = new GameObject("Week 15 verification").AddComponent<Week15EvidenceRunner>();
        runner.output = Path.GetFullPath(args[index + 1]);
        Directory.CreateDirectory(runner.output);
        PlayerProfile.UseEvidenceDirectory(Path.Combine(runner.output, "ProfileFixture"));
        DontDestroyOnLoad(runner.gameObject);
        Application.runInBackground = true;
        runner.StartCoroutine(runner.Run());
    }

    private IEnumerator Run()
    {
        yield return new WaitForSecondsRealtime(2);
        FindAnyObjectByType<MenuController>().ShowHowToPlay();
        yield return Capture("09-instructions.png");
        FindAnyObjectByType<MenuController>().HideHowToPlay();
        Click("Player profile");
        yield return Capture("01-profile-guest.png");
        var input = FindAnyObjectByType<TMP_InputField>();
        input.text = "<bad>";
        Click("Save nickname");
        yield return Capture("02-invalid-nickname.png");
        Require(!PlayerProfile.Store.HasProfile, "Invalid nickname rejected");
        input.text = "SipaStar";
        Click("Save nickname");
        Require(PlayerProfile.Store.Nickname == "SipaStar", "Profile saved through UI");
        yield return Capture("03-profile-saved.png");
        Click("Close");
        SceneManager.LoadScene("GameScene");
        yield return new WaitForSecondsRealtime(0.5f);
        var gm = GameManager.Instance;
        gm.TogglePause();
        var countdown = GameObject.Find("CountdownText").GetComponent<TMP_Text>();
        string frozenCountdown = countdown.text;
        yield return new WaitForSecondsRealtime(1.2f);
        Require(gm.State == GameState.Paused && countdown.text == frozenCountdown, "T14 Countdown remains paused");
        gm.TogglePause();
        // Freeze the physical sipa immediately after countdown to isolate the scoring/UI integration.
        if (GameManager.Instance.State == GameState.Paused) GameManager.Instance.TogglePause();
        while (GameManager.Instance.State == GameState.Ready) yield return null;
        FindAnyObjectByType<SipaController>().SetFrozen(true);
        var scoreLabel = GameObject.Find("ScoreText").GetComponent<TMP_Text>();
        var corners = new Vector3[4];
        scoreLabel.rectTransform.GetWorldCorners(corners);
        Require(corners[0].x >= 0 && corners[2].x <= Screen.width, "Score label remains inside the viewport");
        var player = FindAnyObjectByType<PlayerController>();
        float initialX = player.transform.position.x;
        Require(Keyboard.current != null, "Keyboard device available for desktop input check");
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.D));
        yield return new WaitForSecondsRealtime(0.15f);
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
        yield return null;
        Require(player.transform.position.x > initialX, "Input System keyboard moves the player right");
        float rightX = player.transform.position.x;
        player.MoveLeft();
        yield return new WaitForSecondsRealtime(0.15f);
        player.StopMove();
        Require(player.transform.position.x < rightX, "Mobile movement callback moves the player left");
        GameUsabilityUI.Instance.ShowKickFeedback(false);
        yield return Capture("08-kick-feedback.png");
        GameManager.Instance.PauseForInterruption();
        Require(GameManager.Instance.State == GameState.Paused, "Interruption pauses gameplay");
        GameManager.Instance.TogglePause();
        for (int i = 0; i < 7; i++) GameManager.Instance.AddScore(1);
        Require(PlayerProfile.Store.BestScore == 7, "Gameplay score reached profile store");
        GameManager.Instance.TogglePause();
        Require(GameManager.Instance.State == GameState.Paused, "Pause works");
        GameManager.Instance.TogglePause();
        int beforeInvalid = PlayerProfile.Store.BestScore;
        gm.AddScore(-1);
        Require(GameObject.Find("ScoreText").GetComponent<TMP_Text>().text.StartsWith("Score: 7 "), "T15 Negative score input ignored");
        gm.AddScore(1); // isolate following test from an earlier negative-input failure
        gm.GameOver();
        yield return Capture("04-game-over-best.png");
        GameManager.Instance.RestartGame();
        yield return new WaitForSecondsRealtime(0.3f);
        Require(GameManager.Instance.State == GameState.Ready, "Restart returns to countdown");
        gm = GameManager.Instance;
        gm.GameOver();
        yield return new WaitForSecondsRealtime(4.2f);
        Require(gm.State == GameState.GameOver, "T16 Game over during countdown remains terminal");
        yield return Capture("10-terminal-state.png");
        GameManager.Instance.BackToMenu();
        yield return new WaitForSecondsRealtime(0.8f);
        Click("Player profile");
        yield return Capture("05-persistent-best.png");
        Click("Reset profile");
        yield return Capture("06-reset-confirmation.png");
        Require(PlayerProfile.Store.BestScore >= 7, "First reset click does not erase data");
        Click("Close");
        Click("Player profile");
        Require(PlayerProfile.Store.BestScore >= 7, "Closing reset confirmation preserves data");
        Click("Reset profile");
        Click("Reset profile");
        Require(!PlayerProfile.Store.HasProfile && PlayerProfile.Store.BestScore == 0, "Confirmed reset clears profile");
        yield return Capture("07-profile-reset.png");
        File.AppendAllText(Path.Combine(output, "unity-smoke.txt"), "COMPLETE: failures=" + failures + ". Automated UI callbacks and scene integration.\n" +
            "Scores were injected through GameManager.AddScore for this integration test; these are not human playtest results.\n");
        Application.Quit(failures == 0 ? 0 : 1);
    }

    private void Click(string objectName)
    {
        foreach (var button in FindObjectsByType<Button>())
            if (button.gameObject.name == objectName) { button.onClick.Invoke(); return; }
        throw new Exception("Button missing: " + objectName);
    }

    private IEnumerator Capture(string name)
    {
        yield return new WaitForSecondsRealtime(0.3f);
        yield return new WaitForEndOfFrame();
        var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(output, name), screenshot.EncodeToPNG());
        Destroy(screenshot);
    }

    private void Require(bool condition, string message)
    {
        File.AppendAllText(Path.Combine(output, "unity-smoke.txt"), (condition ? "PASS: " : "FAIL: ") + message + "\n");
        if (!condition) failures++;
    }
}
#endif
