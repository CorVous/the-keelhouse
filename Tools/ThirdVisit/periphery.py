"""Measure end-of-arcade cuts off the optical axis with unrolled cameras."""
from pathlib import Path
import csv
from crossing_slots import crossings
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Laneway'
stage='Periphery'
base=(t/'tidemark.py').read_text(encoding='utf-8-sig')
base=base[:base.index(' var indices97=')].replace("stage='Tidemark'","stage="+repr(stage)).replace('ids=[3771,3788,3790]','ids=list(range(3769,3791))')+"'''\n"
exec(compile(base,'tidemark.py','exec'))
peaks={}
for tag in ['Laneway','Tidemark','Aisle']:
 path=e/tag/'Views.tsv'
 if tag=='Aisle' and not path.exists():path=o/tag/'Views.tsv'
 for r in csv.DictReader(path.open(),delimiter='\t'):
  i=int(r['group'])
  if i in ids and float(r['distance'])>30 and (i not in peaks or int(r['cut'])>int(peaks[i]['cut'])):peaks[i]=r
assert set(peaks)==set(ids)
def table(col):
 return ','.join(peaks[i][col]+'f' for i in ids)
ref=ref[:ref.index('  for(int j=0;j<49;j++)')]+r'''
  float phi102=new float[]{$BEARING}[idx-3769],el102=new float[]{$PITCH}[idx-3769];
  for(int j=0;j<9;j++){
   bool near96=false;
   float angle=j<3?phi102:(j<6?35.75f:257.25f);
   float incline=j<3?el102:Mathf.Asin((j<6?.89f:1.39f)/range96)*Mathf.Rad2Deg;
'''.replace('$BEARING',table('degrees')).replace('$PITCH',table('pitch'))+ref[ref.index('   float dist96='):]
ref=ref.replace('host.transform.LookAt(origin77);cam.fieldOfView=115;cam.targetTexture=shot;cam.aspect=16f/9;',r'''
   cam.fieldOfView=115;cam.targetTexture=shot;cam.aspect=16f/9;
   float fraction102=new[]{0f,-.9f,.9f}[j%3];
   float ray102=Mathf.Atan(fraction102*cam.aspect*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
   float hor102=Mathf.Cos(incline*Mathf.Deg2Rad);
   float turn102=Mathf.Asin(Mathf.Clamp(Mathf.Sin(ray102)/hor102,-.99999f,.99999f));
   float tilt102=Mathf.Atan2(arm96.y,hor102*Mathf.Cos(turn102));
   host.transform.rotation=Quaternion.Euler(tilt102*Mathf.Rad2Deg,angle+180f-turn102*Mathf.Rad2Deg,0);
   Vector3 mark102=cam.WorldToViewportPoint(origin77);
   if(mark102.z<=0||mark102.x<.045||mark102.x>.955||Mathf.Abs(mark102.y-.5f)>.002f)throw new Exception("offscreen "+label+" "+mark102);
''')
ref=ref.replace('int n=0,m=0,peak=0,low=0;', 'int n=0,m=0,peak=0,low=0,inside101=0,masked101=0;')
ref=ref.replace('if(first96[p].r!=0)n++;','if(first96[p].r!=0){n++;if(change>60)inside101++;masked101=Mathf.Max(masked101,change);}')
ref=ref.replace(r'\trepeat"',r'\trepeat\tinside\tmaskedPeak\teye\tviewportX\tviewportY\tturn\tpitchCamera"').replace('errFar96,Diff(prior96,Snap()))','errFar96,Diff(prior96,Snap()),inside101,masked101,eye96.ToString("F5"),mark102.x,mark102.y,turn102*Mathf.Rad2Deg,tilt102*Mathf.Rad2Deg)')
ref=ref.replace('if(!near96&&d>best96){','if(!near96&&d>best96){System.IO.File.WriteAllText(outdir+"Peak"+idx+".txt",label);')
s=crossings(s[:a]+ref+s[b:]).replace('WalkProfiles',stage)
s=s.replace('".jpg",pic.EncodeToJPG(93)','".png",pic.EncodeToPNG()')
(o/(stage+'.cs.txt')).write_text(s,encoding='utf8')
