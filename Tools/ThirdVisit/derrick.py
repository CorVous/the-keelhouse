from pathlib import Path
p=Path(__file__).parent
read=lambda n:(p/(n+'.cs.txt')).read_text(encoding='utf-8-sig')
shot=read('Decks')
shot=shot[shot.index('var points='):shot.index('System.IO.File.WriteAllLines(output+"floors')].replace('var points=','var poses=').replace('line in points','line in poses').replace('output+"camera.tsv"','"Tools/ThirdVisit/ThroatViews.tsv"').replace('output+="Decks/"','output+=tag+"/"')
shot=shot.replace('||System.IO.File.Exists(output+a[0]+".jpg")','')
for mode in ['Pilot','Test','Install','Before','Live']:
 s=read('Derrick').replace('ThroatPilot','Throat'+mode).replace('// FRAME',read('Coaming'))
 if mode!='Pilot':s=s.replace('bool pilot=true','bool pilot=false')
 if mode!='Install':s=s.replace('// CAMERA',shot+'\noutput="Tools/ThirdVisit/Output/";')
 if mode=='Install' and (p/'BootSave.cs.txt').exists():s=s.replace('install=false','install=true').replace('// INSTALL',read('BootSave'))
 if mode in ['Before','Live']:
    s=s[:s.index('    var vs=m.vertices')]+s[s.index(' }\n}\nprobe.sharedMesh=null;'):]
 if mode in ['Test','Before','Live']:s=s.replace('// VERIFY',read('BearingTests'))
 (p/'Output'/('Throat'+mode+'.cs.txt')).write_text(s,encoding='utf8')
(p/'Output/BoomAll.cs.txt').write_text(read('BoomSurvey').replace('bool both=false','bool both=true'),encoding='utf8')
