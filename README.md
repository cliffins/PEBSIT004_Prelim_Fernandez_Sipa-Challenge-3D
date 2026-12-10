# Sipa Challenge 3D

| Field | Details |
|---|---|
| Student | Clifford John B. Fernandez |
| Student number | 23-10477 |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Theme | Philippine Games and Sports |
| Platform | Windows PC submission |
| Engine | Unity 6000.6.2f1, C# |
| Repository | https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D |
| Submission tag | `pa2-week18-final-pc` |
| Submission source commit | `fe8e0cf55cb8edb2078b643d15f614c02f964f83` |
| Game version | `1.0.0-rc.1` |
| Last updated | December 6, 2026 |

## The game

Sipa Challenge 3D is a single-player game based on the Filipino game of sipa.
Move beneath the sipa and kick it before it touches the ground. Each successful
kick adds one point. Ground contact ends the round, and the player can restart
to try for a higher score.

An optional local player profile saves a nickname and best score on the same
computer. Guest play is available, but guest scores are not saved. No internet
connection or online account is required.

ChatGPT/Codex assisted with implementation, test harnesses, profiling, corrections,
packaging and documentation. The existing artwork was reported as coming from
ChatGPT. Assistance and available license information are recorded in the
submission documents and `Licenses` folder.

## Installation

**Windows:** extract `Fernandez_Clifford_John_PA2_Windows.zip` into a folder, then
run `Sipa Challenge 3D.exe`. Keep the executable, Data folder and all accompanying
files together. Do not run the game directly from inside the ZIP.

**From source:** extract `Fernandez_Clifford_John_PA2_Source.zip`, add the extracted
Unity project through Unity Hub, and open it with Unity **6000.6.2f1**. Allow Unity
to import the assets, then open `Assets/Scenes/StartScene.unity` and press Play.
Alternatively, clone the repository above and check out `pa2-week18-final-pc`
to open the final submission source snapshot. Open the project in Unity Hub
with the same editor version.

The final Windows archive contains the unchanged Week 17 release candidate,
version `1.0.0-rc.1`, built from commit
`878f71a3f9e95735e2afcdb3bdda99fe7b1c1a97`. The Week 18 tag identifies the final
source and documentation snapshot; it does not identify a new game binary.

## Controls

| Action | Keyboard | On-screen control |
|---|---|---|
| Move left | A or Left Arrow | Hold LEFT with the mouse |
| Move right | D or Right Arrow | Hold RIGHT with the mouse |
| Kick | Space | Click KICK |
| Pause or resume | Use the mouse | PAUSE, then Resume |
| Restart after game over | Use the mouse | RESTART |
| Return to title screen | Use the mouse | MAIN MENU |
| View instructions | Use the mouse | HOW TO PLAY on the title screen |
| Save a nickname | Use the mouse and keyboard | Player profile on the title screen |

Wait for the ready countdown before playing. Move close enough to the sipa
before kicking; a missed kick does not award points. Switching away from the
game window pauses the round. Return to the window and choose Resume to continue.

## Submission contents

The following files belong to the separately prepared Week 18 submission folder.
Generated builds, reports and evidence are excluded from Git; they are not
downloads included in this repository.

- `Fernandez_Clifford_John_PA2_Final_Report.pdf` ? final milestone report.
- `Fernandez_Clifford_John_PA2_Technical_Documentation.pdf` ? architecture, local data and implementation details.
- `Fernandez_Clifford_John_PA2_User_Guide.pdf` ? installation and playing instructions.
- `Fernandez_Clifford_John_Week18_Reflection.pdf` ? Week 18 reflection.
- `Fernandez_Clifford_John_PA2_Presentation.pptx` ? presentation slides.
- `Fernandez_Clifford_John_PA2_Originality_Declaration.docx` ? editable declaration for review and signature; submit the signed PDF version.
- `Fernandez_Clifford_John_PA2_Windows.zip` ? complete playable Windows build.
- `Fernandez_Clifford_John_PA2_Source.zip` ? Unity source snapshot.
- `Evidence/` ? recorded checks, screenshots and supporting evidence.
- `Licenses/` ? available third-party license records.
- `Defense_Evidence_Index.md` ? demonstration preparation and evidence index.
- `SHA256SUMS.txt` ? file hashes for checking package integrity.

## Known limitations

- This submission provides a Windows build. Android installation, touch controls
  and phone performance have not been verified.
- Independent player feedback from three participants has not been verified.
- Profiles are local to one device, with no cloud sync, online account or multiplayer.
- Save integrity protection is not encryption or server-grade anti-cheat.
- There is no separate settings screen, volume control or control remapping.
- Complete generation and provenance records for the existing artwork are unavailable.
- The prepared slides and evidence do not establish completion of the personal
  demonstration, viva or E3 examination.

## Commit identity correction

On December 11, 2026, commit and tag attribution was corrected to the GitHub
account `cliffins`. Source trees and game binaries were unchanged. Existing
reports and source archives may contain the earlier commit IDs; use
[COMMIT_ID_MAPPING.md](COMMIT_ID_MAPPING.md) to resolve them.
