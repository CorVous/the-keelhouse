from pathlib import Path
import json,re,shutil,zipfile,math
D=Path('Tools/Saddles')
O=D/'Output'
P=Path('Concepts/Keelhouse/The first pearl')
P.mkdir(exist_ok=True)
def read(p):return p.read_text(encoding='utf-8-sig')
rows=[r.split('|')for r in read(D/'Captions.txt').splitlines()]
aim={a[0]:a[1:]for a in (row.split('\t')for row in read(D/'Views.tsv').splitlines())}
assert set(aim)==set(row[0]for row in rows) and len(rows)==34
files=['Index.html','Swims.tsv','Under the vault.wav']
shutil.copyfile(P.parent/'Wash'/files[-1],P/files[-1])
for stage,folder in [('Before','Before'),('Column','After')]:
 (P/folder).mkdir(exist_ok=True)
 for key,*_ in rows:
  fn=key+'.jpg'
  src=O/stage/fn
  assert src.stat().st_size>20000
  shutil.copyfile(src,P/folder/fn)
  files.append(folder+'/'+fn)
def table(k):return [t.split('\t')for t in read(O/(k+'.tsv')).splitlines()]
lanes=table('SavedLanes')
with (P/'Swims.tsv').open('w',encoding='utf-8')as f:
 print('Area','Line in Unity metres (X, Y, Z)',sep='\t',file=f)
 for row in lanes:print(*row,sep='\t',file=f)
def chart(title,x,z,scale):
 def pos(a,b):return (270+(float(a)-x)*scale,274-(float(b)-z)*scale)
 g=['<svg viewBox="0 0 540 540" style="width:100%;background:#09232c" role="img" aria-label="'+title+' routes">',f'<text x="22" y="31" fill="#ffe4bc" font-size="18">{title}</text><text x="483" y="31" fill="#fde4c9">N ↑</text>']
 for row in table('SavedDepth'):
  u,v=pos(row[1],row[3])
  if 0<u<540 and 0<v<540:g.append(f'<circle cx="{u:.1f}" cy="{v:.1f}" r="{max(2,.54*scale*float(row[4])):.2f}" fill="#577a7d"><title>X {float(row[1]):.1f} · Z {float(row[3]):.1f}</title></circle>')
 if scale>5:
  u,v=pos(71,-7)
  g.append(f'<circle cx="{u}" cy="{v}" r="{5*scale}" fill="#ffbf64" fill-opacity=".11" stroke="#ffbf64"/>')
 for line in lanes:
  pts=[pos(a,b)for a,b in re.findall(r'\(([\d.-]+), [\d.-]+, ([\d.-]+)\)',line[-1])]
  (u,v),(e,k)=pts[:2]
  if not (0<u<540 and 0<v<540):continue
  g.append(f'<path d="M{u:.1f} {v:.1f}L{e:.1f} {k:.1f}" stroke="#7adbd0" stroke-width="2.25" stroke-linecap="round"><title>{line[0]} · {line[-1]}</title></path>')
  if scale<1:g.append(f'<circle cx="{e:.1f}" cy="{k:.1f}" r="2.0" fill="#ffdb98"/>')
  else:g.append(f'<text x="{min(475,u+6):.1f}" y="{v-6:.1f}" fill="#fdf6df" font-size="13">{line[0]}</text>')
 unit=20 if scale>1 else 1000
 g.append(f'<path d="M24 516h{unit*scale}" stroke="#e7ad69" stroke-width="3"/><text x="24" y="505" fill="#e7ad69" font-size="12">{unit} m</text></svg>')
 return ''.join(g)
maps=chart('Nursery',72,-20,8)+chart('Keelhouse',530,-215,.071)
page=read(D/'Guide.html').replace('@rows@',json.dumps(rows)).replace('@charts@',maps)
(P/'Index.html').write_text(page,encoding='utf-8')
arc=P/'The first pearl.zip'
with zipfile.ZipFile(arc,'w',zipfile.ZIP_DEFLATED) as a:
 for fn in files:a.write(P/fn,fn)
with zipfile.ZipFile(arc)as a:assert a.testzip()==None and len(a.namelist())==71
print(arc,arc.stat().st_size)
