"""Generate the Week 13 reports from inspected source and actual test artifacts.
Run with the Codex bundled Python (reportlab and pypdf). No invented playtest data.
"""
from pathlib import Path
from xml.sax.saxutils import escape
import json
import hashlib
import subprocess
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, Image, Flowable
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.enums import TA_LEFT
from reportlab.lib.pagesizes import A4

ROOT = Path(__file__).resolve().parents[1]
PERSONAL = ROOT / 'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D'
WEEK = PERSONAL / 'Week_13'
REVIEW = ROOT / 'Submission/Review_Before_Submitting'
EVIDENCE = WEEK / 'Evidence'
for directory in (PERSONAL, WEEK, REVIEW, EVIDENCE): directory.mkdir(parents=True, exist_ok=True)
PREFIX = 'Fernandez_Clifford_John'
styles = getSampleStyleSheet()
styles.add(ParagraphStyle(name='ReportTitle', fontName='Helvetica-Bold', fontSize=23, leading=28, textColor=colors.HexColor('#163143'), spaceAfter=14))
styles.add(ParagraphStyle(name='Deck', fontName='Helvetica', fontSize=11, leading=16, textColor=colors.HexColor('#385161'), spaceAfter=16))
styles.add(ParagraphStyle(name='BodyCopy', fontName='Helvetica', fontSize=10, leading=14, spaceAfter=7))
styles.add(ParagraphStyle(name='SectionTitle', fontName='Helvetica-Bold', fontSize=13, leading=17, spaceBefore=8, spaceAfter=6, keepWithNext=True))
styles.add(ParagraphStyle(name='SmallCopy', fontName='Helvetica', fontSize=8.4, leading=12, spaceAfter=6, wordWrap='CJK'))
styles.add(ParagraphStyle(name='CellCopy', fontName='Helvetica', fontSize=8.8, leading=12))
styles.add(ParagraphStyle(name='CellHead', fontName='Helvetica-Bold', fontSize=8.8, leading=12, textColor=colors.white))

def p(text, style='BodyCopy'): return Paragraph(text, styles[style])
def h(text): return p(text, 'SectionTitle')
def table(headers, rows, widths):
    data = [[p(escape(str(t)), 'CellHead') for t in headers]] + [[p(escape(str(t)), 'CellCopy') for t in row] for row in rows]
    t = Table(data, colWidths=widths, repeatRows=1, hAlign='LEFT')
    t.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#163143')),
        ('VALIGN',(0,0),(-1,-1),'TOP'),('LEFTPADDING',(0,0),(-1,-1),8),('RIGHTPADDING',(0,0),(-1,-1),8),
        ('TOPPADDING',(0,0),(-1,-1),6),('BOTTOMPADDING',(0,0),(-1,-1),6),
        ('ROWBACKGROUNDS',(0,1),(-1,-1),[colors.HexColor('#f0f5f6'),colors.white]),
        ('LINEBELOW',(0,0),(-1,0),1,colors.HexColor('#10686c'))]))
    return t

def cover(title, subtitle):
    return [p(title, 'ReportTitle'),p(subtitle, 'Deck'),p('Clifford John B. Fernandez | 23-10477<br/>Sipa Challenge 3D | Philippine Games and Sports<br/>MOBILE DEV 002 | Week 13 | Unity 6000.6.2f1', 'SmallCopy'),Spacer(1,12)]

def footer(canvas, doc):
    canvas.setFont('Helvetica',8)
    canvas.setFillColor(colors.HexColor('#385161'))
    canvas.drawString(45,29,'Sipa Challenge 3D  /  Week 13')
    canvas.drawRightString(A4[0]-45,29,str(doc.page))

def build(path, story):
    SimpleDocTemplate(str(path), pagesize=A4, rightMargin=45,leftMargin=45,topMargin=42,bottomMargin=48,
        title=path.stem,author='Clifford John B. Fernandez; AI assistance disclosed').build(story,onFirstPage=footer,onLaterPages=footer)

class FlowDiagram(Flowable):
    def __init__(self): super().__init__(); self.width=500; self.height=245
    def draw(self):
        c=self.canv
        boxes=[(0,167,145,60,'Player','Nickname / kick input'),(178,167,145,60,'Game and menu','Validate / score / reset'),(355,167,145,60,'Profile store','Verify / commit / load'),
            (355,45,145,73,'Device files','profile.dat + profile.key'),(0,45,322,73,'Player feedback','Nickname, best score, errors, reset confirmation')]
        for x,y,w,hh,title,body in boxes:
            c.setFillColor(colors.HexColor('#f0f5f6'));c.setStrokeColor(colors.HexColor('#10686c'));c.roundRect(x,y,w,hh,5,fill=1)
            c.setFillColor(colors.HexColor('#163143'));c.setFont('Helvetica-Bold',10);c.drawCentredString(x+w/2,y+hh-20,title)
            c.setFont('Helvetica',8);c.drawCentredString(x+w/2,y+hh-38,body)
        def arrow(x1,y1,x2,y2):
            c.setStrokeColor(colors.HexColor('#10686c'));c.line(x1,y1,x2,y2)
            if x2>x1:c.line(x2,y2,x2-5,y2+3);c.line(x2,y2,x2-5,y2-3)
            elif x2<x1:c.line(x2,y2,x2+5,y2+3);c.line(x2,y2,x2+5,y2-3)
            else:c.line(x2,y2,x2-3,y2+5);c.line(x2,y2,x2+3,y2+5)
        arrow(145,195,178,195);arrow(323,195,355,195);arrow(427,167,427,118);arrow(355,82,322,82);arrow(250,167,250,118)
        c.setFont('Helvetica',8);c.setFillColor(colors.HexColor('#385161'));c.drawString(0,15,'Local device boundary: no account, online leaderboard or cloud save is implemented.')

story=cover('Theme player and integration analysis','SA5 | An offline player profile for a Filipino sipa game')
story += [h('Game purpose and theme'),p('Sipa Challenge 3D adapts the timing and footwork of sipa into a short, repeatable game. The player moves beneath a falling sipa and kicks while it is inside the kick zone. Each successful kick adds one point; ground contact ends the round. The Philippine Games and Sports theme is expressed through these actions and consequences, as well as the artwork and title.'),
h('Theme to mechanics justification'),table(['Theme element','Implemented mechanic','Player decision and feedback'],[
('Keeping the sipa airborne','Rigidbody gravity and kick impulse','Follow its position and time the next kick; successful kicks add points.'),
('Footwork and control','Horizontal movement and a limited kick zone','Move into reach instead of pressing kick anywhere.'),
('Repeated practice','Countdown, game over, retry, local best score','Try to improve a personal record over several rounds.'),
('Accessible introduction','Menu instructions and mobile movement/kick buttons','Learn the goal before playing; use touch controls or a keyboard on desktop.')],[118,175,212]),
h('Core gameplay loop'),p('<b>Menu / optional profile &gt; countdown &gt; follow the sipa &gt; attempt a kick &gt; successful kick adds a point &gt; repeat until ground contact &gt; final score and best score &gt; retry or return to menu.</b> Pause temporarily suspends the round.'),
h('Target players and needs'),p('The intended audience is students and casual mobile players who want a short introduction to a Filipino game. This is a design target, not a claim based on a completed player study. Players need clear instructions, readable scores, responsive controls, a quick retry, and useful feedback when saving fails. The instructor needs traceable source, tests and an honest explanation of the security limits.'),
p('The adaptation simplifies sipa into horizontal movement and a score challenge. It does not claim to simulate all traditional variants or professional sports rules.'),PageBreak()]
story += [h('Player data inventory'),table(['Data','Origin and purpose','Storage and lifecycle'],[
('Nickname','Player entry; optional display identity, 2-20 characters. Real names are discouraged.','Encoded in profile.dat; persists until rename or explicit reset.'),
('Best score','Validated score supplied by GameManager; personal progress feedback.','profile.dat; only higher scores replace the record; reset sets it to zero.'),
('Current score / state','Round logic, pause and countdown.','Memory; current round clears on retry or scene reload. New bests save during play.'),
('Format version / local marker','Application-generated parsing metadata.','profile.dat; checked before accepting a save.'),
('Integrity tag','HMAC-SHA256 over the saved payload.','profile.dat; verified on load and regenerated on save.'),
('Random local key','32 random bytes generated for an installation.','profile.key beside the save; never embedded in source. It is not a password or account token.'),
('Temporary save','Pending replacement of the current save or key.','Same folder; flushed before replacement. Removed after success/failure where possible; ignored on load.'),
('Diagnostics','Development game logs and automated test results.','Local logs / evidence folders. No player nickname is deliberately written to gameplay logs.')],[104,193,208]),
h('Collection and retention boundaries'),p('The new profile component requests no email, password, location, contacts or device identifier and contains no network request. The project has existing Unity packages, including Purchasing and services dependencies; no complete runtime network audit of those dependencies has been performed. No claim of zero network activity for the whole engine or build is made.'),
p('A reset replaces the stored nickname and score with an empty profile and retains the random integrity key. The implementation keeps no old-profile backup. This is application-level deletion, not forensic secure erasure. Uninstall and OS backup behavior depend on the platform.'),PageBreak()]
story += [h('Data flow and trust boundaries'),FlowDiagram(),
h('Identity and access model'),p('The selected model is one local profile per game installation, with guest play allowed. The user confirmed that no online service is required. A nickname is a display label, not authentication. Someone who can use the same unlocked installation can rename or reset its profile. There is no account switching or API that requests another player\'s records.'),
h('Save protection'),p('The save lives under Unity\'s Application.persistentDataPath/SipaProfile. Input validation rejects empty, very short, long, markup and path-like names. Files have bounded size, an expected format, score limits and an HMAC integrity check. A missing key or invalid save produces a guest/error state and blocks ordinary saves until explicit reset.'),
p('The key and data are on the same device. HMAC can detect an altered save when its key is not also compromised; it is not encryption and cannot stop a person with full access to both files. A copied data file fails under a different installation key. Copying the entire folder or modifying the client remains outside this trust model.'),
h('Failure and recovery design'),p('A new save is written to a temporary file, flushed, then atomically moved or replaced. The UI changes only after success. A bounded retry handles short-lived Windows replacement locks; a lasting failure returns a useful message and retains the previous in-memory record. An interrupted temporary file is ignored. A damaged main save has no backup recovery: the player may play as a guest or explicitly reset.'),PageBreak()]
story += [h('Integration plan and implemented responsibilities'),table(['File','Responsibility'],[
('LocalProfileStore.cs','Nickname validation, load/verify, score update, atomic save, reset and storage errors. Pure C# for independent tests.'),
('PlayerProfile.cs','Connects the store to Unity persistentDataPath; resets static state for each play session.'),
('ProfileMenuUI.cs / MenuController.cs','Adds the profile dialog to the existing menu without rewriting scene references. Save, status and confirmed reset.'),
('GameManager.cs','Persists each new best score and displays best-score/guest/save-failure feedback.'),
('Week13Build.cs / Week13EvidenceRunner.cs','Reproducible build commands and opt-in Windows integration checks. Evidence code excluded from the Android build.'),
('tools/Week13Checks','Tests the actual store source with isolated filesystem fixtures.')],[185,320]),
h('Risk considerations'),table(['Risk','Response or remaining limitation'],[
('Invalid or edited player data','Validate user input and file contents; reject bad HMACs and require explicit reset.'),
('Storage unavailable or interrupted','Atomic replacement; error feedback; no false success; interrupted temp ignored.'),
('Shared device or rooted device','One shared local profile; no confidentiality or account ownership guarantee. Avoid sensitive data.'),
('Online competition added later','Do not trust this local score for prizes or shared ranking. Add authenticated ownership and server validation before online use.'),
('Android behavior and usability','APK generation and Windows evidence do not replace real-phone input, lifecycle and install tests.'),
('AI reliance','Disclose assistance; student must review, understand and explain the implementation before defense.')],[170,335]),
h('References and traceability'),p('Unity documentation: Application.persistentDataPath, https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application-persistentDataPath.html<br/>Microsoft documentation: File.Replace, https://learn.microsoft.com/dotnet/api/system.io.file.replace<br/>Course source: MAD2 Laboratory Module, Week 13 laboratory and detailed student guide.', 'SmallCopy'),
p('See README.md and Evidence/source-version.json for repository state and exact file hashes. See the PT5 evidence report for actual checks and unresolved verification items.', 'SmallCopy')]
build(WEEK / f'{PREFIX}_SA5.pdf', story)

results=json.loads((ROOT/'.utmp/week13-tests/results.json').read_text(encoding='utf-8-sig'))
ui=ROOT/'build/outputs/week13-verified'
if not ui.exists(): ui=ROOT/'build/outputs/week13-visible'
smoke=(ui/'unity-smoke.txt').read_text() if (ui/'unity-smoke.txt').exists() else 'UI verification not yet complete.'
story=cover('Player profile implementation and evidence','PT5 | Local nickname, best score and confirmed reset')
story += [h('Implemented behavior'),p('The existing game can be played as a guest or with an optional local nickname. A valid nickname enables persistent best scores. New records save during gameplay, and the result screen identifies guest rounds or save failures. The profile menu supports renaming, viewing the best score and a two-click reset that can be cancelled.'),
h('Verification environment'),p(f'The storage tests ran against the actual LocalProfileStore.cs source on {escape(results["environment"])} using isolated folders. The recorded run contains <b>{results["passed"]} passed and {results["failed"]} failed tests</b>. Raw timestamp and individual results are included in Evidence/storage-tests.json.'),
p('Unity 6000.6.2f1 produced the Windows test build. A development-only runner drove UI button callbacks and scene transitions. It injected seven points through GameManager.AddScore to verify integration. These are controlled automated checks, not a human gameplay session or a usability study.'),
p('The Android test APK uses package com.pebsit004.sipachallenge, version 1.0 (code 1), ARM64, minimum API 26 and target API 36. Build summaries and APK SHA-256 are included in the evidence folder. The original mixed-input setting was replaced with the Input System already used by the menus; keyboard movement now uses Keyboard.current.'),
h('Automated Unity outcomes'),p(escape(smoke).replace('\n','<br/>'),'SmallCopy'),
h('Interpretation and limits'),p('The screenshots show the built Windows game. They do not prove Android touch-keyboard behavior, APK installation, background/resume behavior or device performance. Any unexecuted phone checks remain marked pending. A successful build alone is not a device test.'),PageBreak(),h('Executed storage tests')]
story += [table(['ID','Check','Result'],[(f'W13-{i:02}',r['test'],r['status']) for i,r in enumerate(results['results'],1)],[48,402,55]),
Spacer(1,10),p('Reproduce: dotnet run --project tools/Week13Checks -- .utmp/week13-tests. The harness creates new isolated fixtures and never targets the normal game save. The output identifies its .NET runtime, timestamp and scope.', 'SmallCopy'),PageBreak(),h('Failure investigation and corrections'),
table(['Observed issue','Correction and verification'],[
('Malformed-save checks initially raised InvalidDataException.','Added explicit handling of InvalidDataException. Corrupt/oversized/missing-key fixtures now return a safe guest/error state.'),
('Intermittent File.Replace failure on Windows: Unable to remove the file to be replaced.','Added up to three short retries for specific transient replacement errors. All 15 storage checks then passed in five consecutive runs.'),
('Hidden test-window captures were black.','Rejected those images as visual evidence. Repeated the same checks with a visible test window approved by the user.'),
('Windows render resources were missing after changing build platforms.','Required an explicit matching target at editor startup and refreshed the Windows build cache. Rebuilt and repeated the visual/runtime checks.')],[215,290]),
h('Required phone checks still to perform'),table(['Check','Expected result','Status'],[
('Install and launch APK','Start menu opens without a crash.','Pending'),
('Create / rename nickname using touch keyboard','Input stays usable; valid names save; invalid input has an error.','Pending'),
('Play, close and relaunch','Real earned best score is restored.','Pending'),
('Background / resume and interrupted save','Game remains usable; last committed profile remains readable.','Pending'),
('Cancel and confirm reset','Cancel preserves data; confirmed reset clears nickname and score after relaunch.','Pending'),
('Small-screen text and touch controls','Dialog, keyboard, score labels and buttons remain readable and usable.','Pending')],[160,285,60]),
h('Security review scope'),p('A source-pattern scan of game scripts, Resources, Packages and ProjectSettings found no matching private-key blocks, common token formats or obvious password/secret assignments. This is a limited scan, not proof that no secret exists anywhere in repository history. Credential and signing-file exclusions were added to .gitignore.'),PageBreak()]
captions=[('01-profile-guest.png','Guest profile','A fresh isolated profile opens with no nickname and a best score of zero. The dialog explains the local-only identity model.'),
('02-invalid-nickname.png','Invalid nickname rejected','The test entered markup-like input and clicked Save nickname. Validation prevents creating a profile and provides a corrective message.'),
('03-profile-saved.png','Nickname saved','The test entered SipaStar and invoked Save nickname. The stored nickname and success message appear in the actual game UI.'),
('04-game-over-best.png','Score integration','Seven points were injected through GameManager.AddScore. The result screen should show the round score and saved best; this is a controlled integration fixture.'),
('05-persistent-best.png','Return to menu','After returning from GameScene, the profile still shows its nickname and saved best score.'),
('06-reset-confirmation.png','Destructive action confirmed','The first Reset profile click asks for confirmation and leaves the stored record unchanged. Closing the dialog cancels it.'),
('07-profile-reset.png','Profile cleared','The second confirmation clears the nickname and score. A separate filesystem test verifies this empty state after a fresh store instance.')]
for i,(file,title,caption) in enumerate(captions):
    path=ui/file
    if path.exists():
        story += [h(f'Figure {i+1}  {title}'),Image(str(path),width=505,height=284.1),p(caption,'SmallCopy')]
        if i%2==1 and i != len(captions)-1: story.append(PageBreak())
build(WEEK / f'{PREFIX}_PT5_Evidence.pdf', story)

story=cover('Responsible development disclosure','PT5 | AI assistance, source references and verification responsibilities')
story += [h('Assistance disclosed'),p('The student identified ChatGPT as the source of assistance for the existing background, player and sipa images and scripts. Exact original prompts, model versions and generation dates were not supplied. These details should be added from the student\'s records when available.'),
table(['Material or work','Assistance and current status'],[
('Existing game images and scripts','ChatGPT assistance reported by the student. Asset provenance has not been independently reconstructed; retain original generation records where available.'),
('Week 13 implementation','Codex/ChatGPT inspected the project and generated local-profile storage, UI integration, tests, build automation and documentation at the student\'s request.'),
('Testing','Automated checks used actual source and a built Windows player. Fixtures and injected scores are identified in the evidence report. No participant feedback or phone-test results were invented.'),
('Written analysis','SA5 and PT5 reports were AI-assisted, based on the module, inspected source and observed test outputs.'),
('Reflection','AI drafted a reflection from the conversation and observed development record. It is held for student review and is not represented as an independently written personal account.')],[155,350]),
h('Changes and verification'),p('The new feature was integrated without replacing the existing scene assets. GameManager now saves and displays the best score; MenuController creates the profile controls. The save tests exercise actual files in isolated directories. Unity build summaries, source hashes and screenshot captions provide traceability.'),
h('Licenses and references'),p('Unity, TextMesh Pro and package dependencies remain subject to their own license terms. Preserve their package metadata and notices. The existing Unity gitignore template identifies CC0-1.0. This report does not assign a new license to the whole project or guarantee rights to assets solely because they were generated with AI.'),
p('Implementation references: Unity Application.persistentDataPath documentation and Microsoft File.Replace documentation, listed in SA5. The supplied course module was used as the requirements source; it is not redistributed in the submission.'),
h('Student review before submission'),p('The student should inspect the added scripts, run the game on a phone, complete missing asset provenance where available, and be able to explain validation, atomic replacement, integrity checking, reset behavior and the limits of local security. AI assistance does not establish independent understanding.'),
]
build(WEEK / f'{PREFIX}_PT5_Disclosure.pdf',story)

story=cover('Week 13 self assessment and reflection','Review draft | Rewrite and confirm in your own words before submission')
story += [p('<b>Status:</b> This draft is based on your confirmed choices and the observed development record. It does not claim that you personally wrote the generated code or performed the automated tests. The module requires your own reflection; review and revise this before exporting the final submission.', 'SmallCopy'),
h('Work completed and integration decision'),p('For Week 13, I chose to continue Sipa Challenge 3D with a local player profile instead of adding an online service. A nickname and a saved best score fit the game because the goal is to keep the sipa airborne and improve through repeated attempts. I confirmed that no online service was required, and I used ChatGPT/Codex to help with the implementation, tests and documentation.'),
p('The updated project includes nickname validation, saved best scores, guest play and a confirmed reset. LocalProfileStore.cs handles the saved data, while GameManager.cs connects the score to the profile. ProfileMenuUI.cs adds the menu controls. These files give me specific parts of the project to study and explain.'),
h('Challenge and evidence'),p('The development record showed that saving a file involves more than writing a value. Initial checks found an unhandled invalid-data case and intermittent file-replacement errors on Windows. The implementation was corrected to reject invalid saves safely and retry specific short-lived replacement failures. The automated storage checks then passed 15 tests in five consecutive runs.'),
p('The automated Unity checks also exercised nickname saving, invalid input, best-score updates, pause and reset confirmation. Those tests used controlled inputs, including a score injected through GameManager.AddScore. I should not treat them as evidence that I personally played the game on a phone. They support the integration, but actual mobile testing is still needed.'),
h('Security decision and self assessment'),p('The local profile keeps the data requirement small. It does not need my player\'s email or password. One important limitation is that its nickname is not an authenticated account. The integrity check can detect a changed save when the key remains intact, but it does not encrypt the nickname or protect against someone who controls both the save and the key.'),
p('The project now has a clearer way to keep progress and recover from invalid data through an explicit reset. My remaining responsibility is to understand the code well enough to explain it and to check the actual phone experience. I also need to confirm that all AI-assisted images and scripts are acknowledged correctly.'),
h('Next action'),p('My next priority is to install the APK on an Android phone and check the touch keyboard, nickname saving, a real earned best score after relaunch, and the cancel/confirm reset flow. I will then use those observations to improve the interface before usability testing.'),
p('<b>Project identification:</b> Sipa Challenge 3D; Philippine Games and Sports; Week 13. Repository revision and source hashes: see README.md and Evidence/source-version.json.', 'SmallCopy'),
p('<b>Declaration to confirm after your revision:</b> I confirm that this reflection describes my own development experience and that all assistance, including AI assistance, has been disclosed.', 'SmallCopy')]
build(REVIEW / f'{PREFIX}_Week13_Reflection_DRAFT.pdf',story)
print('Generated SA5, PT5 evidence, disclosure and reflection review draft.')
