"""Revisit the three remaining cloth cutoffs along the length of the arcade."""
from pathlib import Path
from crossing_slots import crossings
import sys
t=Path(__file__).resolve().parent
stage=sys.argv[1]
assert stage in ['Aisle','AisleHold','AisleDesk']
o=t/'Output'
base=(t/'tidemark.py').read_text(encoding='utf-8-sig')
# Use the original same-eye and mask comparison without the unrelated district checks.
base=base[:base.index(' var indices97=')].replace("stage='Tidemark'","stage="+repr(stage))+"'''\n"
exec(compile(base,'tidemark.py','exec'))
ref=ref.replace('int best96=-1;', 'int best96=-1;int peak101=-1;')
ref=ref[:ref.index('  for(int j=0;j<49;j++)')]+r'''
  bool hold101=$HOLD;
  int size101=hold101?36:66;
  if(!hold101&&idx!=3788)continue;
  if(rawAxis101)throw new Exception("Unknown axis");
  for(int j=0;j<=size101;j++){
   bool near96=j==size101;
   int steps101=hold101?6:11;
   float local101=hold101?(j%steps101)*2f+.375f:(j%steps101)*1f;
   float axis101=levels77[0].renderers[0].bounds.size.x>2?90f:0f;
   float angle=near96?36f:axis101+((j/steps101)%2)*180f+((j/steps101)%2==0?-1f:1f)*(local101-2);

   float eyeHeight101=(hold101?new[]{1.32f,1.87f,2.21f}:new[]{1.15f,1.68f,2.06f})[j/(steps101*2)%3];
   float incline=near96?26f:Mathf.Asin((eyeHeight101-origin77.y)/range96)*Mathf.Rad2Deg;
'''.replace('$HOLD',str(stage!='Aisle').lower()).replace('if(rawAxis101)','if(levels77[0].renderers.Length!=1)')+ref[ref.index('   float dist96='):]
ref=ref.replace('int n=0,m=0,peak=0,low=0;', 'int n=0,m=0,peak=0,low=0,inside101=0,masked101=0;')
ref=ref.replace('if(first96[p].r!=0)n++;','if(first96[p].r!=0){n++;if(change>60)inside101++;masked101=Mathf.Max(masked101,change);}')
ref=ref.replace(r'\trepeat"',r'\trepeat\tinside\tmaskedPeak\teye"').replace('errFar96,Diff(prior96,Snap()))','errFar96,Diff(prior96,Snap()),inside101,masked101,eye96.ToString("F5"))')
ref=ref.replace('if(!near96&&d>best96){','if(!near96&&(inside101>best96||inside101==best96&&masked101>peak101)){').replace('best96=d;', 'best96=inside101;peak101=masked101;System.IO.File.WriteAllText(outdir+"Peak"+idx+".txt",label);')
s=crossings(s[:a]+ref+s[b:]).replace('WalkProfiles',stage)
s=s.replace('".jpg",pic.EncodeToJPG(93)','".png",pic.EncodeToPNG()')
if stage=='AisleDesk':
 assert s.count('960,540')==3
 s=s.replace('960,540','1920,1080')
(o/(stage+'.cs.txt')).write_text(s,encoding='utf8')
