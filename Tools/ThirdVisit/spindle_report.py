"""Audit paired switches at each model's own cut, in isolation and inside the ship."""
from pathlib import Path
import csv,shutil,collections,sys
from mirror_report import metrics
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Clothwork'
def read(f):
 return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(f,rows):
 with f.open('w',newline='',encoding='utf8') as out:csv.writer(out,delimiter='\t',lineterminator='\n').writerows(rows)
def load(tag,files,frames=None):
 f=t/'Output'/('LoomEdgesNew' if tag=='PriorEdges' else 'SpindleOld' if tag=='Old' else 'Spindle'+tag[5:] if tag.startswith('Trial') else 'Arch'+tag)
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
 assert len(groups)==74 and set(data)==expected
 assert set(vis)=={j for j in expected if j[2] in (0,2,3,5,7,9)}
 assert f'built = {2*(len(data)+len(vis))},' in (p/'Run.txt').read_text()
 print(tag,'tested',len(data),len(vis))
 return data,groups,vis
pilot={2744,2745}
if __name__=='__main__':
 a,g,v=masks('Old')
 if 'old' in sys.argv:
  for i in sorted(pilot):
   print(i,g[i][0][1],[(k,d,int(v[i,k,d][1]),sum(map(int,a[i,k,d][-2:]))) for k in range(1+g[i][-1][0]) for d in (0,2) if (i,k,d) in v])
  sys.exit()
 b,h,w=masks('New')
 assert set(b)==set(a) and g.keys()==h.keys() and set(w)==set(v)
 trial=load('TrialNew',['Visible','Models','Mask','Selection'],4704)
 for run,count,items in [('TrialEdges',720,['Districts','Changes']),('TrialWalk',3942,['Moves'])]:
  load(run,items,count)
 allsets=[read(e/dir/'Roster.tsv') for dir in ('Old','TrialNew','New')]
 byname=[{r[0]:r for r in roster} for roster in allsets]
 assert all(len(rows)==1370 for rows in byname)
 for z in byname[1:]:assert z.keys()==byname[0].keys()
 save(e/'Batch.tsv',[['id','material','name','prior','trial','chosen']]+[[r[0],r[1],r[3],*[m[r[0]][2] for m in byname]] for r in allsets[0] if any(m[r[0]][2]=='False' for m in byname)])
 # The first diagnostic printed the old five-column caption above seven cut lengths.
 # Values are from 1.2, 2, 3, 4, 6, 8, 12 metres in both arm scripts.
 rows=read(e/'Old'/'Selection.tsv')
 assert {len(r) for r in rows[1:]}=={15}
 rows[0]=read(e/'New'/'Selection.tsv')[0]
 save(e/'Old'/'Selection.tsv',rows)
 retired=sorted(v.keys()-w.keys())
 assert all(k==g[i][-1][0] and h[i][-1][-1]==float('inf') for i,k,d in retired)
 save(e/'Retired.tsv',[['id','level','direction','previous_visible','previous_mask']]+[[*j,v[j][1],sum(map(int,a[j][-2:]))] for j in retired])
 print('Retired cutoffs',len(retired)//4,'previously',sum(int(v[j][1]) for j in retired),'pixels. Paired statistics exclude them.')
 sums=collections.defaultdict(list)
 result=[['family','group','sample','angle','step','direction','distance_before','distance_after','shape_before','shape_after','active_before','active_after','visible_before','visible_after','visible_delta']]
 kinds=collections.Counter()
 for i,li in g.items():
  n=li[0][1]
  key='roof' if n.startswith('Hearth Roof') else 'stall' if n.startswith('Hearth Stall') else 'interior' if n.startswith('Hearth ') else 'rail' if n.startswith('Wash Needle') else 'molt' if any('Molt ' in r[1] for r in li if r[0]==0) else 'lace'
  kinds[key]+=1
  assert [(x[0],x[1]) for x in li]==[(x[0],x[1]) for x in h[i]]
  for x,y in zip(li,h[i]):assert x[4]==y[4] or (i==2748 and abs(x[4]-y[4])<1.68)
  assert [x[:4] for x in li if x[0]==0]==[x[:4] for x in h[i] if x[0]==0]
  for k in range(1+li[-1][0]):
   cut='cull' if k==li[-1][0] else 'first' if k==0 else 'second' if k==1 else 'third'
   for d in range(10):
    j=(i,k,d)
    if j not in b:continue
    assert a[j][:2]==b[j][:2] and (a[j][2]==b[j][2] or i==2748)
    aa,bb=[sum(map(int,src[j][-2:])) for src in (a,b)]
    sample='pilot' if i in pilot else 'other'
    angle='high' if d>=6 else 'level'
    row=[key,i,sample,angle,cut,d,a[j][2],b[j][2],aa,bb]
    if j in v:
     u,z=[int(src[j][1]) for src in (v,w)]
     row.extend([v[j][0],w[j][0],u,z,z-u])
    else:row.extend(['']*5)
    result.append(row)
    for who in ('all',key,sample,angle,'fresh' if d not in (0,2) else 'repeat','nonpilot_fresh' if d not in (0,2) and i not in pilot else 'complement'):
     for part in ('all',cut):
      sums['mask',who,part].append((aa,bb))
      if j in v:sums['scene',who,part].append((u,z))
 assert kinds['roof']==10 and kinds['stall']==8 and kinds['interior']==20 and kinds['rail']==2 and len(result)==len(b)+1,kinds
 save(e/'Pairs.tsv',result)
 ranking=sorted([r for r in result[1:] if r[-1]!=''],key=lambda r:-r[-1])
 save(e/'Regressions.tsv',[result[0]]+[r for r in ranking if r[-1]>0])
 print('worst scene rises',[(r[1],r[4],r[5],*r[-3:]) for r in ranking[:6]])
 summary=[['test','sample','step','n','before','after','better','same','worse','flags_before','flags_after','worst_before','worst_after']]
 for (test,who,part),pairs in sorted(sums.items()):
  u,z=zip(*pairs)
  row=[test,who,part,len(pairs),sum(u),sum(z),sum(y<x for x,y in pairs),sum(y==x for x,y in pairs),sum(y>x for x,y in pairs),sum(x>120 for x in u),sum(x>120 for x in z),max(u),max(z)]
  if who=='all' or test=='scene' and part=='all':print(*row)
  summary.append(row)
 save(e/'Summary.tsv',summary)
 old,new=[read(e/k/'Models.tsv') for k in ('Old','New')]
 assert [r[:-1] for r in old if r[1]=='0']==[r[:-1] for r in new if r[1]=='0']
 coverage=[['id','name','before_faces','after_faces','new_middle_faces','before','after','worse','flags_before','flags_after']]
 for i in sorted(g):
  prev,higher=g[i],h[i]
  last=higher[-1][0]
  middle=sum(r[3] for r in higher if r[0]==last-1)
  hits=[r for r in ranking if r[1]==i]
  if last>=2 and any(r[1].startswith(('Wash Lace ','Wash Molt ')) for r in higher if r[0]==0):
   assert higher[-1][3]==sum(r[3] for r in prev if r[0]==last-1),(i,higher[-1],middle)
   assert higher[-1][2].endswith(' court')
   if not any(r[1].startswith('Wash Lace sailcloth ') for r in higher):
    assert all(r[-2]<=20 for r in hits if r[4]==('second' if last==2 else 'third')),(i,hits)
   else:
    for r in higher:
     if r[1].startswith('Wash Lace sailcloth '):assert (1,'Across - '+r[1],r[2],r[3]) in [x[:4] for x in higher]
  coverage.append([i,higher[0][1],prev[-1][3],higher[-1][3],middle,sum(r[-3] for r in hits),sum(r[-2] for r in hits),sum(r[-1]>0 for r in hits),sum(r[-3]>120 for r in hits),sum(r[-2]>120 for r in hits)])
 save(e/'Family.tsv',coverage)
 print('Worse groups',[(r[0],r[5],r[6]) for r in coverage[1:] if r[5]<r[6]])
 print('Max after',sorted(ranking,key=lambda r:-r[-2])[:2])
 for tag in ('Old','New'):
  for key in ('G2744L1D2','G2745L0D2','G2745L1D2','G2751L1D9','G2749L1D3','G3205L2D9'):
   for side in 'ab':
    name=key+side+'.jpg'
    shutil.copyfile(t/'Output'/('SpindleOld' if tag=='Old' else 'ArchNew')/name,e/tag/name)

 # Any vertices on the retained frames must use the original near mesh.
 assert sum(1 for r in new if r[2].startswith('Across - Wash Lace sailcloth '))==6
 trialScores={tuple(map(int,r[:3])):int(r[4]) for r in read(trial/'Visible.tsv')}
 assert trialScores.keys()==v.keys()
 keys=sorted(v)
 overview=[['view','pairs','prior','trial','chosen','flags_prior','flags_trial','flags_chosen','worse_prior','worse_trial']]
 for label,subset in [('fixed',[k for k in keys if k[0]!=2748]),('all',keys),('development',[k for k in keys if k[0] in pilot and k[2] in (0,2)]),('reserved',[k for k in keys if k[2] not in (0,2)]),('reserved_outside_pilot',[k for k in keys if k[2] not in (0,2) and k[0] not in pilot]),('cloth',[k for k in keys if k[0] in (2744,2745,2751)]),('cloth_first',[k for k in keys if k[0] in (2744,2745,2751) and k[1]==0]),('cloth_second',[k for k in keys if k[0] in (2744,2745,2751) and k[1]==1])]:
  xv,yv,zv=zip(*[(int(v[k][1]),trialScores[k],int(w[k][1])) for k in subset])
  overview.append([label,len(subset),*(sum(m) for m in (xv,yv,zv)),*(sum(r>120 for r in m) for m in (xv,yv,zv)),sum(c>a for a,c in zip(xv,zv)),sum(c>b for b,c in zip(yv,zv))])
  print(*overview[-1])
 save(e/'Tradeoffs.tsv',overview)

