"""Independent production-resolution approaches. Run after sextant.py."""
from pathlib import Path
import sys,re,shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/Bundlefef7dfc0'
def prepare():
 s=(O/'Sextant.cs.txt').read_text(encoding='utf-8-sig').replace('Output/Sextant','Output/SextantExposure')
 for old,new in [
 ('960,540','1920,1080'),('arc<12','arc<8'),('16.25f+30*arc','4.75f+45*arc'),
 ('-.5f,-9f,-27f,-2f,-36f,-16f,-4f,-18f,-31f,-6f,-13f,-21f','-1.25f,-24f,-3.25f,-15f,-2.5f,-32f,-.75f,-19f'),
 ('new[]{70f,85f,100f}[arc%3]','60f'),
 ('zone==319?new[]{923,933,1019,1029}:new[]{entry,entry+96}','new[]{entry-1,entry+97}')]:
  assert old in s
  s=s.replace(old,new)
 (O/'SextantExposure.cs.txt').write_text(s,encoding='utf8')
def verify():
 from bundle_skyline import read,write
 src=O/'SextantExposure'
 dst=E/'Exposure'
 dst.mkdir(exist_ok=True)
 msg=(O/'SextantExposure.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ('same = True','restored = True','isDirty = False','reverted = 0','Count = 1370','built = 400,')),msg
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
 assert read(src/'Skyline.tsv')==read(E/'Sextant/Skyline.tsv')
 rows=read(src/'Transitions.tsv')
 pack=read(E/'Candidate/Serialized.tsv')
 assert len(rows)==80
 summary=[]
 for zone in (319,9,314,317,450):
  group=[q for q in rows if q['district']==str(zone)]
  record,=[q for q in pack if q['district']==str(zone)]
  near=int(record['near'])-1
  far=int(record['far'])+1
  assert len(group)==16 and {(int(q['range']),float(q['bearing'])) for q in group}=={(d,4.75+45*i) for i in range(8) for d in [near,far]}
  assert all(q['tier']==('full' if int(q['range'])==near else 'reduced') for q in group)
  worst=max(group,key=lambda q:int(q['change']))
  for tag in ['Full','Reduced']:
   path=worst['pose']+tag+'.jpg'
   shutil.copyfile(src/path,dst/path)
  summary.append(dict(district=zone,poses=len(group),usable=sum(int(q['fullSignal'])>120 for q in group),
             peak=int(worst['change']),worst=worst['pose'],maxSignal=max(int(q['fullSignal']) for q in group),
             redraw=max(int(q['redraw']) for q in group),automatic=max(int(q['autoDifference']) for q in group)))
  print(*summary[-1].values())
 shutil.copyfile(src/'Transitions.tsv',dst/'Transitions.tsv')
 shutil.copyfile(O/'SextantExposure.txt',dst/'Restore.txt')
 write(dst/'Results.tsv',summary)
 assert all(q['peak']<=480 and q['redraw']==q['automatic']==0 for q in summary)
if __name__=='__main__':
 if not __debug__:raise RuntimeError('Run with assertions')
 if len(sys.argv)==1:prepare()
 else:verify()
