"""Package committed source and actual evidence without Unity caches or local player saves."""
from pathlib import Path
import hashlib
import json
import shutil
import subprocess
import zipfile
from PIL import Image, ImageStat
from datetime import datetime, timezone

root = Path(__file__).resolve().parents[1]
personal = root / 'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D'
week = personal / 'Week_13'
evidence = week / 'Evidence'
evidence.mkdir(parents=True, exist_ok=True)
def git(*args): return subprocess.check_output(['git', *args], cwd=root).decode('utf-8').strip()
commit = git('rev-parse','HEAD')
branch = git('branch','--show-current')
repository = git('remote','get-url','origin')
tracked = subprocess.check_output(['git','ls-files','-z'],cwd=root).decode('utf-8').split('\0')
files = [f for f in tracked if f and not f.startswith(('Assets/_Recovery/', 'Submission/'))]
records = [{'path':f,'sha256':hashlib.sha256((root/f).read_bytes()).hexdigest()} for f in files]
apk = week / 'Fernandez_Clifford_John_PT5.apk'
metadata = {'recordedAtUTC':datetime.now(timezone.utc).isoformat(),'repository':repository,'branch':branch,
    'commit':commit,'publication':'Local commit only; not pushed to GitHub by this task.',
    'unity':'6000.6.2f1','files':records,
    'buildTraceability':'Android was built after the input-system migration. Subsequent changes affect only the editor build helper, the Windows-only evidence runner, tests, packaging and documentation; Android runtime code is unchanged.',
    'apk':{'name':apk.name,'bytes':apk.stat().st_size,'sha256':hashlib.sha256(apk.read_bytes()).hexdigest()}}
(evidence/'source-version.json').write_text(json.dumps(metadata,indent=2),encoding='utf-8')
for source,dest in [(root/'.utmp/week13-tests/results.json',evidence/'storage-tests.json'),
                    (root/'.utmp/week13-build/Android.txt',evidence/'android-build.txt'),
                    (root/'.utmp/week13-build/StandaloneWindows64.txt',evidence/'windows-build.txt')]:
    shutil.copy2(source,dest)
ui = root/'build/outputs/week13-verified'
if not (ui/'unity-smoke.txt').exists() or 'COMPLETE:' not in (ui/'unity-smoke.txt').read_text():
    raise RuntimeError('Complete the final Unity verification before packaging.')
runtime_log=(root/'build/outputs/week13-verified.log').read_text(errors='replace')
if 'Exception:' in runtime_log or 'Couldn\'t find the required resources' in runtime_log:
    raise RuntimeError('Resolve runtime errors before packaging.')
for screenshot in ui.glob('*.png'):
    if max(ImageStat.Stat(Image.open(screenshot).convert('RGB')).stddev) < 12:
        raise RuntimeError('Blank screenshot rejected: '+screenshot.name)
for f in list(ui.glob('*.png')) + list(ui.glob('unity-smoke.txt')): shutil.copy2(f,evidence/f.name)
with zipfile.ZipFile(week/'Fernandez_Clifford_John_PT5_Source.zip','w',zipfile.ZIP_DEFLATED) as archive:
    for f in files: archive.write(root/f,f)
    archive.writestr('SOURCE_REVISION.txt',f'Repository: {repository}\nBranch: {branch}\nCommit: {commit}\nLocal commit; not pushed by this task.\nArchive includes real asset files, not Git LFS pointer placeholders.\n')

(personal/'README.md').write_text(f'''# Week 13 submission

Student: Clifford John B. Fernandez
Student number: 23-10477
Game: Sipa Challenge 3D
Theme: Philippine Games and Sports
Engine: Unity 6000.6.2f1
Build: 1.0 (version code 1), Android ARM64, minimum Android 8.0 / API 26

## Contents

- `Week_13/Fernandez_Clifford_John_SA5.pdf`: theme/player analysis, mechanics, data inventory, data flow, integration and risks.
- `Week_13/Fernandez_Clifford_John_PT5.apk`: runnable Android test build.
- `Week_13/Fernandez_Clifford_John_PT5_Evidence.pdf`: real test outcomes, captioned screenshots and pending phone checks.
- `Week_13/Fernandez_Clifford_John_PT5_Disclosure.pdf`: AI/resource disclosure and remaining student review.
- `Week_13/Fernandez_Clifford_John_PT5_Source.zip`: committed Unity source with actual assets; no Library/Temp folders.
- `Week_13/Evidence/`: raw test outputs, build summaries, screenshots, source and APK hashes.

The reflection is intentionally still outside this folder at `../Review_Before_Submitting/Fernandez_Clifford_John_Week13_Reflection_DRAFT.pdf`.
Review and rewrite it in your own words, then save the approved PDF in Week_13 as `Fernandez_Clifford_John_Week13_Reflection.pdf`.

## Install and play

Copy the APK to a compatible Android phone, open it and allow installation from your chosen file manager if requested.
Open the game, choose Player profile to save a nickname (or play as a guest), then Play.
Move LEFT/RIGHT and KICK while the sipa is in range. Each successful kick gives one point; ground contact ends the round.
Desktop keyboard controls: A/Left Arrow, D/Right Arrow, Space.
Use Pause, Restart and Main Menu as needed. Reset profile asks for confirmation.

## Source version

Repository: {repository}
Branch: {branch}
Local commit: `{commit}`

This commit has not been pushed to GitHub. The included source ZIP contains the committed files and real image/font assets.
`Week_13/Evidence/source-version.json` records SHA-256 hashes to identify the exact source and APK.
APK SHA-256: `{metadata['apk']['sha256']}`

## Verification and remaining work

Storage tests and Windows automated integration checks passed. Windows and Android builds completed with zero errors.
Build warnings remain (including compressed app-icon quality and diagnostic-symbol/package warnings); see the evidence records.
No Android phone was connected, so actual installation, touch input, resume/relaunch and phone-screen usability are pending.
The profile uses local integrity checking, not encryption, account authentication or online anti-cheat.

Before upload: test the APK on your phone; finish the reflection in your own words; review AI disclosures and asset provenance;
ensure the repository revision is accessible to the instructor, or provide the included source archive according to their instructions.
Then upload this personal folder to the course folder and reopen every uploaded file to check it.
''',encoding='utf-8')
print(json.dumps({'commit':commit,'apkBytes':apk.stat().st_size,'sourceFiles':len(records),'personalFolder':str(personal)},indent=2))
