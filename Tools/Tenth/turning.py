"""Package the turning test without loading any external resources."""
from pathlib import Path
from collections import defaultdict
import sys, json, shutil, zipfile
from statistics import median
from sweep import summary
root=Path('Tools/Tenth')
out=root/'Output'
refit='--refit' in sys.argv
lantern='--lantern' in sys.argv
prefix='Lantern' if lantern else ''
headway=lantern or '--headway' in sys.argv
passage=headway or '--passage' in sys.argv
assert not (refit and passage)
stage='Lantern' if lantern else 'Headway' if headway else 'Passageway' if passage else 'Refit' if refit else 'Turning'
timing=(stage+'Timings.tsv') if refit or passage else 'Sweep.tsv'
table=(stage+'Times.tsv') if refit or passage else 'SweepTimes.tsv'
dest=Path('Concepts/Keelhouse')/(stage+'Timings' if lantern else stage)
dest.mkdir(exist_ok=True)
summary(table,timing,111)
views={k:rest for line in (root/'Traverse.tsv').read_text().splitlines() for k,*rest in [line.split('\t')]}
blocks=defaultdict(list)
for line in (out/timing).read_text().splitlines():
 k,mode,j,n,sub,ms=line.split()
 if int(j)>=0:blocks[k].append(float(ms))
assert views.keys()==blocks.keys()
rows=[]
for key,times in blocks.items():
 a=views[key]
 pos=list(map(float,a[:6]))
 rows.append(dict(name=key,line=a[7] if len(a)>7 else '',pos=pos,mid=median(times),peak=max(times),times=times))
rows.sort(key=lambda r:-r['mid'])
print('Median across views',median(r['mid'] for r in rows))
print('Rail medians above target',sum(r['mid']>10 and r['name'].startswith('Rail')for r in rows))
files=[]
for r in rows:
 p=out/(stage if refit or passage else 'Sweeps')/(r['name']+'.jpg')
 assert p.stat().st_size>1024 and p.read_bytes()[:2]==b'\xff\xd8'
 files.append(p)
files.extend([root/table,root/'Traverse.tsv',out/timing])
sight=root/'Sightlines.tsv'
if refit and sight.is_file():
 counts={k:cols for v in sight.read_text().splitlines()[1:] for k,*cols in [v.split('\t')]}
 if all(r['name'] in counts and abs(r['mid']-float(counts[r['name']][3]))<.000051 for r in rows):
  for r in rows:
   n,t,submit,_=counts[r['name']]
   r.update(renderers=int(n),triangles=int(t),submit=float(submit))
  files.append(sight)
if passage:
 previous,first,second_run=('Headway','LanternMotion','LanternBacktrack') if lantern else ('Passageway','Motion','Backtrack') if headway else ('Refit','Cruise','ReturnTrip')
 history={v[0]:float(v[2]) for v in [line.split() for line in (root/(previous+'Times.tsv')).read_text().splitlines()[1:]]}
 routes={v[0]:v for v in [line.split() for line in (root/(first+'Times.tsv')).read_text().splitlines()[1:]]}
 second={v[0]:v for v in [line.split() for line in (root/(second_run+'Times.tsv')).read_text().splitlines()[1:]]}
 assert routes.keys()==second.keys()
 for r in rows:
  k=r['name']
  r['previous']=history[k]
  if k in routes:r['cruise']=[float(t)for t in routes[k][1:5]+second[k][1:5]]
 files.extend([root/(previous+'Times.tsv'),root/(first+'Times.tsv'),out/(first+'.tsv'),root/(second_run+'Times.tsv'),out/(second_run+'.tsv')])
if headway:
 compass={x[0]:list(map(float,x[1:])) for x in (line.split() for line in (root/(prefix+'CompassTimes.tsv')).read_text().splitlines()[1:])}
 assert compass.keys()==views.keys()
 for r in rows:r['compass']=compass[r['name']]
 files.extend([root/(prefix+'CompassTimes.tsv'),root/(prefix+'PaceTimes.tsv'),out/(prefix+'Compass.tsv'),out/(prefix+'Pace.tsv')])
repeat=headway and not lantern and (out/'RepeatTurnTimings.tsv').exists()
if repeat:
 summary('RepeatTurnTimes.tsv','RepeatTurnTimings.tsv',111)
 other=defaultdict(list)
 for line in (out/'RepeatTurnTimings.tsv').read_text().splitlines():
  key,_,j,_,_,ms=line.split()
  if int(j)>=0:other[key].append(float(ms))
 assert other.keys()==views.keys()
 for r in rows:r['repeat']=other[r['name']]
 files.extend([root/'RepeatTurnTimes.tsv',out/'RepeatTurnTimings.tsv'])
for p in files:shutil.copyfile(p,dest/p.name)
page="""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Keelhouse · Turning test</title>
<style>
*{box-sizing:border-box}body{background:#0c2024;color:#faf4dd;font:16px/1.5 system-ui;margin:auto;padding:2.4vw;max-width:1430px}
h1,h2,p{margin:0 0 .6rem}h1{font:500 clamp(2.1rem,4vw,4rem) Georgia}
h2{font:500 1.7rem Georgia}a,small{color:#b0d8d4}p{color:#bed2ce;max-width:90ch}
header{letter-spacing:.17em;font-size:12px;color:#f3b87d}section{display:grid;grid-template-columns:minmax(244px,25%) 1fr;gap:2vw;margin:24px 0}
button,select{font:inherit;color:inherit;border:0;cursor:pointer;padding:.48rem .7rem;background:#153237}
select,.item{width:100%}#list{overflow:auto;max-height:75vh}
.item{display:flex;justify-content:space-between;background:transparent;text-align:left;font-variant-numeric:tabular-nums;border-bottom:1px solid #213b40}
.item:hover,.item[aria-pressed=true]{background:#245056}b{font-weight:550}b.ok{color:#81ddbf}b.mixed{color:#f9d38b}b.slow{color:#ff926d}img{display:block;width:100%;aspect-ratio:16/9;margin:12px 0}
aside{font-size:.9rem;color:#b0d1d0}#readings{display:flex;flex-wrap:wrap;gap:1em;margin:.5em 0}
#readings b{padding:.2em .55em;background:#152e30}footer{border-top:1px solid #395455;padding:1rem 0}
@media(max-width:760px){section{display:flex;flex-direction:column-reverse}#list{max-height:35vh}}
</style><header>KEELHOUSE　 /　 PERFORMANCE STUDY</header><h1>Turning through the world</h1>
<p id="score"></p><small>10 ms target　·　1920 × 1080　·　4× MSAA　·　RTX 3060 Laptop　·　Unity editor</small>
<section><div><select id="filter" aria-label="Choose views"><option value="all">All views by median</option><option value="slow">Median over 10 ms</option><option value="mixed">Occasional overruns</option><option value="rail">Trolley routes</option><option value="peak">Slowest blocks first</option></select><div id="list"></div></div>
<main id="detail"><h2 id="title"></h2><aside id="location"></aside><img id="shot" alt=""><div id="readings"></div><aside id="cost"></aside><aside id="axes"></aside>
<p>Each value averages ten renders while the camera turns from −9° to +9°. The image shows the centre of the turn.</p>
<aside><b class="slow">Over budget</b>　<b class="mixed">Median passes, some blocks over</b>　<b class="ok">All four blocks pass</b></aside></main></section>
<footer><p>These are mono camera measurements with simulated static batching and the world’s clustered lighting. Client scripts, avatar rendering and stereo headset load are outside the test. A passing average can include individual frames over budget.</p>
<a href="SweepTimes.tsv">Summary</a>　<a href="Sweep.tsv">Raw blocks</a>　<a href="Traverse.tsv">Camera coordinates</a></footer>
<script>
const rows=DATA,el=id=>document.getElementById(id),fmt=x=>x.toFixed(2)+' ms';
const maximum=r=>Math.max(r.peak,...(r.repeat||[]));
const state=r=>r.mid>10?'slow':maximum(r)>10?'mixed':'ok';
el('score').textContent=rows.filter(r=>r.mid<=10).length+' of '+rows.length+' views passed by median. '+rows.filter(r=>r.peak<=10).length+' passed all four blocks.';
function show(r){
 el('title').textContent=r.name+'  ·  '+fmt(r.mid)+' median';
 el('location').textContent=(r.line?r.line+' line  /  ':'')+'XYZ  '+r.pos.slice(0,3).map(x=>x.toFixed(1)).join('   /   ')+' metres';
 el('cost').textContent=r.renderers?'Centre view · '+r.renderers.toLocaleString()+' renderers · '+r.triangles.toLocaleString()+' triangles · '+fmt(r.submit)+' median submission time including stalls':'';
 if(r.previous)el('cost').textContent='Previous sweep median '+fmt(r.previous)+(r.cruise?' · Moving medians '+fmt(r.cruise[0])+' / '+fmt(r.cruise[4])+' · '+(r.cruise[3]+r.cruise[7])+' of 120 moving blocks within budget':'');
 if(r.compass)el('axes').innerHTML='Wide turns from this spot · '+r.compass.map((x,i)=>'NESW'[i]+' <b class="'+(x<=10?'ok':'slow')+'">'+fmt(x)+'</b>').join('　');
 el('shot').src=r.name+'.jpg';el('shot').alt='Keelhouse from '+r.name;
 el('readings').innerHTML=r.times.map(t=>'<b class="'+(t<=10?'ok':'slow')+'">'+fmt(t)+'</b>').join('');
 if(r.repeat)el('readings').innerHTML+='<span>Repeat</span>'+r.repeat.map(t=>'<b class="'+(t<=10?'ok':'slow')+'">'+fmt(t)+'</b>').join('');
 for(const b of el('list').children)b.setAttribute('aria-pressed',b.value===r.name);
}
function render(){
 const f=el('filter').value, list=el('list');
 const visible=rows.filter(r=>f==='all'||f==='peak'||state(r)===f||(f==='rail'&&r.name.startsWith('Rail')));
 if(f==='peak')visible.sort((a,b)=>maximum(b)-maximum(a));
 list.replaceChildren();
 for(const r of visible){
  const b=document.createElement('button');b.className='item';b.value=r.name;
  b.innerHTML=r.name+'<b class="'+state(r)+'">'+fmt(f==='peak'?maximum(r):r.mid)+'</b>';
  b.onclick=()=>show(r);list.append(b);
 }
 list.scrollTop=0;
 el('detail').hidden=!visible.length;
 if(visible.length)show(visible[0]);else list.textContent=f==='slow'?'All view medians are within budget.':'No matches';
}
el('filter').onchange=render;render();
</script></html>"""
if passage:
 page=page.replace('</footer>',f'　<a href="{previous}Times.tsv">Previous sweep</a>　<a href="{first}Times.tsv">Moving tests</a>　<a href="{first}.tsv">Moving blocks</a>　<a href="{second_run}Times.tsv">Reverse test order</a>　<a href="{second_run}.tsv">Second run blocks</a></footer>')
 page=page.replace('Each value averages', 'The turning test starts after the distance changes settle. Each value averages')
 page=page.replace('These are mono','Two moving tests each cover 600 frames along each of 12 short paths with local distance checks in C#. These are mono')
if headway:
 page=page.replace('</footer>', f'　<a href="{prefix}CompassTimes.tsv">Wide turns</a>　<a href="{prefix}Compass.tsv">Wide blocks</a>　<a href="{prefix}PaceTimes.tsv">Individual renders</a>　<a href="{prefix}Pace.tsv">Raw samples</a></footer>')
 page=page.replace('The image shows the centre of the turn.', 'The image shows the centre of the original turn. Wide turns face the four compass points at 90° vertical FOV. North looks along +Z, east along +X. Each uses one block.')
 page=page.replace('<footer>', '<footer><p>The individual render study checks 16 demanding views. Drain waits for the GPU after every render and includes the cost of that wait. Submit measures the CPU call while work queues. Stream mean includes the final GPU wait over each 36-render sequence. A suffix such as N means the north-facing wide turn.</p>')
if repeat:
 page=page.replace('</footer>', '　<a href="RepeatTurnTimes.tsv">Repeat summary</a>　<a href="RepeatTurnTimings.tsv">Repeat blocks</a></footer>')
 nmedian=sum(median(v)<=10 for v in other.values())
 nblocks=sum(t<=10 for v in other.values() for t in v)
 page=page.replace('passed all four blocks.', f'passed all four original blocks. The repeat passed {nmedian} of 111 medians and {nblocks} of 444 blocks.').replace('All four blocks pass','All eight blocks pass').replace('The image shows','The repeat uses the same shaders and camera angles after export. The image shows')
if sight in files:
 page=page.replace('</footer>','　<a href="Sightlines.tsv">Renderer counts</a></footer>')
(dest/'Index.html').write_text(page.replace('SweepTimes.tsv',table).replace('Sweep.tsv',timing).replace('DATA',json.dumps(rows)),encoding='utf8')
with zipfile.ZipFile(dest/(stage+'.zip'),'w',zipfile.ZIP_STORED)as z:
 for p in [dest/'Index.html',*files]:z.write(p,p.name)
with zipfile.ZipFile(dest/(stage+'.zip'))as z:
 assert len(z.namelist())==115+int(sight in files)+5*int(passage)+4*int(headway)+2*int(repeat) and z.testzip() is None
