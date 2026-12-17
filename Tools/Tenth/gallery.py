from pathlib import Path
import statistics as stat, json,shutil,zipfile
base=Path('Tools/Tenth')
out=base/'Output'
p=Path('Concepts/Keelhouse/Frame budget')
p.mkdir(exist_ok=True)
def source(path):return [l.split('\t')for l in path.read_text(encoding='utf8').splitlines()]
def collect(path,mode):
 table={}
 for cam,kind,block,count,submit,ms in source(path):
  if kind==mode and int(block)>=0:table.setdefault(cam,[]).append(float(ms))
 return table
before=collect(out/'Second/Times.tsv','Original')
after=collect(out/'Profile/Route.tsv','Profile')
assert before.keys()==after.keys() and len(after)==25 and all(len(v)==6 for v in after.values())
rows=[]
for k in sorted(after,key=lambda k:stat.median(after[k]),reverse=True):
 row=[k,round(stat.median(before[k]),3),round(stat.median(after[k]),3),round(max(after[k]),3),sum(x<=10 for x in after[k])]
 rows.append(row)
 for target,src in [('Earlier',out/('Second/A'+k+'.jpg')),('Current',out/('Profile/'+k+'.jpg'))]:
  shutil.copyfile(src,p/(target+k+'.jpg'))
shutil.copyfile(base/'BuildModel.tsv',p/'BuildModel.tsv')
table='View\tEarlierMs\tCurrentMs\tWorstBlockMs\tUnderOrAt10Of6\n'+''.join('\t'.join(map(str,r))+'\n'for r in rows)
(p/'Route.tsv').write_text(table,encoding='utf8',newline='\n')
shutil.copyfile(p/'Route.tsv',base/'Comparison.tsv')
for src,dst in [('Second/Times.tsv','EarlyBlocks.tsv'),('Profile/Route.tsv','CurrentBlocks.tsv')]:
 shutil.copyfile(out/src,p/dst)
m=sum(r[2]<=10 for r in rows)
stable=sum(r[4]==6 for r in rows)
print(m,stable,stat.median(r[1]for r in rows),stat.median(r[2]for r in rows),rows[:12])
html="""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Keelhouse · Frame budget</title>
<style>
*{box-sizing:border-box}body{margin:0 auto;padding:3vw;max-width:1520px;background:#0c1a20;color:#e7eeec;font:16px/1.5 system-ui,sans-serif}header{display:flex;justify-content:space-between;align-items:baseline;flex-wrap:wrap}h1,h2{font:normal clamp(28px,3vw,46px)/1.1 Georgia,serif;margin:8px 0}h2{font-size:27px}small{color:#91cbbd;letter-spacing:.15em}strong{color:#f6be78}a{color:#9edbc9}main{display:grid;grid-template-columns:2fr minmax(325px,1fr);gap:24px;margin-top:1.2rem}article{min-width:0}#compare{position:relative;aspect-ratio:16/9;background:#071319;overflow:hidden}img{position:absolute;width:100%;height:100%;object-fit:cover;inset:0}#cut{position:absolute;height:100%;width:1px;background:white;top:0}label{display:flex;gap:16px;align-items:center;font-size:14px;margin:.65em 0;color:#bedad5}input{flex:1;accent-color:#fbc885}p{font-size:15px;color:#b4caca;max-width:78ch}aside{max-height:76vh;overflow:auto}button,.labels{display:grid;grid-template-columns:1.25fr 1fr 1fr 1fr;gap:5px;text-align:right;border:0;width:100%;padding:9px 8px;background:#10232a;color:inherit;font:14px system-ui;font-variant-numeric:tabular-nums;border-bottom:1px solid #294049}button{cursor:pointer}span:first-child{text-align:left}button[aria-pressed=true],button:hover{background:#234a51}button[aria-pressed=true]{box-shadow:inset 3px 0 #eeac63}.labels{position:sticky;top:0;color:#b4caca}em{font-style:normal;color:#8cdec2}.late{color:#ffb670}@media(max-width:800px){main{grid-template-columns:1fr}aside{max-height:none}}
</style>
<header><div><small>KEELHOUSE &nbsp; / &nbsp; 10 MS TARGET</small><h1>Frame budget</h1></div><div><strong>@M@ of 25</strong> medians within budget &nbsp; · &nbsp; @S@ passed all six blocks</div></header>
<main><article><h2 id="name"></h2><p id="stats"></p>
<div id="compare"><img id="old" alt="Earlier view"><img id="now" alt="Current view"><div id="cut"></div></div>
<label>Current <input aria-label="Reveal current view" id="split" type="range" min="0" max="100" value="50"> Earlier</label>
<p>Pick a view and drag the slider. Check the planting at Rain, the suspended gardens at Fleece and the distant outline at Harp. The earlier image predates both geometry passes. Water and foliage can vary between captures.</p>
<p>Unity editor camera on an RTX 3060 Laptop GPU at 1920 × 1080, 4× MSAA and an 18 km far plane. One small readback at the end of each ten-render block waits for the graphics card. Earlier results use four blocks and current results use six from a separate run. The slowest block is an average, so individual frames may take longer. These tests exclude headset stereo, avatars and gameplay.</p>
<p>The current column measures the editor before build-time batching. A <a href="BuildModel.tsv">separate batching simulation</a> used copies of 1,370 fixed renderers. Salt Harp measured 10.85 ms and Lark 9.23 ms in that run. Actual client timings remain unverified.</p>
<p><a href="Route.tsv">Results</a> &nbsp; <a href="EarlyBlocks.tsv">Earlier samples</a> &nbsp; <a href="CurrentBlocks.tsv">Current samples</a></p>
</article><aside id="list"><div class="labels"><span>View</span><span>Earlier</span><span>Current</span><span>Slowest</span></div></aside></main>
<script>
const data=@DATA@,el=id=>document.getElementById(id);
function split(){const n=el('split').value;el('now').style.clipPath='inset(0 '+(100-n)+'% 0 0)';el('cut').style.left=n+'%'}
el('split').oninput=split;split();
for(const [k,a,b,c,n] of data){
 const t=document.createElement('button');el('list').append(t);
 t.innerHTML='<span>'+k+'</span><span>'+a.toFixed(2)+'</span><em class="'+(b>10?'late':'')+'">'+b.toFixed(2)+'</em><span>'+c.toFixed(2)+'</span>';
 t.onclick=()=>{for(const btn of document.querySelectorAll('button'))btn.setAttribute('aria-pressed',String(btn===t));
 el('name').textContent=k;el('stats').textContent=a.toFixed(3)+' ms earlier · '+b.toFixed(3)+' ms current · '+n+' of 6 blocks at 10 ms or less';
 el('old').src='Earlier'+k+'.jpg';el('now').src='Current'+k+'.jpg'};
}
document.querySelector('button').click();
</script></html>"""
(p/'Index.html').write_text(html.replace('@M@',str(m)).replace('@S@',str(stable)).replace('@DATA@',json.dumps(rows)),encoding='utf8')
with zipfile.ZipFile(p/'Frame budget.zip','w',compression=zipfile.ZIP_DEFLATED) as archive:
 for f in sorted(p.iterdir()):
  if f.suffix in ('.html','.tsv','.jpg'):archive.write(f,f.name)
with zipfile.ZipFile(p/'Frame budget.zip') as archive:
 assert len(archive.namelist())==55 and archive.testzip() is None
print('Zip bytes',(p/'Frame budget.zip').stat().st_size)
