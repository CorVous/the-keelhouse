"""Prepare the existing 1080p course with the production build hooks."""
from pathlib import Path
import subprocess,sys
base=Path('Tools/Fifth')
out=base/'Output'
out.mkdir(exist_ok=True)
other=Path('Tools/Sixth')
labels=sys.argv[1:] or ['East','South','West']
subprocess.run([sys.executable,'-B',str(other/'prepare.py'),*labels],check=True)
for tag in ['Views','FogDepth','CheckProgram','Switch','Arrival']+labels:
 s=(other/'Output'/(tag+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Tools/Sixth/Output/', 'Tools/Fifth/Output/')
 s=s.replace('if(a-edge<219.99f)', 'if(a-edge<73.99f)')
 (out/(tag+'.cs.txt')).write_text(s,encoding='utf8',newline='\n')
 if tag=='Views':
  s=s.replace('"ReverseCrest","Lark"', '"ReverseCrest","Lark","Water_Backwash","WatchRoof","WatchDavit","WatchSea","ReverseYard","Backwash","Rain","ReverseArc","Homes","LineReturn","Crest","ReverseHarp","LineSound","Rail0_9","Reef","LineGale","Intake","Rail2_2","Rail1_0","Rail2_5","Canal","Sound"')
  (out/'Views.cs.txt').write_text(s,encoding='utf8',newline='\n')
  before=s[:s.index('  var keys=new[]{"Pier"')]
  after=s[s.rindex(' }finally{scope?.Dispose();'):]
  checks=(base/'Faces.cs.txt').read_text(encoding='utf-8-sig')
  (out/'Faces.cs.txt').write_text(before+checks+'\n'+after,encoding='utf8',newline='\n')

