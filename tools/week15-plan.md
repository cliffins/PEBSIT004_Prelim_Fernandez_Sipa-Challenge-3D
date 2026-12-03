# Week 15 AS3 test plan

Game: Sipa Challenge 3D | Philippine Games and Sports
Starting game revision: 501f18c9f05fb18aaf249d1f2bc33d0264260171 (main).
Engine: Unity 6000.6.2f1. Build: Windows x64 Development, SIPA_EVIDENCE.
Configurations: 1280x720 and 1024x768, windowed Direct3D11 on this Windows host.
These are desktop configurations, not separate physical devices or approved mobile emulator profiles.

## Acceptance criteria
Navigation, nickname validation, score persistence, reset confirmation, input callbacks, pause and restart must pass. Negative score awards must not reduce the round score. A terminal game-over state must not be reversed by a pending countdown. No runtime exception may occur. Storage regression must preserve data under invalid or unavailable storage conditions.

## Execution and evidence
Use Week15Build.Windows, then run with -week15Evidence <fresh output folder> and the specified window dimensions. Runner uses isolated profile data, injected keyboard events, UI callbacks and controlled score inputs. It is not human usability evidence. Record baseline failures before correcting production code; rerun both configurations on the same corrected binary. Execute tools/Week13Checks against a fresh Week 15 fixture directory.

## Requirements-to-test traceability
R01 navigation/instructions -> menu How to Play captures, restart and return to menu checks.
R02 validated local profile -> invalid/valid nickname and filesystem nickname boundaries.
R03 controls -> keyboard right and pointer left callback checks; actual phone input deferred.
R04 scoring/persistence -> seven-point store check, negative award T15 and storage monotonic-score checks.
R05 pause/interruption -> interruption state, pause/resume and countdown freeze T14.
R06 game-over/restart -> restart countdown and terminal-state boundary T16.
R07 reset safety -> first-click, cancellation and confirmed reset; filesystem failed reset.
R08 UI layout -> score viewport assertion and screenshots at both window sizes.
R09 failure recovery -> malformed/integrity/locked/unavailable filesystem fixtures.

## Dependencies and risks
Build depends on Unity import and compilation. Integration tests depend on visible game rendering; wait for application exit before launching another profile. Timing can be affected by focus changes. Record environment and raw logs. Code review suggests negative score inputs and countdown cancellation warrant boundary tests; they are hypotheses until executed.

## Deferred or not applicable
Android physical-device and approved emulator testing: deferred, no recorded approval/device session.
Low-memory/low-storage device behavior and touch layout: deferred.
Audio controls, network interruption and multiplayer isolation: not applicable to current offline game features.
Extended coverage: a minimum 120-second real-physics session per configuration, multiple rounds, 50 ms kick cadence, movement following the sipa, 20-toggle pause bursts, 100 input triplets while paused, and 500 input triplets at game-over. No sipa position or score injection during this session. Longer soak and physical touch remain deferred.

Harness note: resume expected focus-loss pauses during extended rounds, then wait for GroundFail to end the round. The initial interrupted-run log is preserved separately; it is not relabelled as passed.
