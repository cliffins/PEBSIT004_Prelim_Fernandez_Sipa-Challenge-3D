from pathlib import Path
import subprocess, hashlib, json, zipfile, shutil
from PIL import Image, ImageStat
root=Path(__file__).resolve().parents[1]
out=root/'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_15'
evidence=out/'Evidence'; evidence.mkdir(parents=True,exist_ok=True)
ui=root/'build/outputs/week15-stress-1280'
assert 'COMPLETE: failures=0.' in (ui/'unity-smoke.txt').read_text(), 'Verification incomplete'
log=(root/'build/outputs/week15-stress-1280.log').read_text(errors='replace')
assert 'Exception:' not in log, 'Runtime exception needs investigation'
assert 'COMPLETE: failures=0.' in (root/'build/outputs/week15-stress-1024/unity-smoke.txt').read_text()
assert 'Exception:' not in (root/'build/outputs/week15-stress-1024.log').read_text(errors='replace')
for p in ui.glob('*.png'):
    assert max(ImageStat.Stat(Image.open(p).convert('RGB')).stddev)>12, 'Blank capture'
    shutil.copy2(p,evidence/p.name)
shutil.copy2(ui/'unity-smoke.txt',evidence/'unity-smoke.txt')
shutil.copy2(ui/'extended-play.txt',evidence/'extended-play.txt')
shutil.copy2(root/'.utmp/week15-storage-tests/results.json',evidence/'storage-tests.json')
shutil.copy2(root/'.utmp/week15-build/StandaloneWindows64.txt',evidence/'windows-build.txt')
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root).decode().strip()
files=[]
for folder in ['Assets','Packages','ProjectSettings']:
    files.extend(p for p in (root/folder).rglob('*') if p.is_file() and '_Recovery' not in p.parts and 'GDKEditionAutoGen' not in p.parts and not p.name.startswith('PerformanceTestRun') and p.name != 'GDKEditionAutoGen.meta')
files.extend(p for p in (root/'tools').rglob('*') if p.is_file() and not any(x in p.parts for x in ['bin','obj','__pycache__']))
files.extend(root/p for p in ['.gitignore','.gitattributes','README.md'])
records=[{'path':str(p.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files]
with zipfile.ZipFile(out/'Fernandez_Clifford_John_AS3_Source.zip','w',zipfile.ZIP_DEFLATED) as z:
    for p in files:z.write(p,p.relative_to(root))
with zipfile.ZipFile(out/'Fernandez_Clifford_John_AS3_Windows.zip','w',zipfile.ZIP_DEFLATED) as z:
    for p in (root/'build/week15-windows').rglob('*'):
        if p.is_file():z.write(p,p.relative_to(root/'build/week15-windows'))
metadata={'commit':commit,'scope':'Windows PC only; no participant results or Android gameplay evidence','files':records}
(evidence/'source-version.json').write_text(json.dumps(metadata,indent=2))
(evidence/'build-sha256.txt').write_text(hashlib.sha256((out/'Fernandez_Clifford_John_AS3_Windows.zip').read_bytes()).hexdigest()+'  Fernandez_Clifford_John_AS3_Windows.zip\n')
for profile in ['week15-baseline','week15-stress-1024','week15-extended-1280']:
    source=root/'build/outputs'/profile
    dest=evidence/profile
    dest.mkdir(exist_ok=True)
    for p in source.glob('*'):
        if p.is_file(): shutil.copy2(p,dest/p.name)
shutil.copy2(root/'tools/week15-plan.md',out/'Test_Plan.md')
(out/'README.md').write_text(f"""# Week 15 AS3 milestone
Clifford John B. Fernandez | 23-10477 | Sipa Challenge 3D

Extract the complete Windows ZIP and run Sipa Challenge 3D.exe. A/D or arrow keys move; Space kicks.
Source commit: {commit}. Local only; not pushed.
Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34

Read AS3.pdf for traceability, executed results, defect corrections and conditional acceptance.
Two Windows window configurations are covered. They are not approved Android device/emulator profiles.
Reflection has no draft label. Review its wording and supply your personal account and authenticity confirmation before claiming it as your own experience.
ChatGPT/Codex assisted with code, checks and documents; evidence describes its execution method.
""",encoding='utf-8')
print('Week 15 package created at '+commit)
