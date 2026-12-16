from pathlib import Path
import shutil,json,zipfile
D=Path('Tools/Culvert')
O=D/'Output'
P=Path('Concepts/Keelhouse/Pressure gallery')
P.mkdir(exist_ok=True)
rows=[
 ['Soundings','Through the central bay','The run of boards should continue all the way under the pressure frames.'],
 ['Intake','Down from the south','The air pocket follows the sloping roof. Water remains over the tube.'],
 ['Samples','Sampling bench','The bench sits against the west wall at Z 301. The bunk and a row of specimen dishes sit beside the window.'],
 ['Pumps','The pump bay','The clear aisle runs past the brine pumps.'],
 ['Bins','Sorting trays','Looking back toward the pumps from the northern approach.'],
 ['Outfall','The north grade','A short curve eases the transition from the boards onto the ramp.'],
 ['Windows','Outside the panes','Swim beside the pressure windows. The silt meets the foundation below the glass.'],
 ['Foundations','The deep end','The last six pairs of piles now follow the shelf as it drops away under the ramp.']]
files=['Index.html','Under the vault.wav']
for phase,name in [('Before','Before'),('Saved','After')]:
 (P/name).mkdir(exist_ok=True)
 for k,*_ in rows:
  fn=k+'.jpg'
  shutil.copyfile(O/phase/fn,P/name/fn)
  files.append(name+'/'+fn)
shutil.copyfile(P.parent/'Wash'/files[1],P/files[1])
def coords(stage):
 result=[]
 for row in (O/(stage+'Bed.tsv')).read_text(encoding='utf-8-sig').splitlines():
  z,h,d=map(float,row.split())
  result.append((z,h,d))
 return result
pre,post=map(coords,('Before','Saved'))
assert min(d for z,y,d in post)>.21
def line(A,deck=False):
 return ' '.join(f'{36+(z-225)*3:.1f},{36-18*(y-(0 if deck else d)):.1f}'for z,y,d in A)
plot=f'''<svg viewBox="0 0 960 340" style="width:100%;background:#09232c" role="img" aria-label="Longitudinal section of floor and shelf">
<path d="M36 47H924" stroke="#63979d" stroke-dasharray="7 5"/>
<polyline points="{line(pre)}" fill="none" stroke="#f29179" stroke-width="4"/>
<polyline points="{line(post)}" fill="none" stroke="#69cbb6" stroke-width="4"/>
<polyline points="{line(post,True)}" fill="none" stroke="#ffe3ac" stroke-width="3"/>
<g fill="#f8eedd" font-size="17"><text x="36" y="24">South</text><text x="850" y="24">North</text><text x="390" y="34">Water level</text>
<text x="250" y="151">Samples</text><text x="429" y="151">Pump bay</text>
<text x="42" y="316" fill="#f29179">Original shelf</text><text x="237" y="316" fill="#69cbb6">Cleared shelf</text><text x="449" y="316" fill="#ffe3ac">Walking surface</text></g></svg>'''
page=(D/'Guide.html').read_text(encoding='utf-8-sig').replace('@rows@',json.dumps(rows)).replace('@plot@',plot)
(P/'Index.html').write_text(page,encoding='utf-8')
arc=P/'Pressure gallery.zip'
with zipfile.ZipFile(arc,'w',zipfile.ZIP_DEFLATED) as a:
 for f in files:a.write(P/f,f)
with zipfile.ZipFile(arc)as a:assert a.testzip()==None and len(a.namelist())==18
print(min(d for z,y,d in pre),min(d for z,y,d in post),arc.stat().st_size)
