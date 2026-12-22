"""Explain measured desktop changes by comparing the frustum census. No timing is inferred from a triangle count."""
from pathlib import Path
import ast,csv,collections,gzip,statistics as st,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
p=o/'LoftAcross'
e=t/'Evidence'
out=e/'Loft/Across'
out.mkdir(parents=True,exist_ok=True)
def records(path):
 with path.open(encoding='utf-8-sig') as f:yield from csv.DictReader(f,delimiter='\t')
def write(name,rows):
 with (out/(name+'.tsv')).open('w',newline='',encoding='utf8') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(x in msg for x in ['restored = True','same = True','isDirty = False','Count = 1370']),msg
shutil.copyfile(p.with_suffix('.txt'),out/'Result.txt')
with (out/'Limits.tsv.gz').open('wb') as f:f.write(gzip.compress((p/'Limits.tsv').read_bytes(),compresslevel=6,mtime=0))
areas={r['View']:r for r in records(e/'FarSide/FarSideDAreas.tsv')}
runs=ast.literal_eval((t/'lamplight_stalls.py').read_text().split('runs=')[1].splitlines()[0])
runs=runs[:runs.index('FarSide')+1]
assert all((e/a/'Change.tsv').is_file() for a in runs[-5:])
table={a:{r['View']:r for r in records(e/a/'Change.tsv')} for a in runs[-5:]}
assert len(areas)==124 and all(set(v)==set(areas) for v in table.values())
totals=collections.defaultdict(collections.Counter)
weights=collections.defaultdict(collections.Counter)
items=collections.defaultdict(collections.Counter)
for r in records(p/'Limits.tsv'):
 key=(r['site'],r['reverse'])
 f=int(r['faces'])
 totals[key].update(renderers=1,faces=f,opaque=f if int(r['queue'])<=2500 else 0,district=f if r['district']=='True' else 0)
 weights[key][r['shader']]+=f
 items[key][r['district_id']]+=f
assert set(totals)=={(s,n) for s in areas for n in '01'}
assert all(r["renderers"]>0 and r["faces"]>0 for r in totals.values())
header=['site','reverse','v6_ms','current_ms','delta','last5_median','renderers','faces','opaque','district','dominant_shader','shader_faces']
data=[header]
for site in areas:
 for j in '01':
  k=(site,j)
  cur=table['FarSide'][site]
  data.append([site,j,cur['v6'],cur['current'],cur['difference_ms'],st.median(float(table[n][site]['current']) for n in runs[-5:]),*[totals[k][x] for x in header[6:10]],*weights[k].most_common(1)[0]])
write('Route',data)
for name,matrix in [('Shaders',weights),('Districts',items)]:
 keys=sorted(set().union(*(set(v) for v in matrix.values())))
 write(name,[['site','reverse',*keys],*[[*k,*[row[x] for x in keys]] for k,row in matrix.items()]])
for s in ['Pier','Right','Bank','Ivory','ReverseHomes','West','Sound','Orchard']:
 k=s,'0'
 print(s,totals[k]['faces'],weights[k].most_common(4),items[k].most_common(5))

