from pathlib import Path
import json,csv,shutil,zipfile
here=Path(__file__).resolve().parent
d=here/'Output'
dest=here.parents[1]/'Concepts/Keelhouse/Drowned coast'
def rows(f):return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
names=['At the south gate','The first bank','Inside Spray','The lower pipes','The high fork','An organ of ivory','Root cups','The west bend','Back to the shelf','Split Lips','The broad arch','North bank','Eastern tide','The joining grove','Below the bells','From the waterline','Saffron mouths','The short chimney','Egg cases','Under the fan']
for a in ['Before','After']:(dest/a).mkdir(parents=True,exist_ok=True)
files=[];views=[]
for j,row in enumerate(rows(here/'Views.tsv')[:20]):
 index=str(j+1).zfill(2)
 for folder,stage in [('Before','Before'),('After','Saved')]:
  key=folder+'/'+index+'.jpg';src=d/stage/(row[0]+'.jpg')
  assert src.stat().st_size>8000
  shutil.copyfile(src,dest/key);files.append(key)
 views.append((index,names[j],names[j]+'   /   Camera at X '+row[1]+' m, Y '+row[2]+' m, Z '+row[3]+' m.'))
trees=rows(d/'Trees.tsv')
lanes=rows(d/'SavedLanes.tsv')
bank=dict(rows(d/'SavedBank.tsv'))
assert len(bank)==3 and len(trees)==len(lanes)==605
doc=['<svg viewBox="0 0 1100 900" role="img" aria-label="Tree groups on the west and east shores" style="width:100%;background:#0a2026;border-radius:8px">']
names=['Spray','Pipes','Catchments','Split Lips']
colors=['#efa575','#9ab8da','#92ebcf','#f5d991']
for j,n in enumerate(names):
 doc.append(f'<text x="{50+j*255}" y="46" fill="{colors[j]}" font-size="22">{n}</text>')
for j in range(4):
 z=3000-j*1600
 offset=23+j*271
 doc.append(f'<text x="{offset+11}" y="95" font-size="15" fill="#cce3dc">Z {z:+} to {z-1600:+}</text>')
 doc.append(f'<rect x="{offset}" y="115" width="255" height="751" rx="6" stroke="#35665e" fill="#102c32"/>')
table=['Tree\tCentre X\tCentre Z\tRoute\tCapsule centre samples (m)']
for i,r in enumerate(trees):
 x,y,z=map(float,r[4:7])
 section=int((3000-z)//1600)
 u=23+section*271+12+(x+460)*.115
 v=122+((3000-z)%1600)*.46
 name=r[1].rsplit(' ',1)[0]
 col=colors[names.index(name.replace(' lips',' Lips'))]
 detour=str(i) in bank
 doc.append(f'<circle cx="{u:.1f}" cy="{v:.1f}" r="{4 if detour else 2.6}" fill="{"none" if detour else col}" stroke="{col}" stroke-width=".8"><title>{r[1]}   X {x:.1f}, Z {z:.1f}</title></circle>')
 route=bank.get(str(i),lanes[i][1]);assert route!='None'
 table.append(f'{r[1]}\t{x:.3f}\t{z:.3f}\t{"around" if detour else "through"}\t{route}')
doc.append('</svg>')
(dest/'Routes.tsv').write_text('\n'.join(table)+'\n')
(dest/'Notes.txt').write_text("""The drowned coast

Five hundred and sixty-seven trees had gaps of at least 75 m at their centres. The new root systems use 1,821 feet for all 605 coastal trees. Root and canopy share the same 36 vertices at all three distances. The bed measurement checks the centre and 16 points on each footing perimeter. The capsule search sweeps a 35 cm radius with 1.24 m between cap centres. Six hundred and two crossings pass under the trees and three follow the bank around them. The previous 113 crossings and the route to the bell wheel were checked against new obstacles.

These are editor measurements. They do not simulate swimming, stereo, audio or client performance. Only the first sixteen comparisons precede the first tree lighting change. The last four compare close-ups before and after geometry with the updated trunk shader. Water ripples advance between shots. Existing support gaps beyond these trees may be visible. The air zones around dry chambers use approximate rectangular boundaries.
""")
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(views)).replace('@plot@',''.join(doc)),encoding='utf-8')
with zipfile.ZipFile(dest/'The drowned coast.zip','w',zipfile.ZIP_STORED)as z:
 for a in files+['Index.html','Notes.txt','Routes.tsv']:z.write(dest/a,a)
with zipfile.ZipFile(dest/'The drowned coast.zip')as z:assert z.testzip()==None and len(z.namelist())==43
print(len(files),'paired camera files and',len(trees),'routes')
