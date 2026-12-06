from pathlib import Path
from xml.sax.saxutils import escape
import json, hashlib, subprocess
from reportlab.platypus import SimpleDocTemplate, Paragraph, Spacer, Table, TableStyle, PageBreak, Image
from reportlab.lib.styles import getSampleStyleSheet, ParagraphStyle
from reportlab.lib import colors
from reportlab.lib.pagesizes import A4

root=Path(__file__).resolve().parents[1]
out=root/'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_17'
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
    c.setFont('Helvetica',8);c.drawString(48,26,'Sipa Challenge 3D | PT7');c.drawRightString(547,26,str(d.page))
def save(name,story):SimpleDocTemplate(str(out/name),pagesize=A4,leftMargin=48,rightMargin=48,topMargin=48,bottomMargin=48).build(story,onFirstPage=footer,onLaterPages=footer)




story=[Spacer(1,90),h('PT7 User Guide'),p('Sipa Challenge 3D'),Spacer(1,28),p('Game: Sipa Challenge 3D<br/>Theme: Philippine Games and Sports<br/>Student: Clifford John B. Fernandez<br/>Student number: 23-10477<br/>Course: MOBILE DEV 002<br/>Version: 1.0.0-rc.1<br/>Platform: Windows PC<br/>Release tag: v1.0.0-rc.1-week17<br/>Source commit: 9b50d7f9946c9e92744ac01f06a81d52e5d21ad3'),PageBreak(),h('What You Need'),p('A Windows PC, keyboard and mouse, plus the complete Windows game ZIP. No internet connection or online account is needed to play. This guide covers the supplied PC version.'),h('Install'),p('Extract the entire ZIP into a folder. Open that folder and run <b>Sipa Challenge 3D.exe</b>. Keep the Data folder and all accompanying DLL files together with the executable. Do not run the game directly from inside the ZIP.'),h('Your Goal'),p('Keep the sipa off the ground for as long as you can. Move beneath it and kick when it is close to your feet. Each successful kick earns one point. Ground contact ends the round; try again to improve your best score.'),h('Start Playing'),p('Open <b>HOW TO PLAY</b> to read the instructions. To save your best score, open <b>Player profile</b>, enter a nickname of 2-20 characters and choose <b>Save nickname</b>. Close the panel and select <b>PLAY</b>. Wait for the countdown before moving and kicking. You can also play as a guest, but guest scores are not saved.'),Image(str(root/'build/outputs/week17-clean/03-profile-saved.png'),width=450,height=253.125),p('<i>Figure 1. The local profile panel after saving a nickname. The displayed name is an example.</i>'),PageBreak(),h('Controls'),table(['Action','Keyboard','On-screen control'],[('Move left','A or Left Arrow','Hold LEFT with the mouse.'),('Move right','D or Right Arrow','Hold RIGHT with the mouse.'),('Kick','Space','Click KICK.'),('Pause / resume','Use the mouse','PAUSE, then Resume.'),('Try another round','Use the mouse','RESTART on the game-over screen.'),('Return or exit','Use the mouse','MAIN MENU; QUIT on the title screen.')],[120,145,234]),Spacer(1,15),Image(str(root/'build/outputs/week17-clean/08-kick-feedback.png'),width=450,height=253.125),p('<i>Figure 2. Score and best score appear at the top left, PAUSE at the top right, and movement/kick controls near the bottom. The banner explains a missed kick.</i>'),h('During a Round'),p('Follow the sipa with short movements. Kicking while it is outside your reach does not award points. A successful kick shows a positive message; a miss shows a positioning hint. Use PAUSE for a break. Switching away from the game also pauses the round; choose Resume when you return.'),PageBreak(),h('Scores and Profile'),p('The score counts successful kicks in the current round. A saved nickname enables a best score on this device. There is one local profile and no cloud sync. On the game-over screen, choose RESTART for another round or MAIN MENU to return.'),h('Reset Your Data'),p('Open Player profile and select Reset profile. The button changes to Confirm reset. Select it again to remove the nickname and best score. Close cancels the confirmation. Choose a nickname rather than your real name.'),h('Settings and Credits'),p('This version uses fixed controls and has no separate volume, graphics or remapping panel. Select Credits from the main menu to view the version and acknowledgments; select Close credits to return.'),h('Troubleshooting'),table(['Problem','Try this'],[('Game will not open','Extract the full ZIP again. Keep the executable, Data folder and DLLs together; use a Windows PC.'),('Player is not moving','Wait for the countdown. If paused, choose Resume. Click the game window so it receives keyboard input.'),('Kick does not earn a point','Move closer and kick when the sipa is near your feet. A missed kick does not score.'),('Score is not saved','Save a valid nickname before playing. Guest rounds are not persisted.'),('Could not save message','Check free space and folder access, then retry. Do not edit profile.dat or profile.key.'),('Game pauses when switching windows','This protects the round during an interruption. Return and choose Resume.')],[145,354])]
save('Fernandez_Clifford_John_PT7_User_Guide.pdf',story)
