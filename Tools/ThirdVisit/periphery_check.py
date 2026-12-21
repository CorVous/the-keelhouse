"""Test 62 m clearance in memory or verify installed geometry, without moving the benches."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
base=(t/'periphery.py').read_text(encoding='utf-8-sig')
stage=sys.argv[1]
assert stage in ['PeripheryCheck','PeripheryHold','PeripheryFinal']
exec(compile(base[:base.index('(o/(stage+')].replace("stage='Periphery'","stage="+repr(stage)),'periphery.py','exec'))
trial=stage!='PeripheryFinal'
s=s.replace('  for(int k=0;k<levels77.Length;k++)foreach(var raw',r'''
  if(levels77.Length!=1||levels77[0].renderers.Length!=1)throw new Exception("Unexpected spare cloth");
  float oldRange102=float.Parse(System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Laneway/Periphery/Models.tsv")[idx-3768].Split('\t')[13]);
  if($TRIAL){
    if(Mathf.Abs(sizes[idx]/levels77[0].screenRelativeTransitionHeight-oldRange102)>.001f)throw new Exception("Check installed distance");
    restoredLevels.Add(gr,gr.GetLODs());
    levels77[0].screenRelativeTransitionHeight=sizes[idx]/(oldRange102+18f*3.15f);
    var point102=gr.localReferencePoint;float size102=gr.size;
    gr.SetLODs(levels77);gr.localReferencePoint=point102;gr.size=size102;
  }
  if(Mathf.Abs(sizes[idx]/gr.GetLODs()[0].screenRelativeTransitionHeight-oldRange102-18f*3.15f)>.001f)throw new Exception("Wrong candidate");
  for(int k=0;k<levels77.Length;k++)foreach(var raw'''.replace('$TRIAL',str(trial).lower()))
if stage=='PeripheryHold':
 s=s.replace('j<9;j++','j<12;j++').replace('float angle=j<3?phi102:(j<6?35.75f:257.25f);','float angle=j<4?phi102:(j<8?257.25f:193.75f);')
 s=s.replace('j<3?el102:Mathf.Asin((j<6?.89f:1.39f)/range96)*Mathf.Rad2Deg;', 'j<4?el102+1.25f:j<8?Mathf.Asin(1.39f/range96)*Mathf.Rad2Deg+.7f:Mathf.Asin(1.02f/range96)*Mathf.Rad2Deg;')
 s=s.replace('0f,-.9f,.9f}[j%3]','-.84f,.84f,-.93f,.93f}[j%4]').replace('mark102.x<.045||mark102.x>.955','mark102.x<.033||mark102.x>.967')
(o/(stage+'.cs.txt')).write_text(s,encoding='utf8')
