"""Package matched same-frame photographs and separate measurements from the saved scene."""
from pathlib import Path
from collections import defaultdict
from statistics import median
import json,zipfile,re
here=Path(__file__).resolve().parent
raw=here/'Output'
out=here.parents[1]/'Concepts/Keelhouse/Trading marks/Court'
def rows(name):
    return [r.split('\t') for r in (raw/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
times=defaultdict(list)
for name in ('Times','SavedTimes'):
    for k,i,p,v in rows(name):
        if int(i)>=3:times[k,p].append(float(v))
def ms(k,p):
    val=times[k,p]
    if not val:return None
    assert len(val)==21
    return round(median(val),2)
labels=dict(Bank='White Forest bank',Below='Below the canal',Glass='Court from the high glass',West='Western approach',Crossing='Tow road',Town='Over Lockwater',Spur='Along the spur',Reef='From the reef',Sound='Across the Sound',Waterline='At water level',Lark='Looking north from Lark',Harp='Looking south from Salt Harp',Aisle='Western market aisle',Tenders='Tenders',Thread='Waxed thread',Tea='Last tea',Silk='The silk beds',Loft='Measuring House',Arcade='Eastern arcade',Aerial='Over the houses',Bend='From the bend',Lane='The cloth gate',Canal='Under the arches',Stair='West water stair',Roof='The double vault')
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
assert len(cards)==25
order=['Aerial','Bank','Aisle','Harp','Lark','Town']
cards.sort(key=lambda c:order.index(c[0]) if c[0] in order else len(order))
viewer=(here.parent/'Range/Viewer.html').read_text(encoding='utf8')
viewer=viewer.replace('ACROSS','LONG COURT').replace('Across ·','Long court ·')
viewer=viewer.replace('Original triangles','Original · ms').replace('Saved scene','Trial · ms').replace('New distance meshes in view','Saved · ms')
viewer=viewer.replace('fmt(a)','a===null?"—":a.toFixed(2)').replace('fmt(b)','b===null?"—":b.toFixed(2)').replace('textContent=fmt(n)','textContent=n===null?"—":n.toFixed(2)').replace("fmt(a-b)+'  ·  '+","a===null?'—':")
viewer=re.sub(r'<p>Drag across.*?</p>',"""<p>This study predates the trading signs. <a style='color:#ffbf8d' href='../Index.html'>Return to the market</a>. Drag the divider to compare the original and the chosen trial in the same Unity editor frame. The six timed shots show median render and readback time. The reduction compares alternating original and trial renders. Saved views ran separately. These measurements cannot predict headset frame rates.</p>
<p><a style="color:#ffbf8d" id="saved">Open the saved view</a> · <a style="color:#ffbf8d" href="Notes.md">Field notes</a></p>""",viewer)
viewer=viewer.replace("el('before').src=","el('saved').href='Saved/'+key+'.jpg';el('before').src=")
items['Index.html']=viewer.replace('PHOTO_DATA',json.dumps(cards,ensure_ascii=False)).encode()
items['Notes.md']=(here/'README.md').read_bytes()
items['Views.tsv']=(here/'Views.tsv').read_bytes()
for key in ['Times','Pixels','SavedTimes']:items[key+'.tsv']=(raw/(key+'.tsv')).read_bytes()
court=items
items={'Court/'+n:v for n,v in court.items()}
out=out.parent
signs=here.parent/'Emblems'
photos=signs/'Output'
trades=[r.split('\t')[:2] for r in (signs/'Trades.tsv').read_text().splitlines()]
views=[r.split('\t') for r in (signs/'Views.tsv').read_text().splitlines()]
titles=['From the high glass','Sail patches and waxed thread','Behind the spool','The final tea tables','Eastern arcade','The cloth gate','Across the canal','Over the double vault','Midway along the aisle','Storm lamps','From the south','Leaving Last Tea','Breakfast','A crescent over a cup','Reverse of the tea sign','Loose herbs','Tally games','Waxed thread','Looking south']
assert len(views)==len(titles)
pairs=[[v[0],name] for v,name in zip(views,titles)]
pairs.sort(key=lambda a:a[0]!='Aisle')
for v,name in pairs:
    for dest,src in [('Before','Before'),('After','Saved')]:
        items[f'{dest}/{v}.jpg']=(photos/src/(v+'.jpg')).read_bytes()
for i in range(32):
    for suffix in 'NS':
        f=f'Faces/{i:02d}{suffix}.jpg'
        items[f]=(photos/f).read_bytes()
items['Index.html']=(signs/'Guide.html').read_text(encoding='utf8').replace('TRADE_ITEMS',json.dumps(trades)).replace('VIEW_ITEMS',json.dumps(pairs)).encode('utf8')
for f in ['Supports.tsv','Clearance.tsv']:items[f]=(photos/f).read_bytes()
items['Notes.md']=(signs/'README.md').read_bytes()
assert sum(k.endswith('.jpg')for k in items)==177
out.mkdir(exist_ok=True)
archive=out/'Trading marks.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=4)as z:
    for k,v in items.items():
        p=out/k
        p.parent.mkdir(exist_ok=True,parents=True)
        p.write_bytes(v)
        z.writestr(k,v)
with zipfile.ZipFile(archive)as z:assert z.testzip()is None and all(z.read(k)==v for k,v in items.items())
print(len(items),'files',archive.stat().st_size,'bytes verified')
