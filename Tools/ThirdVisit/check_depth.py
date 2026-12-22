"""Report paired sensitivity without treating near-plane edits as a VR flicker test."""
from pathlib import Path
import csv,sys,shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'DepthStudy'
def collect():
 def cp(p,q):
  dst=E/q
  dst.parent.mkdir(parents=True,exist_ok=True)
  shutil.copyfile(O/p,dst)
 for x in ('Census','Files','Shaders'):cp(f'Grain/{x}.tsv',x+'.tsv')
 for x in ('Pilot','Reserved','SavedPilot','SavedReserved'):
  src='Depth'+x
  cp(src+'.txt',x+'/Restore.txt')
  for y in ['Depth.tsv','B013736N.jpg','B013736F.jpg','A013624N.jpg','B013736NSource.png']:
   if (O/src/y).is_file():cp(src+'/'+y,x+'/'+y)
 for x in ('PilotFine','Joint','JointExtra','Saved','SavedExtra','RangeExtra'):
  src='Thread'+x
  for y in ('Table.tsv','Poses.tsv','Faces.tsv'):
   if (O/src/y).is_file():cp(src+'/'+y,x+'/'+y)
  if x.startswith('Saved') or x=='RangeExtra':
   for f in (O/src).glob('*.jpg'):
    if f.name.split('_')[0] in ['Hearth','LastMat','Works','LowRoad'] and f.name.split('_')[1] in ('1','3','4'):cp(src+'/'+f.name,x+'/'+f.name)
def rows(p):
 with (E/(p+'.tsv')).open() as f:return list(csv.DictReader(f,delimiter='\t'))
def check():
 counts=rows('Census')
 print('Grain',len(counts),sum(int(q['Triangles']) for q in counts),len(set(q['Shader'] for q in counts)))
 assert all(x.endswith('\tok') for x in (E/'Shaders.tsv').read_text().splitlines())
 out=['dataset\tview\tbefore\tafter\tchange']
 for tag in ['Joint','JointExtra','Saved','SavedExtra']:
  d=rows(tag+'/Table')
  assert len(d)==72 and all(int(r['DeltaControl'])==0 for r in d)
  assert len(rows(tag+'/Poses'))==36
  a=b=0
  for x,y in zip(d[::2],d[1::2]):
   assert x['Variant']=='0' and y['Variant']=='1' and x['View']==y['View']
   u,v=(int(r['Delta047'])+int(r['Delta083']) for r in (x,y))
   a+=u;b+=v
   out.append(f"{tag}\t{x['View']}\t{u}\t{v}\t{v-u}")
   if v>u:print('increase',tag,x['View'],u,v)
  print(tag,a,b)
 for name in ['Joint','JointExtra']:assert rows(name+'/Poses')==rows(name.replace('Joint','Saved')+'/Poses')
 seen=set()
 for tag,n in [('Pilot',4),('Reserved',62)]:
  def read(g):
   p=E/g/'Restore.txt'
   assert all(k in p.read_text() for k in ['restored = True','same = True','isDirty = False'])
   d=rows(g+'/Depth')
   assert len(d)==n and all(int(r['Control'])==0 for r in d)
   return {(r['Pose'],r['Eye']):int(r['Diff047'])+int(r['Diff083']) for r in d}
  a=read(tag);b=read('Saved'+tag)
  assert len(a)==n and set(a)==set(b) and seen.isdisjoint(a)
  seen.update(a)
  for k in a:
   u,v=a[k],b[k]
   out.append(f"{tag}\t{'/'.join(k)}\t{u}\t{v}\t{v-u}")
   if v>u:print('increase',k,u,v)
  print(tag,sum(a.values()),sum(b.values()),'max',max(b.items(),key=lambda r:r[1]))
 assert len(seen)==66
 (E/'Pairs.tsv').write_text('\n'.join(out)+'\n')
if __name__=='__main__':
 if '--collect' in sys.argv:collect()
 check()
