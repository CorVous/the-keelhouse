"""Compare every directed triangle with all vertex attributes and each rendered pixel."""
from pathlib import Path
import csv,shutil
import numpy as np
T=Path(__file__).resolve().parent
U=T/'Output'/'ShoreInstall'
E=T/'Evidence'/'ShelterView'/'ShoreInstall'
E.mkdir(exist_ok=True,parents=True)
def rows(f):
 with (U/f).open(encoding='utf-8-sig') as file:
  return list(csv.DictReader(file,delimiter='\t'))
state=U.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(x in state for x in ['same = True','isDirty = False','restored = True','reverted = 0']),state[:300]
assert state.split('activeUndo = ')[1].split(',')[0]==state.split('afterUndo = ')[1].split(',')[0]
meta=rows('Geometry.tsv')
def faces(row):
 key=row['name']+row['piece']
 stride=int(row['stride'])
 raw=np.fromfile(U/(key+'.v'),np.uint8).reshape(int(row['vertices']),stride)
 idx=np.fromfile(U/(key+'.i'),'<i4').reshape(int(row['faces']),3)
 assert idx.min()>=0 and idx.max()<len(raw)
 return np.ascontiguousarray(raw[idx]).reshape(-1,stride*3).view('V'+str(3*stride)).reshape(-1)
for name,count in [('Fen',2),('Pearl',4)]:
 group=[r for r in meta if r['name']==name]
 assert [int(r['piece']) for r in group]==list(range(count+1))
 base=faces(group[0]);after=np.concatenate(list(map(faces,group[1:])))
 base.sort();after.sort()
 assert np.array_equal(base,after)
 print(name,len(base),'exact directed triangles')
views=rows('Eyes.tsv')
a,b=([r for r in views if r['pass']==p] for p in ('0','1'))
assert len(a)==len(b)==len(set(x['view'] for x in a))==148 and len(set(x['far'] for x in a))==2
lines=['view\tfar\tpeak\tpixels_gt2\tpixels_gt8\tpixels_gt32']
for left,right in zip(a,b):
 name=left['view']
 assert name==right['view'] and left['far']==right['far']
 one,two=[np.fromfile(U/(name+'_'+str(i)+'.rgb'),np.uint8).reshape(1080,1920,3) for i in (0,1)]
 d=np.abs(one.astype(np.int16)-two).max(axis=2)
 lines.append('\t'.join(map(str,[name,left['far'],d.max(),*[int((d>i).sum()) for i in (2,8,32)]])))
(E/'Compare.tsv').write_text('\n'.join(lines)+'\n',encoding='utf8')
worst=sorted(lines[1:],key=lambda s:tuple(map(int,s.split('\t')[2:]))[::-1],reverse=True)
print('Compared',len(a),'views',sum(int(x.split('\t')[3])>0 for x in worst),'with change >2')
print(*worst[:6],sep='\n')
for f in ('Geometry.tsv','Eyes.tsv','SkylineViews.tsv','Aspects.txt','Skyline.tsv','Pier_0_1.jpg','Reeds_0_1.jpg','Arch_0_1.jpg','Below_0_1.jpg'):
 shutil.copyfile(U/f,E/f)
shutil.copyfile(U.with_suffix('.txt'),E/'Restored.txt')
for f in (T/'Output').glob('Canopy*.tsv'):
 if f.stem in ('CanopyOwners','CanopyDistrict'):
  for suffix in ('.tsv','.cs.txt'):
   src=f.with_suffix(suffix);shutil.copyfile(src,E.parent/src.name)

