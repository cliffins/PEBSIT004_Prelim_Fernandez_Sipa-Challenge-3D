from pathlib import Path
from xml.sax.saxutils import escape
import json, hashlib, subprocess
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, Image
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4

root=Path(__file__).resolve().parents[1]
out=root/'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_16'
out.mkdir(parents=True,exist_ok=True)
styles=getSampleStyleSheet()
styles.add(ParagraphStyle(name='Body14',fontName='Helvetica',fontSize=10.5,leading=15,spaceAfter=9))
styles.add(ParagraphStyle(name='Cell14',fontName='Helvetica',fontSize=9,leading=12))
styles['Heading1'].fontSize=18
def p(t):return Paragraph(t,styles['Body14'])
def h(t):return Paragraph(t,styles['Heading1'])
def table(head,rows,widths):
    data=[[Paragraph(escape(str(x)),styles['Cell14']) for x in row] for row in [head]+rows]
    t=Table(data,colWidths=widths,repeatRows=1)
    t.setStyle(TableStyle([('BACKGROUND',(0,0),(-1,0),colors.HexColor('#dfe9ee')),('VALIGN',(0,0),(-1,-1),'TOP'),('GRID',(0,0),(-1,-1),.3,colors.lightgrey),('TOPPADDING',(0,0),(-1,-1),7),('BOTTOMPADDING',(0,0),(-1,-1),7)]))
    return t
def footer(c,d):
    c.setFont('Helvetica',8);c.drawString(48,26,'Sipa Challenge 3D | AS3');c.drawRightString(547,26,str(d.page))
def save(name,story):SimpleDocTemplate(str(out/name),pagesize=A4,leftMargin=48,rightMargin=48,topMargin=48,bottomMargin=48).build(story,onFirstPage=footer,onLaterPages=footer)


import csv,statistics
commit=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root).decode().strip()
def read(label):
 folder=root/'build/outputs'/('week16-'+label)
 rows=list(csv.DictReader((folder/'frames.csv').open()))
 frames=[float(r['frame_ms']) for r in rows][1:]
 frames.sort()
 probes={r['operation']:r for r in csv.DictReader((folder/'probes.csv').open())}
 return folder,rows,frames,probes
b,br,bf,bp=read('baseline');a,ar,af,ap=read('optimized')
metrics=[]
def add(name,x,y,unit):metrics.append([name,f'{x:.3f} {unit}',f'{y:.3f} {unit}',f'{(y-x)/x*100:+.2f}%' if x else 'n/a'])
add('Mean frame time',statistics.mean(bf),statistics.mean(af),'ms')
add('95th percentile frame time',bf[int(len(bf)*.95)],af[int(len(af)*.95)],'ms')
for key,label,scale,unit in [('main_thread_ns','Mean main-thread duration',1e6,'ms'),('gc_frame_bytes','Mean frame GC allocation',1,'bytes'),('total_memory_bytes','Mean total used memory',1048576,'MiB'),('draw_calls','Mean draw calls',1,'calls'),('setpass','Mean SetPass calls',1,'calls')]:
 if key == 'draw_calls': metrics.append([label,'Unavailable (zero)','Unavailable (zero)','n/a'])
 else: add(label,statistics.mean(float(r[key]) for r in br)/scale,statistics.mean(float(r[key]) for r in ar)/scale,unit)
for key in bp:
 add(key+' / 1000 elapsed',float(bp[key]['elapsed_ms']),float(ap[key]['elapsed_ms']),'ms')
def value(path,key):
 for line in path.read_text().splitlines():
  if line.startswith(key):return float(line.split('=',1)[1] if '=' in line else line.split(':',1)[1])
add('Scene load',value(b/'environment.txt','SceneLoadMs='),value(a/'environment.txt','SceneLoadMs='),'ms')
add('Windows build size',value(root/'.utmp/week16-baseline-build-summary.txt','Size:' )/1048576,value(root/'.utmp/week16-build/StandaloneWindows64.txt','Size:')/1048576,'MiB')
(out/'comparison.json').write_text(json.dumps(metrics,indent=2))
identity='Clifford John B. Fernandez | 23-10477<br/>Sipa Challenge 3D | Philippine Games and Sports<br/>Week 16 | Unity 6000.6.2f1 | Windows x64'
story=[h('SA6 Performance and Resource Analysis'),p(identity),h('Controlled scenario'),p((root/'tools/week16-plan.md').read_text().replace('\n','<br/>')),PageBreak(),h('Measured environment'),p(escape((b/'environment.txt').read_text()).replace('\n','<br/>')),h('Optimized environment'),p(escape((a/'environment.txt').read_text()).replace('\n','<br/>')),PageBreak(),h('Reading the measurements'),p('Frame time is the duration between frames; 16.67 ms corresponds to 60 FPS. Main Thread includes idle/wait time and does not report CPU utilization percent. Draw Calls and SetPass counts describe rendering work; they are not GPU execution time. Total Used Memory is an engine counter, not the complete OS process footprint. Scene-load time includes the two-frame synchronization used by the harness.'),PageBreak(),h('Before and after measurements'),table(['Metric','Baseline','Optimized','Change'],metrics,[165,115,115,104]),p('Positive percentage means an increase. Allocation and time reductions are desirable; render counts are expected to stay comparable. These are single-run observations under profiler overhead, not a statistical performance guarantee. The baseline had zero focus resumes; the optimized run had two. Both issued 1,200 kicks. This interruption difference limits whole-frame comparisons. Draw Calls stayed zero despite visible rendering and is reported unavailable; SetPass provides rendering evidence.'),PageBreak(),h('Verified resource risks and priorities'),p('R16-01 (lower priority): the targeted ShowKick probe measures repeated animation setup time. Its baseline cost is small; this is a localized resource risk, not an established significant frame bottleneck. The allocation API returned zero in both probes and is treated as uninformative. The replacement uses a scaled-time expiry timestamp, preserving the kick duration and pause behavior without creating a new iterator for each kick.'),p('R16-02: the TryKick miss probe measures the cost of ordinary diagnostic messages on every attempt. A miss is a normal player action and already has on-screen feedback. Removing these routine messages reduces logging overhead while retaining genuine configuration-error messages.'),h('Trade-offs and interpretation'),p('No textures, resolution, physics forces or scoring rules were reduced. Timestamp logic replaces the animation coroutine; the regression must preserve kick display and pause semantics. The two redundant messages inside KickZone.TryKick are no longer present in the player log; PlayerController still logs a miss, so diagnosis relies on explicit error messages and visible feedback. Targeted probe results support the local cost changes; whole-game FPS, energy and phone behavior require wider measurements.'),h('Profiler artifacts'),p('Evidence/baseline and Evidence/optimized contain frames.csv, probes.csv, environment.txt, scenario.png and Unity capture.raw files. Load the binary capture in Unity Profiler. Missing or invalid counters must be treated as unavailable, not as a zero-cost result. The targeted allocation API returned zero for both operations; no allocation-reduction claim is made from that API.'),h('Sources'),p('Unity Profiler binary logging: https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/profiling/profiler/logfile<br/>ProfilerRecorder: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Unity.Profiling.ProfilerRecorder.html')]
save('Fernandez_Clifford_John_SA6.pdf',story)
reg=(root/'build/outputs/week16-regression/unity-smoke.txt').read_text()
story=[h('AS3 Testing, Optimization and Evaluation'),p(identity),p('Branch: main<br/>Final source revision: '+commit),h('Change log'),p('The Week 15 score validation and countdown cancellation corrections remain. Week 16 changes are separated in Git commits: profiling harness and baseline plan; timer-based kick visual; removal of routine kick-miss logs. See Evidence/commits.txt for the exact history.'),h('Performance comparison'),table(['Metric','Baseline','Optimized','Change'],metrics,[165,115,115,104]),PageBreak(),h('Regression results'),p(escape(reg).replace('\n','<br/>')),p('The integration runner uses isolated data, controlled boundary cases and a two-minute natural-physics session with rapid callbacks. It is not human usability testing. Storage suite results are included separately.'),PageBreak(),h('Visual comparison')]
for folder,label in [(b,'Baseline'),(a,'Optimized')]:story.extend([Image(str(folder/'scenario.png'),width=499,height=280.7),p(label+': same 1280 x 720 scene and visible miss feedback.')])
story.extend([PageBreak(),h('Acceptance and limitations'),p('The targeted probes show lower function time and the regression passes. Retain the two changes for their local cost reduction; overall frame time remains close to the 60 FPS cap. Only one substantial local hotspot was established (logging); animation setup is a small measured risk, not a second proven significant frame bottleneck. The project remains a PC-verified build. Android/approved-device profiling, GPU timings, battery and thermal measurements are not supplied. One controlled scenario cannot establish performance throughout the complete game.'),h('Repository and assistance'),p('Repository: https://github.com/cliffins/PEBSIT004_Prelim_Fernandez_Sipa-Challenge-3D-2026-09-23_15-01-34<br/>ChatGPT/Codex assisted with profiling instrumentation, implementation, measurements and documentation. Source/build hashes and raw results are included. No upload was performed.')])
save('Fernandez_Clifford_John_AS3_Completed.pdf',story)
story=[h('Week 16 Reflection'),p(identity),p('Build source: '+commit+'<br/>Branch: main'),p('The performance work focused on repeated kick input in Sipa Challenge 3D. A controlled scene made it possible to compare the same operation before and after a change, rather than relying on whether the game appeared smoother. The frame capture and targeted probes serve different purposes: one describes the running scene, while the other isolates a small piece of code.'),p('The ShowKick probe exposed repeated animation setup work in PlayerVisualController.cs. The revised implementation uses an expiry time for the kick sprite. This keeps the same display interval while avoiding a new coroutine for every kick. A second change removes two redundant miss-path messages from KickZone.cs, because a missed kick is already explained on screen.'),p('Measured ShowKick time for 1,000 calls changed from '+bp['ShowKick']['elapsed_ms']+' to '+ap['ShowKick']['elapsed_ms']+' ms. The miss-path probe changed from '+bp['TryKick_miss']['elapsed_ms']+' to '+ap['TryKick_miss']['elapsed_ms']+' ms. These measurements support conclusions about those specific code paths; they should not be presented as a guaranteed improvement on every device.'),p('The accepted trade-off is reduced routine diagnostic output. The artwork, resolution, movement and scoring rules remain intact. Regression evidence matters because a faster code path would not be useful if kicking, pausing or saving stopped working.'),p('The remaining priority is profiling on an approved Android environment and checking GPU, thermal and battery behavior. The PC capture gives a reproducible starting point, but a single input-heavy scenario does not represent every gameplay condition.'),p('I confirm that this reflection describes my own development experience and that all assistance, including AI assistance, has been disclosed.')]
save('Fernandez_Clifford_John_Week16_Reflection.pdf',story)
print('Week 16 PDFs generated')
