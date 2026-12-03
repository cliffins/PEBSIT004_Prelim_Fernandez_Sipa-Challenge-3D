from pathlib import Path
import subprocess, hashlib, json, zipfile, shutil
from PIL import Image, ImageStat
root=Path(__file__).resolve().parents[1]
out=root/'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_14'
evidence=out/'Evidence'; evidence.mkdir(parents=True,exist_ok=True)
ui=root/'build/outputs/week14-final'
assert 'COMPLETE:' in (ui/'unity-smoke.txt').read_text(), 'Verification incomplete'
log=(root/'build/outputs/week14-final.log').read_text(errors='replace')
assert 'Exception:' not in log, 'Runtime exception needs investigation'
for p in ui.glob('*.png'):
    assert max(ImageStat.Stat(Image.open(p).convert('RGB')).stddev)>12, 'Blank capture'
    shutil.copy2(p,evidence/p.name)
shutil.copy2(ui/'unity-smoke.txt',evidence/'unity-smoke.txt')
shutil.copy2(root/'.utmp/week14-storage-tests/results.json',evidence/'storage-tests.json')
shutil.copy2(root/'.utmp/week14-build/StandaloneWindows64.txt',evidence/'windows-build.txt')
before=root/'build/outputs/week13-verified/04-game-over-best.png'
shutil.copy2(before,evidence/'before-week13-game-over.png')
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root).decode().strip()
files=[]
for folder in ['Assets','Packages','ProjectSettings']:
    files.extend(p for p in (root/folder).rglob('*') if p.is_file() and '_Recovery' not in p.parts)
files.extend(p for p in (root/'tools').rglob('*') if p.is_file() and not any(x in p.parts for x in ['bin','obj','__pycache__']))
files.extend(root/p for p in ['.gitignore','.gitattributes','README.md'])
records=[{'path':str(p.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files]
with zipfile.ZipFile(out/'Fernandez_Clifford_John_PT6_Source.zip','w',zipfile.ZIP_DEFLATED) as z:
    for p in files:z.write(p,p.relative_to(root))
with zipfile.ZipFile(out/'Fernandez_Clifford_John_PT6_Windows.zip','w',zipfile.ZIP_DEFLATED) as z:
    for p in (root/'build/week14-windows').rglob('*'):
        if p.is_file():z.write(p,p.relative_to(root/'build/week14-windows'))
metadata={'commit':commit,'scope':'Windows PC only; no participant results or Android gameplay evidence','files':records}
(evidence/'source-version.json').write_text(json.dumps(metadata,indent=2))
(out/'README.md').write_text(f'''# Week 14 PT6

Clifford John B. Fernandez | 23-10477 | Sipa Challenge 3D

Extract the complete Windows ZIP into a folder, then run Sipa Challenge 3D.exe. Keep its Data folder and DLL files together.
Controls: A/D or arrow keys to move; Space to kick. Buttons also support mouse input. Pause stops countdown or play; returning after a focus interruption requires Resume.

Contents: PT6 report, Windows build, source ZIP, evidence, blank playtest sheets and a reflection draft.
The worksheets and reflection draft are preparation materials, not completed participant evidence or a final personal reflection.
The report follows Castillo_Janelle_Ann_PT6.pdf as a format reference.

Source revision: {commit}
Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34
Local revision only; not pushed by this task. Exact source hashes are in Evidence/source-version.json.

Verified: automated Windows integration checks, storage regression tests and Windows build.
Not verified: three independent testers, Android gameplay, phone touch behavior or cross-platform operation.
PC-only work does not complete those module requirements. No participant counts, comments or timings have been invented.

AI assistance: ChatGPT/Codex assisted with implementation, audit, automated checks and documents. Review the code and revise the reflection in your own words.
''',encoding='utf-8')
print('Week 14 packaged at '+commit)
