from pathlib import Path
here=Path(__file__).resolve().parent
src=here.parent/'Syzygy'
t=(src/'Clock.cs.txt').read_text(encoding='utf-8-sig')
t=t[:t.index('if(!prog')]+"""var actual=roots.SelectMany(r=>r.GetComponentsInChildren<Nightjar.KeelDaywatch>()).Single();
if(!prog||!sky.GetTexture("_Hours")||!sky.GetTexture("_Stars")||actual.sources.Length==0||actual.chambers.Length==0||actual.chambers.Any(v=>!v)||actual.pools.Any(r=>!r))return "Invalid current scene bindings";
"""+t[t.index('Action<Nightjar.KeelDaywatch>'):]
for a,b in zip(['lod.LightVolumeInstances','patches','indices','mats'],['chambers','pools','slots','sources']):
    t=t.replace(a+'.ToArray()','actual.'+b)
t=t.replace('Tools/Syzygy/Output/','Tools/ThirdVisit/Output/').replace('// PHOTOS',(src/'Plates.cs.txt').read_text(encoding='utf-8-sig'))
(here/'Output').mkdir(exist_ok=True)
(here/'Output/Orbit.cs.txt').write_text(t,encoding='utf8')
dive=t[:t.index('string phase="Sky"')]+(here/'Dive.cs.txt').read_text(encoding='utf8')+t[t.index(' System.IO.File.WriteAllLines(outdir+"Clock.tsv"'):]
(here/'Output/Dive.cs.txt').write_text(dive.replace('Clock.tsv','Dive.tsv'),encoding='utf8')
