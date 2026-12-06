from pathlib import Path
import subprocess, hashlib, json, zipfile, shutil
from PIL import Image, ImageStat
root=Path(__file__).resolve().parents[1]
out=root/'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_17'
evidence=out/'Evidence'; evidence.mkdir(parents=True,exist_ok=True)
ui=root/'build/outputs/week17-clean'
assert 'COMPLETE: failures=0.' in (ui/'unity-smoke.txt').read_text(), 'Verification incomplete'
log=(root/'build/outputs/week17-clean.log').read_text(errors='replace')
assert 'Exception:' not in log, 'Runtime exception needs investigation'


for p in ui.glob('*.png'):
    assert max(ImageStat.Stat(Image.open(p).convert('RGB')).stddev)>12, 'Blank capture'
    shutil.copy2(p,evidence/p.name)
shutil.copy2(ui/'unity-smoke.txt',evidence/'unity-smoke.txt')
shutil.copy2(ui/'extended-play.txt',evidence/'extended-play.txt')
shutil.copy2(root/'.utmp/week17-storage-tests/results.json',evidence/'storage-tests.json')
shutil.copy2(root/'.utmp/week17-build/StandaloneWindows64.txt',evidence/'windows-build.txt')

commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root).decode().strip()
files=[]
for folder in ['Assets','Packages','ProjectSettings']:
    files.extend(p for p in (root/folder).rglob('*') if p.is_file() and '_Recovery' not in p.parts and 'GDKEditionAutoGen' not in p.parts and not p.name.startswith('PerformanceTestRun') and p.name != 'GDKEditionAutoGen.meta')
files.extend(p for p in (root/'tools').rglob('*') if p.is_file() and not any(x in p.parts for x in ['bin','obj','__pycache__']))
files.extend(root/p for p in ['.gitignore','.gitattributes','README.md'])
records=[{'path':str(p.relative_to(root)).replace('\\','/'),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in files]
with zipfile.ZipFile(out/'Fernandez_Clifford_John_PT7_Source.zip','w',zipfile.ZIP_DEFLATED) as z:
    for p in files:z.write(p,p.relative_to(root))
shutil.copy2(root/'build/outputs/week17-candidate.zip',out/'Fernandez_Clifford_John_PT7_Windows.zip')
metadata={'commit':commit,'scope':'Windows PC only; no participant results or Android gameplay evidence','files':records}
(evidence/'source-version.json').write_text(json.dumps(metadata,indent=2))
(evidence/'build-sha256.txt').write_text(hashlib.sha256((out/'Fernandez_Clifford_John_PT7_Windows.zip').read_bytes()).hexdigest()+'  Fernandez_Clifford_John_PT7_Windows.zip\n')
shutil.copy2(root/'.utmp/week17-audit/repository-audit.json',evidence/'repository-audit.json')
shutil.copy2(root/'tools/week17-defense.md',out/'Defense_Evidence_Index.md')
licenses=out/'Licenses';licenses.mkdir(exist_ok=True)
shutil.copy2(root/'Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt',licenses/'LiberationSans-OFL.txt')
shutil.copy2(root/'Packages/manifest.json',licenses/'package-manifest.json')
for package in (root/'Library/PackageCache').glob('*'):
 for source in package.glob('LICENSE*'):
  if source.is_file():shutil.copy2(source,licenses/(package.name+'-'+source.name))
(licenses/'Credits.txt').write_text("Clifford John B. Fernandez - Sipa Challenge 3D\nUser-reported artwork/code assistance: ChatGPT. Generation history and complete asset provenance not supplied.\nImplementation, testing and documentation assistance: ChatGPT/Codex.\nUnity engine/packages: respective copyright holders and bundled terms.\nLiberation Sans: SIL Open Font License 1.1, included.\nNo assertion of full redistribution clearance; review all assets before public distribution.\n")
(evidence/'commits.txt').write_text(subprocess.check_output(['git','log','-8','--oneline'],cwd=root).decode())
(out/'README.md').write_text(f"""# Week 17 PT7 milestone
Clifford John B. Fernandez | 23-10477 | Sipa Challenge 3D

Extract the complete Windows ZIP and run Sipa Challenge 3D.exe. A/D or arrow keys move; Space kicks.
Source commit: {commit}. Local only; not pushed.
Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34

Read PT7.pdf, the technical documentation, user guide and defense index.
Candidate 1.0.0-rc.1, tag v1.0.0-rc.1-week17. Windows package extracted fresh and run with isolated profile data. Target Android clean install and personal mock defense remain unverified. Settings and full asset provenance remain limitations.
Review the reflection before submission.
ChatGPT/Codex assisted with code, checks and documents; evidence describes its execution method.
""",encoding='utf-8')
print('Week 17 package created at '+commit)
