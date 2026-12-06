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
public sealed class Week17EvidenceRunner : MonoBehaviour
{
    private string output;
    private int failures;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, "-week17Evidence");
        if (index < 0 || index + 1 >= args.Length) return;
        var runner = new GameObject("Week 17 verification").AddComponent<Week17EvidenceRunner>();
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
        Require(Application.version == "1.0.0-rc.1", "R17 Release version is displayed by the build");
        Click("Credits");
        Require(GameObject.Find("Credits dialog") != null, "R18 Credits dialog opens");
        yield return Capture("12-credits.png");
        Click("Close credits");
        Require(GameObject.Find("Credits dialog") == null, "R19 Credits dialog closes");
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
        yield return ExtendedPlay();
        File.AppendAllText(Path.Combine(output, "unity-smoke.txt"), "COMPLETE: failures=" + failures + ". Automated UI callbacks and scene integration.\n" +
            "Scores were injected through GameManager.AddScore for this integration test; these are not human playtest results.\n");
        Application.Quit(failures == 0 ? 0 : 1);
    }

    private IEnumerator ExtendedPlay()
    {
        PlayerProfile.Store.SaveNickname("StressPlayer", out _);
        float started = Time.realtimeSinceStartup;
        int rounds = 0, kicks = 0, successfulRounds = 0, pauses = 0;
        bool bounded = true, stopped = true, terminal = true;
        while (Time.realtimeSinceStartup - started < 120f)
        {
            SceneManager.LoadScene("GameScene");
            yield return new WaitForSecondsRealtime(.4f);
            var gm = GameManager.Instance;
            while (gm.State == GameState.Ready || gm.State == GameState.Paused)
            {
                if (gm.State == GameState.Paused) gm.TogglePause();
                yield return null;
            }
            var player = FindAnyObjectByType<PlayerController>();
            var sipa = FindAnyObjectByType<SipaController>();
            float roundStart = Time.realtimeSinceStartup, nextKick = 0, nextPause = roundStart + 2;
            while ((gm.State == GameState.Playing || gm.State == GameState.Paused) && Time.realtimeSinceStartup - roundStart < 20f)
            {
                if (gm.State == GameState.Paused) { gm.TogglePause(); yield return null; continue; }
                float dx = sipa.transform.position.x - player.transform.position.x;
                if (dx > .12f) player.MoveRight();
                else if (dx < -.12f) player.MoveLeft();
                else player.StopMove();
                if (Time.realtimeSinceStartup >= nextKick)
                {
                    // Real kick-zone detection and physics; no score or position injection.
                    player.Kick(); kicks++; nextKick = Time.realtimeSinceStartup + .05f;
                }
                bounded &= Mathf.Abs(player.transform.position.x) <= 4.01f;
                if (Time.realtimeSinceStartup >= nextPause)
                {
                    for (int i = 0; i < 20; i++) gm.TogglePause();
                    gm.TogglePause();
                    Vector3 held = player.transform.position;
                    for (int i = 0; i < 100; i++) { player.MoveLeft(); player.MoveRight(); player.Kick(); }
                    yield return new WaitForSecondsRealtime(.15f);
                    stopped &= gm.State == GameState.Paused && Vector3.Distance(held, player.transform.position) < .001f;
                    gm.TogglePause(); pauses++; nextPause = Time.realtimeSinceStartup + 2;
                }
                yield return null;
            }
            player.StopMove();
            // Let gravity and GroundFail finish the round, without calling GameOver.
            float deadline = Time.realtimeSinceStartup + 12;
            while ((gm.State == GameState.Playing || gm.State == GameState.Paused) && Time.realtimeSinceStartup < deadline)
            {
                if (gm.State == GameState.Paused) gm.TogglePause();
                yield return null;
            }
            terminal &= gm.State == GameState.GameOver;
            string score = GameObject.Find("ScoreText").GetComponent<TMP_Text>().text;
            if (!score.StartsWith("Score: 0 ")) successfulRounds++;
            string before = score;
            for (int i = 0; i < 500; i++) { player.Kick(); player.MoveLeft(); player.MoveRight(); }
            yield return null;
            terminal &= gm.State == GameState.GameOver && GameObject.Find("ScoreText").GetComponent<TMP_Text>().text == before;
            rounds++;
            File.AppendAllText(Path.Combine(output, "extended-play.txt"), "Round " + rounds + ": " + score + "; terminal=" + gm.State + "\n");
            if (rounds == 1) yield return Capture("11-physics-round.png");
        }
        Require(rounds >= 3 && Time.realtimeSinceStartup - started >= 120, "T17 Two-minute natural-physics session completes multiple rounds");
        Require(successfulRounds > 0, "T18 Real kick-zone contacts award points");
        Require(bounded, "T19 Tracking input stays within movement bounds");
        Require(pauses > 0 && stopped, "T20 Rapid pause and paused input preserve stopped movement");
        Require(terminal, "T21 Ground collision ends rounds and game-over rejects rapid input");
        Require(kicks >= 100, "T22 At least 100 timed kick attempts execute");
        File.AppendAllText(Path.Combine(output, "extended-play.txt"), "DurationSeconds=" + (Time.realtimeSinceStartup-started) + "; rounds=" + rounds + "; kicks=" + kicks + "; scoredRounds=" + successfulRounds + "; pauseBursts=" + pauses + "\n");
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
