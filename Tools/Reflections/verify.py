from pathlib import Path
import csv,math,json,shutil,struct,re
base=Path(__file__).resolve().parent
out=base/'Output'
def verify():
 s=json.loads((out/'Scene.json').read_text(encoding='utf-8-sig'))
 assert s['gpu']=='Direct3D11' and s['resolve'] and s['blur'] and s['enabled'] and not s['VRChatMirror']
 assert sum(x['count'] for x in s['lampGroups'])==72
 assert all(not (x['Key']['Shadows'] or x['Key']['AutoUpdateShadowMap'] or x['Key']['texture']) for x in s['lampGroups'])
 views=[k.split('\t')[0]for k in (base/'Views.tsv').read_text().splitlines()]
 assert len(views)==5
 rows=list(csv.DictReader((out/'Delta.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
 stats={row['view']:row for row in rows}
 assert len(stats)==len(rows)==15
 positions={}
 def xyz(x):return list(map(float,x.strip('()').split(',')))
 for line in (out/'Views.tsv').read_text(encoding='utf-8-sig').splitlines():
  k,det,grid,eye,mirror=line.split('\t')
  assert k not in positions and math.dist(xyz(grid),xyz(eye))<.002 and float(mirror)==0
  assert abs(float(det)-(1 if '-Reflect-'in k else -1))<.0001
  positions[k]=xyz(eye)
  img=out/(k+'.png')
  with img.open('rb') as fp:h=fp.read(24)
  assert h.startswith(b'\x89PNG') and struct.unpack('>II',h[16:])==(1200,900)
 assert len(positions)==30
 result=[]
 for v in views:
  keys=[v+'-'+x for x in ('Left','Right','Reflect')]
  assert abs(math.dist(positions[keys[0]+'-Off'],positions[keys[1]+'-Off'])-.064)<.0016
  for k in keys:
   assert positions[k+'-On']==positions[k+'-Off']
   assert int(stats[k]['magenta_px'])==0 and int(stats[k]['black_px'])<100
  l,r,m=[float(stats[k]['mean_abs_rgb'])for k in keys]
  assert min(l,r)>.1 and abs(l-r)<.01 and m<.001
  assert int(stats[keys[2]]['change_over_3_px'])==0
  result.append([v,l,r,m])
 return result
def write_gallery(dest):
 result=verify()
 dest.mkdir(parents=True,exist_ok=True)
 for item in [*out.glob('*-On.png'),*out.glob('*-Off.png'),out/'Delta.tsv',out/'Scene.json',out/'Views.tsv',base/'Notes.md']:
  shutil.copyfile(item,dest/item.name)
 (dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf8').replace('@data@',json.dumps(result)),encoding='utf8')
if __name__=='__main__':print(verify())
