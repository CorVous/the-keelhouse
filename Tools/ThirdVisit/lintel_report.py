"""Audit paired switches at each model's own cut, in isolation and inside the ship."""
from pathlib import Path
import csv,shutil,collections,sys
from mirror_report import metrics
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Lintel'
def read(f):
 return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(f,rows):
 with f.open('w',newline='',encoding='utf8') as out:csv.writer(out,delimiter='\t',lineterminator='\n').writerows(rows)
def load(tag,files,frames=None):
 f=t/'Output'/('ArchEdges' if tag=='PriorEdges' else 'Lintel'+tag)
 msg=f.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(s in msg for s in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 if frames:assert f'built = {frames},' in msg
 a=list(csv.DictReader((f/'Audit.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 singles={r['group'] for r in a if metrics(r)['unbatched']}
 print('unbatched',tag,singles)
 original={'Long view 1220','Long view 1221'}
 assert original<=singles and all(r['material']=='The Exchange' and r['faces']==r['shown_faces'] and r['material_match']=='True' for r in a if r['group'] in singles-original)
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 p=e/tag
 p.mkdir(exist_ok=True,parents=True)
 roster=read(f/'Roster.tsv')
 baseline=read(t.parent/'Tenth'/'JoinedList.tsv')
 assert {r[0] for r in roster if r[2]=='False' and r[1]!='The Exchange'}=={'953960914','1032070106'}
 assert {r[3] for r in roster if r[2]=='False'}==singles
 assert sorted((r[0],r[1],r[3]) for r in roster)==sorted((r[0],r[1],r[3]) for r in baseline)
 for item in ['Audit','Roster',*files]:shutil.copyfile(f/(item+'.tsv'),p/(item+'.tsv'))
 shutil.copyfile(f.with_suffix('.txt'),p/'Run.txt')
 return p
def masks(tag):
 p=load(tag,['Selection','Mask','Models','Visible','Districts'],None)
 data={tuple(map(int,r[:3])):r[3:] for r in read(p/'Mask.tsv')}
 vis={tuple(map(int,r[:3])):r[3:] for r in read(p/'Visible.tsv')}
 groups={}
 for r in read(p/'Models.tsv'):
  groups.setdefault(int(r[0]),[]).append((int(r[1]),r[2],r[3],int(r[5]),float(r[-1])))
 expected={(idx,k,d) for idx,models in groups.items() for k,name,mesh,tris,dist in models if dist!=float('inf') for d in range(10)}
 assert len(groups)==46 and set(data)==expected
 assert set(vis)=={j for j in expected if j[2] in (0,2,3,5,6,7,9)}
 assert f'built = {2*(len(data)+len(vis))},' in (p/'Run.txt').read_text()
 print(tag,'tested',len(data),len(vis))
 return data,groups,vis
if __name__=='__main__':
 a,g,v=masks('Old')
 b,h,w=masks('New')
 assert a.keys()==b.keys() and v.keys()==w.keys() and g.keys()==h.keys()
 touched={i for i in g if g[i]!=h[i]}
 assert touched=={2363,2364,2745,2751}
 for i in g:
  assert [(k,n,d) for k,n,m,t0,d in g[i]]==[(k,n,d) for k,n,m,t0,d in h[i]]
 for file in ('Models','Districts'):
  x,y=[read(e/tag/(file+'.tsv')) for tag in ['Old','New']]
  if file=='Models':
   assert [r[:9] for r in x if r[1]=='0']==[r[:9] for r in y if r[1]=='0']
  else:assert [r[:5] for r in x]==[r[:5] for r in y]
 sets=[{r[0]:r for r in read(e/tag/'Roster.tsv')} for tag in ['Old','New']]
 save(e/'Batch.tsv',[['id','material','name','prior','new']]+[[i,r[1],r[3],*[m[i][2] for m in sets]] for i,r in sets[0].items() if any(m[i][2]=='False' for m in sets)])
 rows=[['id','level','angle','set','distance','mask_old','mask_new','pixels_old','pixels_new','delta','prior_active','new_active']]
 for j in sorted(a):
  i,k,d=j
  group='control' if i not in touched else 'unseen' if d in (3,5,6,7) else 'pilot' if d in (0,2) and i in (2363,2745) else 'replay'
  assert a[j][:3]==b[j][:3]
  x,y=[sum(map(int,z[j][-2:])) for z in (a,b)]
  if group=='control':assert x==y,(j,x,y)
  row=[*j,group,a[j][2],x,y]
  if j in v:
   p,q=int(v[j][1]),int(w[j][1])
   row.extend([p,q,q-p,v[j][0],w[j][0]])
  else:row.extend(['']*5)
  rows.append(row)
 save(e/'All.tsv',rows)
 count=[['group','level','triangles_before','triangles_after','vertices_before','vertices_after','triangle_delta','vertex_delta']]
 for i in sorted(touched):
  for level in sorted(set(x[0] for x in g[i])):
   values=[sum(int(r[k]) for r in read(e/tag/'Models.tsv') if int(r[0])==i and int(r[1])==level) for k in [5,4] for tag in ['Old','New']]
   count.append([i,level,*values,values[1]-values[0],values[3]-values[2]])
 save(e/'Cost.tsv',count)
 print('Sum of group deltas across all local tiers',*[sum(r[k] for r in count[1:]) for k in (-2,-1)])
 stats=[['group','mask_pairs','mask_before','mask_after','scene_pairs','before','after','flags_before','flags_after','worse','max_before','max_after']]
 for cat in ['all','pilot','unseen','replay','control','first','later',*sorted(touched)]:
  sample=[r for r in rows[1:] if cat=='all' or r[3]==cat or r[0]==cat or (r[0] in touched and cat==('first' if r[1]==0 else 'later'))]
  full=[r for r in sample if r[7]!='']
  x,y=[[r[k] for r in full] for k in (7,8)]
  stats.append([cat,len(sample),sum(r[5] for r in sample),sum(r[6] for r in sample),len(full),sum(x),sum(y),sum(u>120 for u in x),sum(u>120 for u in y),sum(r[9]>0 for r in full),max(x),max(y)])
  print(*stats[-1])
 save(e/'Summary.tsv',stats)
 ranked=sorted((r for r in rows[1:] if r[7]!='' and r[9]>0),key=lambda r:-r[9])
 save(e/'Increases.tsv',[rows[0],*ranked])
 print('Biggest increases',ranked[:2])
 for i,k,d in [(2363,0,2),(2745,0,2),(2364,0,2),(2751,0,9),*[(i,0,5) for i in sorted(touched)],*[r[:3] for r in ranked[:2]]]:
  for tag in ['Old','New']:
   for suffix in 'ab':
    name=f'G{i}L{k}D{d}{suffix}.jpg'
    shutil.copyfile(t/'Output'/('Lintel'+tag)/name,e/tag/name)

