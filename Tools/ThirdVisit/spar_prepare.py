"""Build the standard Rib route with six fresh crane bearings and deterministic output captures."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
case=sys.argv[1]
assert case in ('SparStock','SparSaved','SparTrial','SparFinal')
s=(o/'RibSaved.cs.txt').read_text(encoding='utf-8-sig')
for a,b in [
 ('RibSaved',case),
 ('dir9<(pilot9?2:5)','dir9<((idx9==2508||idx9==2509)?11:5)'),
 ('104f,80f,112f,90f,76f','104f,80f,112f,90f,76f,97f,102f,74f,85f,110f,89f'),
 ('dir9==2?1:','(dir9==2||dir9==6||dir9==9)?1:'),
 ('3f,-5f,8f,-18f,-2f','3f,-5f,8f,-18f,-2f,6f,-4f,-12f,2f,9f,-1f'),
 ('42,-40,117,177,-132','42,-40,117,177,-132,10,69,97,151,209,269'),
 ('dir9==0||dir9==2','dir9==0||dir9==2||dir9==6||dir9==10'),
 ('if(score>120||','if(key=="WStair32"||key=="RCloth42"||key=="RShore22"||score>120||'),
 ('var origin9=centersLocal[idx9];var lev9=members[idx9];','''var origin9=centersLocal[idx9];var lev9=members[idx9];
     if((idx9==2508||idx9==2509)&&!lev9[0].renderers[0].name.StartsWith("Cantor Guard "))throw new Exception("Roster changed");
''')]:
 assert a in s,a
 s=s.replace(a,b)
if case=='SparFinal':
 # Record the isolated outline at the previous cutoff to keep the camera fixed.
 s=s.replace('float distance9=sizes[idx9]/lev9[k].screenRelativeTransitionHeight*bias9','float distance9=(lev9[k].screenRelativeTransitionHeight==0?470f:sizes[idx9]/lev9[k].screenRelativeTransitionHeight)*bias9')
(o/(case+'.cs.txt')).write_text(s,encoding='utf-8')

