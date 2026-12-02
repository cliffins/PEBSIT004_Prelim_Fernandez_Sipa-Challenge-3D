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
public sealed class Week13EvidenceRunner : MonoBehaviour
{
    private string output;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-week13Evidence");
        if (index < 0 || index + 1 >= args.Length) return;
        var runner = new GameObject("Week 13 verification").AddComponent<Week13EvidenceRunner>();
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
        // Freeze the physical sipa immediately after countdown to isolate the scoring/UI integration.
        while (GameManager.Instance.State == GameState.Ready) yield return null;
        FindAnyObjectByType<SipaController>().SetFrozen(true);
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
        for (int i = 0; i < 7; i++) GameManager.Instance.AddScore(1);
        Require(PlayerProfile.Store.BestScore == 7, "Gameplay score reached profile store");
        GameManager.Instance.TogglePause();
        Require(GameManager.Instance.State == GameState.Paused, "Pause works");
        GameManager.Instance.TogglePause();
        GameManager.Instance.GameOver();
        yield return Capture("04-game-over-best.png");
        GameManager.Instance.RestartGame();
        yield return new WaitForSecondsRealtime(0.3f);
        Require(GameManager.Instance.State == GameState.Ready, "Restart returns to countdown");
        GameManager.Instance.BackToMenu();
        yield return new WaitForSecondsRealtime(0.8f);
        Click("Player profile");
        yield return Capture("05-persistent-best.png");
        Click("Reset profile");
        yield return Capture("06-reset-confirmation.png");
        Require(PlayerProfile.Store.BestScore == 7, "First reset click does not erase data");
        Click("Close");
        Click("Player profile");
        Require(PlayerProfile.Store.BestScore == 7, "Closing reset confirmation preserves data");
        Click("Reset profile");
        Click("Reset profile");
        Require(!PlayerProfile.Store.HasProfile && PlayerProfile.Store.BestScore == 0, "Confirmed reset clears profile");
        yield return Capture("07-profile-reset.png");
        File.AppendAllText(Path.Combine(output, "unity-smoke.txt"), "COMPLETE: automated UI callbacks and scene integration passed.\n" +
            "Scores were injected through GameManager.AddScore for this integration test; these are not human playtest results.\n");
        Application.Quit(0);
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
        if (!condition) { Application.Quit(1); throw new Exception(message); }
    }
}
#endif
