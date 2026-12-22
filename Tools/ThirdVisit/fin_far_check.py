from pathlib import Path
from collections import Counter
import shutil,re
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'GalleryJoints'/'GalleryOuter'
def load(rel):return [s.split('\t') for s in (o/rel).read_text(encoding='utf-8-sig').splitlines()]
summary=(o/'FinOuter.txt').read_text(encoding='utf-8-sig')
assert all(s in summary for s in ['isDirty = False','same = True','restored = True'])
assert re.search(r'activeUndo = (\d+), afterUndo = \1,',summary)
angles=load('FinOuter/Eyes.tsv');p=load('FinOuter/Faces.tsv')
pair=load('GalleryOuter/Planes.tsv')
print('views',len(angles),'pairs',len(pair),'samples',len(p),'visible',sum(int(a[7])>0 for a in angles),'over 120',sum(int(a[7])>120 for a in angles),'controls',max(int(a[8]) for a in angles))
assert len(p)==len(pair)*6 and len(angles)==len(set(v[0] for v in pair))*6
print('enabled, off',Counter((a[5],a[6]) for a in angles))
print('behind',sum(v[5]=='True' for v in p),'occupied',sum(int(v[3])>0 for v in p),'max area',max(float(v[4]) for v in p))
print('worst',sorted([(int(v[3]),*v[:3],v[4]) for v in p],reverse=True)[:5])
assert all(int(a[8])==0 for a in angles)
assert all(v[5]=='False' for v in p)
for key in ['FinOuter.txt','FinOuter/Eyes.tsv','FinOuter/Faces.tsv','GalleryOuter/Planes.tsv','GalleryOuter/Links.tsv']:
    shutil.copyfile(o/key,e/Path(key).name)
for label in {r[0] for r in sorted(p,key=lambda r:int(r[3]),reverse=True)[:12]}|{'Longview882V0','Longview882V2'}:
    src=o/'FinOuter'/(label+'.jpg')
    if src.is_file():shutil.copyfile(src,e/src.name)

