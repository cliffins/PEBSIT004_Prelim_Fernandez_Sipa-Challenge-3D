# Week 18 defense evidence index
Version 1.0.0-rc.1 | local tag pa2-week18-final-pc
Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34

## Five-minute rehearsal script (prepared, not recorded as performed)
0:00-0:40 Show version, credits and theme: timed sipa contacts, points and ground-loss condition.
0:40-1:20 Explain How to Play and create a nickname; no real personal data required.
1:20-2:20 Demonstrate movement, kick feedback, pause and natural game over.
2:20-3:00 Restart and return to menu; show saved best and cancel reset confirmation.
3:00-4:00 Explain GameManager state flow and LocalProfileStore atomic writes/HMAC limitations.
4:00-4:40 Show Week 15 defect evidence and Week 16 raw profiling measurements.
4:40-5:00 Disclose missing mobile install, settings and asset provenance; describe next validation steps.
Record actual elapsed time and answers after personally rehearsing. No rehearsal result is claimed here.

## Evidence map
- Evidence/Final_Run/unity-smoke.txt and extended-play.txt: candidate callbacks and natural-physics rounds.
- Evidence/Final_Run/12-credits.png: credits/version screenshot.
- Evidence/Final_Run/storage-tests.json: 15 isolated filesystem cases.
- Evidence/Final_Run/windows-build.txt: build result.
- Evidence/source-version.json: exact source revision and file hashes.
- Evidence/build-sha256.txt: packaged Windows archive identity.
- Evidence/repository-audit.json: limited secret-pattern scan and exclusions.
- Evidence/Week_15: baseline defects and corrections (historical).
- Evidence/Week_16: before/after profiling captures (historical; not this candidate).
- Licenses/: bundled font/package terms and provenance limitations.

## Defense prompts and key points
Why this theme? Movement, timing and keeping a sipa airborne define the decisions and loss condition.
How does state flow work? Ready -> Playing; pause remembers the previous state; GameOver stops the countdown.
Is the save secure? Integrity-protected locally, not encrypted; the local key does not provide server-grade anti-cheat.
Why optimize these functions? Recorded probes showed local processing cost; frame time stayed near the 60 FPS cap.
What is feature freeze? Preserve accepted mechanics and allow only verified release refinements.
What remains? Phone installation/testing, settings and rights review; student mock defense is not yet observed.

## Freeze and release procedure
No new mechanics/services. Fix only reproduced release issues; rebuild, rerun and update version/tag if code changes.
Keep local recovery scenes intact but exclude them from release source. Exclude build outputs, credentials and generated caches.
Do not claim Android readiness from a Windows test. Do not upload until the intended destination is selected by the student.

## Final completion boundary
PA2 presentation, personal viva, signed declaration and E3 require actual student/instructor completion. Do not use generated answers during a restricted exam. No exam answers or attendance results are supplied. Final_Run is a software-driven package verification, not an oral-defense record.
