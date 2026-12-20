from pathlib import Path
import shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'GalleryJoints'
def read(f):return [r.split('\t') for r in f.read_text(encoding='utf-8-sig').splitlines()]
for k in ['CourseDepth','BelowDepth','BackDeck','FinDeck','FinCollision','FinMisses','FinSaved/Bearings','DiscardFinTrial/Verified']:
    src=o/(k+'.tsv');dst=e/src.name
    if src.is_file() or k!="DiscardFinTrial/Verified":shutil.copyfile(src,dst)
deck=read(o/'FinDeck.tsv')
assert len(deck)==160 and all(r[2]=='0' for r in deck)
print('deck probes',sum(int(r[1]) for r in deck),'shallowest',min(float(r[4]) for r in deck),'height error',max(float(r[3]) for r in deck))
hits=read(o/'FinCollision.tsv')
assert len(hits)==7 and all(r[1]==r[2] and float(r[3])<.0004 and r[6]=='True' for r in hits)
assert not read(o/'FinMisses.tsv')
print('changed triangles',sum(int(r[1]) for r in hits),'alternate',sum(int(r[7]) for r in hits))
v=read(o/'FinSaved/CameraCheck.tsv')[1:]
assert all(r[-1]=='0' for r in v if r[0].endswith('Keel'))
print('order variation',[(r[0],r[1],r[2]) for r in v if int(r[1])+int(r[2])])
for stage in ['DiscardFinTrial','DiscardFinBefore']:
    if (o/stage/'DRAFT10Floor.jpg').is_file():shutil.copyfile(o/stage/'DRAFT10Floor.jpg',e/(stage+'.jpg'))
print('outside sample',sum(int(r[1]) for r in read(o/'FinSaved/VerifiedJoints.tsv')[1:] if not r[0].startswith('Gallery DRAFT 1')))

