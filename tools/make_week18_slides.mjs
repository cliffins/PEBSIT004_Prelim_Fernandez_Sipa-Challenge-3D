import fs from 'node:fs/promises';
import path from 'node:path';
import {Presentation,PresentationFile} from 'file:///C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/@oai/artifact-tool/dist/artifact_tool.mjs';
import {finalizePresentation} from 'file:///C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1020.11127/skills/presentations/container_tools/artifact_tool_utils.mjs';
const root=process.cwd(), tmp=path.join(root,'.utmp/week18-slides');await fs.mkdir(tmp,{recursive:true});
const out=path.join(root,'Submission/FERNANDEZ_Clifford_John_23-10477_Sipa_Challenge_3D/Week_18');await fs.mkdir(out,{recursive:true});
const deck=Presentation.create({slideSize:{width:1280,height:720}});
const slides=[
['Sipa Challenge 3D','Clifford John B. Fernandez | 23-10477\nPA2 final presentation\nPhilippine Games and Sports','11-physics-round.png'],
['Theme and core mechanics','Move beneath the sipa. Time a kick near the feet.\nSuccessful contact earns one point.\nGround contact ends the round.\nTarget: casual players learning a simple timing challenge.','08-kick-feedback.png'],
['Architecture','StartScene opens instructions, credits and profile.\nGameManager controls countdown, play, pause and game over.\nPlayerController + KickZone drive contact-based kicks.\nGroundFail ends the round; restart reloads GameScene.',null],
['Local data and security','Nickname and best score stay on this device.\nAtomic writes protect against interrupted replacement.\nHMAC detects invalid saved data.\nThe local key is not encryption or server-grade anti-cheat.','03-profile-saved.png'],
['Usability and testing','Readable score panel and explicit miss feedback.\nKeyboard and pointer controls; pause on focus loss.\nCandidate evidence: 25 checks and 15 storage cases passed.\nThree independent tester sessions remain unrecorded.','09-instructions.png'],
['Measured optimization','Week 16 probe time per 1,000 calls:\nShowKick: 0.9680 → 0.0755 ms\nTryKick miss: 151.8163 → 0.0287 ms\nOverall frame time stayed near 16.67 ms.\nThese are PC probe results, not mobile FPS gains.',null],
['Demonstration sequence','Show instructions, credits and version.\nSave a nickname, play, pause and resume.\nFinish a round, restart and show the saved best.\nOpen reset confirmation, then cancel.\nUse the same Windows ZIP supplied for PA2.','12-credits.png'],
['Limitations and next steps','PC-only verification; target-phone installation is pending.\nSettings, mobile usability and asset provenance need review.\nComplete the personal viva, signed declaration and E3.\nAssistance: ChatGPT/Codex; Unity packages and font terms\nare recorded in the submission portfolio.',null]
];
function text(slide,value,x,y,w,h,size,color,bold=false){const s=slide.shapes.add({geometry:'textbox',position:{left:x,top:y,width:w,height:h},fill:'none',line:{fill:'none',width:0}});s.text=value;s.text.style={typeface:'Arial',fontSize:size,color,bold};return s;}
for(let i=0;i<slides.length;i++){let [title,body,img]=slides[i];let s=deck.slides.add();s.background.fill='#163143';text(s,title,64,48,1152,110,48,'#F6C249',true);text(s,body,64,190,img?520:1130,420,30,'#FFFFFF');if(img)s.images.add({blob:new Uint8Array(await fs.readFile(path.join(root,'build/outputs/week17-clean',img))),contentType:'image/png',fit:'contain',position:{left:620,top:205,width:600,height:338}});text(s,`${i+1} / ${slides.length}`,64,655,200,30,18,'#FFFFFF');s.speakerNotes.text='Source: project scripts and Week 15-17 evidence in the submission portfolio. Version 1.0.0-rc.1, build source 9b50d7f. Use these slides to prepare; explain decisions independently during the viva.';await fs.writeFile(path.join(tmp,`slide-${i+1}.png`),new Uint8Array(await (await deck.export({slide:s,format:'png',scale:1})).arrayBuffer()));}
const candidate=path.join(tmp,'candidate.pptx');await (await PresentationFile.exportPptx(deck)).save(candidate);
const skill='C:/Users/user/.codex/plugins/cache/openai-primary-runtime/presentations/26.1020.11127/skills/presentations';
await finalizePresentation({workspaceDir:root,candidatePath:candidate,finalPath:path.join(out,'Fernandez_Clifford_John_PA2_Presentation.pptx'),pythonExecutable:'C:/Users/user/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe',integrityValidatorPath:path.join(skill,'container_tools/inspect_presentation_package_integrity.py'),layoutValidatorPath:path.join(skill,'container_tools/inspect_presentation_layout_geometry.py'),layoutArgs:['--expected-slide-size-emu','12192000,6858000','--validate-heading-fit'],fontPolicy:{basis:'design',families:['Arial']},verifyArtifactToolImport:true,receiptPath:path.join(tmp,'validation.json')});
console.log('Presentation exported and validated');


