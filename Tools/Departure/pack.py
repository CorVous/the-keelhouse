"""Create a portable local review archive from the recorded editor evidence."""
import json,zipfile,re,shutil,sys,hashlib
from pathlib import Path
from urllib.parse import unquote
from stops import stops,views
from atlas import atlas
base=Path(__file__).resolve().parent
root=base.parents[1]/'Concepts/Keelhouse'
out=base/'Output'
preview='--preview' in sys.argv
dest=out/'Pilot' if preview else root/'First crossing'
dest.mkdir(exist_ok=True)
def copy(src,rel):
 f=dest/rel
 f.parent.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(src,f)
def write(path,s):
 (dest/path).write_text(s,encoding='utf8')
data=atlas(root,dest/'Atlas')
sys.path.insert(0,str(base.parent))
from Reflections.verify import write_gallery
write_gallery(dest/'Fog')
for sub,folder in [('Ferry Trials','Ferry'),('By the bend','Rain'),('Three moons','Sky')]:
 with zipfile.ZipFile(root/sub/(sub+'.zip'))as z:
  assert z.testzip()is None
  for f in z.namelist():
   if not f.endswith(('.jpg','.html','.txt','.tsv')):continue
   p=Path(f)
   assert not p.is_absolute() and '..' not in p.parts and ':' not in f
   rel=Path(folder)/f
   assert (root/sub/p).read_bytes()==z.read(f),f
   copy(root/sub/p,rel)
 page=dest/folder/'Index.html'
 txt=page.read_text(encoding='utf-8-sig')
 assert '<title>'in txt
 pos=txt.index('</style>')+len('</style>')
 txt=txt[:pos]+'<div style="padding:12px 3%;font:16px system-ui"><a href="../Index.html" style="color:inherit">← Test walks</a></div>'+txt[pos:]
 page.write_text(txt,encoding='utf8')
copy(root/(views[0]+'.jpg'),'Views/Approach.jpg')
for key,group,title,desc,url,link,idx in stops:
 copy(root/(views[idx]+'.jpg'),'Views/'+key+'.jpg')
 if '#'in url:assert url.split('#')[1] in data['tours']
for src,target in [('Keelhouse.tsv','Main.tsv'),('Keelhouse Trials.tsv','Trials.tsv')]:copy(out/src,target)
copy(root/'Creative brief.md','Brief.md')
copy(root/'Asset ledger.md','Credits.md')
def flatten(f):
 p=dest/f
 s=p.read_text(encoding='utf-8-sig')
 s=s.replace('](Asset%20ledger.md)','](Credits.md)')
 s=re.sub(r'\[([^\]]*)\]\((?!https?://|Credits\.md)[^)]*\)',r'\1',s)
 p.write_text(s,encoding='utf8')
for p in ('Brief.md','Credits.md'):flatten(p)
audit=json.loads((out/'result.json').read_text())
main,trial=audit
assert (main['live'],trial['live'])==(308,105)
info=['The Keelhouse · 622ee268 · Windows','',
 'Extract the whole ZIP and open Index.html. This is a companion to the project. The .vrcw file is separate.',
 'The checklist covers areas worth testing first. Test entries start empty. Save notes as text to keep them if your browser clears local data.',
 'The small private Trials world and the main world have different identifiers. This package does not upload anything.',
 '','Routes and pictures',
 'The guide updates boarding instructions on the existing Lockwater survey. There are 283 destinations with continuous outbound and return itineraries. Its checks compare consecutive leg identifiers and endpoints. Newer areas may be missing. Photographs here are prior Unity captures. The Rain gallery has matched views from the 17 December towpath pass.',
 '','Controls',
 'The static check reads each active Nightjar script with an Interact method and an enabled collider on the same GameObject in the two saved scenes. Distances match by type. The TSVs also include the automatic theatre controller, which has no clickable collider.',
 'Main and Trials share '+str(len(trial['programs']))+' serialized program references. The limited sky, lighting and soundscape in Trials differ from the main world. This cannot verify the state of a remote instance.',
 '','Type | distance in metres | main | trials']
for kind in sorted(main['reach']):
 for dist,n in sorted(main['reach'][kind].items()):info.append(' | '.join(map(str,(kind,dist,n,trial['reach'][kind][dist]))))
info+=['','The desktop checks do not verify live network handoffs, headset comfort, avatar lighting, stereo reflections, frame times or actual upload size.']
if preview:
 size='pending'
 write('Build.txt','Pending')
 write('Water.tsv','Pending')
else:
 report=(out/'Report.txt').read_text(encoding='utf-8-sig')
 assert 'Loaded True Assets/Scenes/Keelhouse.unity'in report and 'Succeeded errors 0 warnings 13 StandaloneWindows64'in report
 assert 'Scene modified False' in report and report.count('Command TCS timed out')==6
 assert report.count("Shader warning in 'RED_SIM/VRCLV Volumetric Fog Froxel Resolve'")==3
 assert report.count("Shader warning in 'Hidden/VRCLV/PointLightShadowRuntimeBlur'")==4
 assert 'Gravel asset records in Unity report 2'in report and report.count('Assets/Nightjar/Keelhouse/Evenfall/Gravel.asset')==4
 assert 'Active light probe count 25371' in report and 'RED_SIM managers 1' in report
 water=(out/'Water.tsv').read_text(encoding='utf-8-sig').splitlines()
 assert len(water)==56 and all(row.split('\t')[1]=='Mochie/Water' for row in water)
 info+=['','What to check in VR','The build log has six Unity bridge timeouts, three RED_SIM mirror and fog ray warnings and four point shadow filter warnings. Compare the views in each eye. See Fog/Index.html for the reflected view test. The additional mirror volume and runtime point light shadows were disabled in the scene.',
 'The SDK reported both new gravel meshes. Unity reopened a single Keelhouse scene in the world bundle. The editor scene retained 25,371 active probes, one RED_SIM manager and 56 full desktop Mochie/Water materials.']
 vrcw=Path(next(t for t in report.splitlines()if t.endswith('.vrcw')))
 digest=hashlib.sha256()
 with vrcw.open('rb')as f:
  while block:=f.read(4*1024*1024):digest.update(block)
 n=vrcw.stat().st_size
 assert digest.hexdigest()=='553f268556a7e0594087c15682800488002137d5dd742a624970cdf5764ae938'
 assert n<10**9 and f'Built {n} bytes'in report
 size=f'{n/1000000:.1f}'
 report=report.replace(str(vrcw),vrcw.name)
 write('Build.txt',report+'\nSHA-256 '+digest.hexdigest()+'\n')
 copy(out/'Water.tsv','Water.tsv')
 info+=['','Build','Main scene after SDK save, SHA-256 '+main['sha256'],'Trials scene, SHA-256 '+trial['sha256'],'Bundle, SHA-256 '+digest.hexdigest()]
write('Checks.txt','\n'.join(info)+'\n')
write('Index.html',(base/'Guide.html').read_text(encoding='utf8').replace('@stops@',json.dumps([l[:-1] for l in stops])).replace('@mb@',size))
for page in dest.rglob('*.html'):
 s=page.read_text(encoding='utf-8-sig')
 for url in re.findall(r'(?:href|src)="([^"]*)"',s):
  if url.startswith(('#','https://','http://')):continue
  p=(page.parent/unquote(url.split('#')[0])).resolve()
  assert p.is_relative_to(dest) and p.is_file(),p
for k,group,title,desc,url,link,idx in stops:
 if url:assert(dest/url.split('#')[0]).is_file()
assert len(stops)==len(set(r[0]for r in stops))==10
assert len(list((dest/'Sky').glob('*.jpg')))==8
if not preview:
 archive=dest/'First crossing.pending'
 with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
  for f in sorted(dest.rglob('*')):
   if f.is_file()and f.suffix in ['.html','.txt','.md','.jpg','.png','.tsv']:z.write(f,f.relative_to(dest))
 with zipfile.ZipFile(archive)as z:
  assert z.testzip()is None and all(z.read(f)==(dest/f).read_bytes() for f in z.namelist())
  assert sum(f.endswith('.png') for f in z.namelist())==30
  print(len(z.namelist()),'verified files',archive.stat().st_size,'bytes')
 archive.replace(dest/'First crossing.zip')
print('Kit prepared',size,'MB build')
