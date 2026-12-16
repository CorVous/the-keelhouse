"""Package matched same-frame photographs and separate measurements from the saved scene."""
from pathlib import Path
from collections import defaultdict
from statistics import median
import json,zipfile,re
here=Path(__file__).resolve().parent
raw=here/'Output'/'Fine'
out=here.parents[1]/'Concepts/Keelhouse/Rushes'
def rows(name):
    return [r.split('\t') for r in (raw/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
times=defaultdict(list)
for name in ('Times','SavedTimes'):
    for k,i,p,v in rows(name):
        if int(i)>=3:times[k,p].append(float(v))
def ms(k,p):
    val=times[k,p]
    if not val:return None
    assert len(val)==13
    return round(median(val),2)
labels={'Lark':'Looking north from Lark','Harp':'The long view from Salt Harp','Marsh':'Above the upper terraces','Falls':'Looking back over the weirs','Cloud':'The fields from the east','Cape':'From the cape','Intake':'The intake','Reef':'From the reef','Sound':'Looking across the Sound','North':'North approach','Silk':'Between the branches'}
items={}
cards=[]
for k,change,high,avg in rows('Pixels'):
    label=labels.get(k,k[:-1]+' walk · '+k[-1])
    for folder,source in [('Before','Before'),('After','Trial'),('Saved','Saved')]:
        buf=(raw/source/(k+'.jpg')).read_bytes()
        assert buf[:2]==b'\xff\xd8' and buf[-2:]==b'\xff\xd9'
        items[folder+'/'+k+'.jpg']=buf
    cards.append([k,label,ms(k,'Before'),ms(k,'Trial'),ms(k,'Saved'),int(change)])
    if ms(k,'Before'):print(*cards[-1])
assert len(cards)==21
order=['Falls','Reed3','Plume4','Marsh','Harp','Lark']
cards.sort(key=lambda c:order.index(c[0]) if c[0] in order else len(order))
viewer=(here.parent/'Range/Viewer.html').read_text(encoding='utf8')
viewer=viewer.replace('ACROSS','RUSHES').replace('Across ·','Rushes ·')
viewer=viewer.replace('Original triangles','Original · ms').replace('Saved scene','Trial · ms').replace('New distance meshes in view','Saved · ms')
viewer=viewer.replace('fmt(a)','a===null?"—":a.toFixed(2)').replace('fmt(b)','b===null?"—":b.toFixed(2)').replace('textContent=fmt(n)','textContent=n===null?"—":n.toFixed(2)').replace("fmt(a-b)+'  ·  '+","a===null?'—':")
viewer=re.sub(r'<p>Drag across.*?</p>',"""<p>Drag the divider to compare the original and the chosen trial in the same Unity editor frame. The five timed shots show median render and readback time. The reduction compares alternating original and trial renders. Saved views ran separately. These measurements cannot predict headset frame rates.</p>
<p><a style="color:#ffbf8d" id="saved">Open the saved view</a> · <a style="color:#ffbf8d" href="Notes.md">Field notes</a></p>""",viewer)
viewer=viewer.replace("el('before').src=","el('saved').href='Saved/'+key+'.jpg';el('before').src=")
items['Index.html']=viewer.replace('PHOTO_DATA',json.dumps(cards,ensure_ascii=False)).encode()
items['Notes.md']=(here/'README.md').read_bytes()
items['Views.tsv']=(here/'Views.tsv').read_bytes()
for key in ['Times','Pixels','SavedTimes']:items[key+'.tsv']=(raw/(key+'.tsv')).read_bytes()
out.mkdir(exist_ok=True)
archive=out/'Rushes.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=4)as z:
    for k,v in items.items():
        p=out/k
        p.parent.mkdir(exist_ok=True)
        p.write_bytes(v)
        z.writestr(k,v)
with zipfile.ZipFile(archive)as z:assert z.testzip()is None and all(z.read(k)==v for k,v in items.items())
print(len(items),'files',archive.stat().st_size,'bytes verified')
