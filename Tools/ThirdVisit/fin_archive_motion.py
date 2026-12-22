"""Verify the matched motion sweeps, summarize and retain paired crops."""
from pathlib import Path
import shutil,numpy as np
from PIL import Image,ImageDraw
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Enamel'
def rows(k):
 return [line.split('\t') for line in (o/k/'Steps.tsv').read_text().splitlines()]
wanted={line.split('\t')[0] for line in (t/'Evidence/GalleryJoints/GalleryOuter/Eyes.tsv').read_text().splitlines() if int(line.split('\t')[9])}
pilot={'Longview905V5','Quarter508V4','Quarter507V1'}
assert len(wanted)==9 and pilot<=wanted
def summary(k):
 raw=rows(k)
 assert len({(r[0],r[1]) for r in raw})==884
 return np.array([list(map(int,r[5:])) for r in raw])
def identity(k):return [r[:5] for r in rows(k)]
sets=['FinWhole','FinTrialRun','FinSavedRun']
base,trial,end=[summary(k) for k in sets]
assert identity(sets[0])==identity(sets[1])==identity(sets[2])
names=np.array([r[0] for r in rows(sets[0])])
assert len(set(names))==228
for m in [base,trial,end]:assert not m[:,4].any()
report=['key\tgroup\tposes\tvisiblePoses\torderBefore\torderTrial\torderFinal\tmaxFinal\trepeatFinal\tpixelsBefore\tpixelsFinal\tchanged\tlostToBackground\tnewFromBackground']
def result(k,group,sel):
 data=[k,group,sum(sel),sum(end[sel,0]>0),*[m[sel,2].sum() for m in [base,trial,end]],end[sel,5].max(),end[sel,4].sum(),end[sel,8].sum(),end[sel,0].sum(),*end[sel,9:12].sum(axis=0)]
 report.append('\t'.join(map(str,data)))
 if group=='combined' or k in wanted or data[4]>0:print(report[-1])
result('All','combined',names!='')
result('Design','combined',np.isin(names,list(pilot)))
result('Reserved','combined',np.isin(names,list(wanted-pilot)))
for key in sorted(set(names)):
 result(key,'design' if key in pilot else 'reserved' if key in wanted else 'family',names==key)
e.mkdir(exist_ok=True,parents=True)
(e/'Motion.tsv').write_text('\n'.join(report)+'\n')
for k in sets+['FinPacked','FinRestored','FinPilot']:
 status=(o/(k+'.txt')).read_text()
 assert 'isDirty = False' in status and 'same = True' in status and 'restored = True' in status
 p=e/k;p.mkdir(exist_ok=True)
 (p/'Status.txt').write_text(status)
 for f in (o/k).glob('*.tsv'):shutil.copyfile(f,p/f.name)
shutil.copyfile(o/'FinPacked/Faces.txt',e/'FinPacked/Trial.faces')
examples=sorted(set(names[base[:,2]>0]))
sheet=Image.new('RGB',(3*296,(len(examples)+1)*86))
draw=ImageDraw.Draw(sheet)
for j,key in enumerate(['Before','Before, reversed','Trimmed, reversed']):draw.text((j*296+5,2),key)
for row,key in enumerate(examples):
 ix=np.where(names==key)[0];i=ix[np.argmax(base[ix,2])]
 label=key+'_'+rows(sets[0])[i][1]
 def read(tag):return np.fromfile(o/tag/(label+'.bin'),np.uint8).reshape(-1,192,1024,3)[:,::-1].astype(np.int16)
 a=read('FinWhole')
 tag='FinSavedRun' if (o/'FinSavedRun'/(label+'.bin')).exists() else 'FinTrialRun'
 assert tag=='FinSavedRun' or key=='Longview881V5'
 b=read(tag)
 delta=np.abs(a[0]-a[1]).sum(2);y,x=np.unravel_index(delta.argmax(),delta.shape)
 assert (delta>24).sum()==base[i,2] and (np.abs(b[0]-b[1]).sum(2)>24).sum()==end[i,2]
 x=max(24,min(x,1000));y=max(5,min(y,187))
 top=row*86+23
 draw.text((5,top),label+'  '+str(base[i,2])+' to '+str(end[i,2])+('  (trial crop)' if tag=='FinTrialRun' else ''))
 for j,arr in enumerate([a[0],a[1],b[1]]):
    patch=Image.fromarray(arr[y-5:y+5,x-24:x+24].astype(np.uint8))
    sheet.paste(patch.resize((288,60),Image.Resampling.NEAREST),(j*296,top+17))
sheet.save(e/'Detail.png')

# Archive the two remaining responses without exaggerating their amplitude.
for i in np.flatnonzero(end[:,2]):
 key=names[i]
 label=key+'_'+rows(sets[0])[i][1]
 b=read('FinSavedRun')
 delta=np.abs(b[0]-b[1]).sum(2)
 y,x=np.unravel_index(delta.argmax(),delta.shape)
 print('residual',label,x,y,b[0,y,x],b[1,y,x],b[3,y,x])
 np.savez_compressed(e/(label+'.npz'),pixels=b[:,max(0,y-10):y+11,max(0,x-20):x+21].astype(np.uint8),center=[x,y])

