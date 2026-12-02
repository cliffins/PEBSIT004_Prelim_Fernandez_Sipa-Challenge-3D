# Sipa Challenge 3D

Clifford John B. Fernandez | 23-10477  
Theme: Philippine Games and Sports  
Course: MOBILE DEV 002 | Week 13

Unity editor: **6000.6.2f1**. Target: Android (ARM64, Android 8.0/API 26 or later). The existing Windows keyboard controls are retained.

## Play and install

The Android test APK is in `Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_13/Fernandez_Clifford_John_PT5.apk`.

1. Copy the APK to your Android phone and open it. Permit installation from the chosen file manager if Android asks.
2. Open Sipa Challenge 3D. Choose **Player profile** to save a nickname, or play as a guest.
3. Tap **Play**. Move under the sipa and kick while it is in range. A successful kick adds one point; ground contact ends the round.
4. Use pause, restart and main menu as needed. Registered local profiles keep their best score after closing the game.

Mobile controls: **LEFT**, **RIGHT**, **KICK**. Desktop controls: **A / Left Arrow**, **D / Right Arrow**, **Space**.

This is a locally built test APK, not a Play Store release. Installation and touch/lifecycle behavior still need verification on an actual phone; no Android device was connected during automated verification.

## Week 13 local profile

- One optional nickname per installation, 2-20 characters. Use a nickname rather than personal information.
- Best score saves after each new record. Guest rounds do not persist scores.
- Rename keeps the best score. Reset asks for confirmation and clears both nickname and best score.
- Invalid/corrupt saves fail safely and require explicit reset before saving again.
- Temporary-file replacement protects against partial writes. Specific temporary Windows file locks receive a short bounded retry.
- HMAC-SHA256 checks integrity using a randomly generated local key. This is not encryption, authentication or server-side anti-cheat. Full access to both save and key defeats this protection.

Data location: `Application.persistentDataPath/SipaProfile/`. `profile.dat` stores the nickname, best score, format metadata and integrity tag. `profile.key` holds the local random key. Reset retains the key and replaces the profile with an empty one; no old-profile backup is retained. OS backups and forensic erasure are outside this feature.

## Source and verification

Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34

Run `git rev-parse HEAD` for the local revision. The generated submission README and `Week_13/Evidence/source-version.json` record the packaged revision and file hashes. The local commit is not automatically uploaded to GitHub.

Open the project in Unity Hub with Unity 6000.6.2f1. Build scenes: `Assets/Scenes/StartScene.unity`, then `Assets/Scenes/GameScene.unity`.

Storage checks (requires .NET 10 SDK):

```powershell
dotnet run --project tools/Week13Checks -- .utmp/week13-tests
```

The tests create isolated fixtures and never target the normal game profile. Unity batch build entry points are `Week13Build.Windows` and `Week13Build.Android`. The Windows evidence build includes an opt-in `-week13Evidence <output-folder>` runner. The Android submission excludes that runner. Evidence scores are controlled integration inputs, not human playtest results.

Actual checks: 15 storage cases passed; automated Unity integration checks passed; Windows and Android builds completed with zero errors. See the evidence report for warnings, limits and pending phone checks.

## Credits and assistance

The student reported ChatGPT assistance for the existing images and scripts. Codex/ChatGPT assisted with the Week 13 code, tests, evidence and reports. Unity and TextMesh Pro retain their respective licenses. See the disclosure PDF for the provenance information still to review.

The reflection draft is in `Submission/Review_Before_Submitting/`. It must be reviewed and rewritten in the student's own words before submission. Reports and generated screenshots are in the personal submission folder; generated build/cache directories are not source deliverables.
