"""Compare saved KeelAspect crossings, the two withheld lines and the loft repair."""
from pathlib import Path
import csv,collections,shutil,sys
t=Path(__file__).resolve().parent
o=t/'Output'
dest=t/'Evidence'/'Shoal'
def read(stage,k):return list(csv.reader((o/('Shoal'+stage)/(k+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def output(key,table):
 dest.mkdir(exist_ok=True,parents=True)
 with (dest/(key+'.tsv')).open('w',newline='',encoding='utf-8') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
def stats():
 for old,new in [('Walk','Saved'),('Return','SavedReturn')]:
  a,b=read(old,'Pool'),read(new,'Pool')
  assert len(a)==len(b)==4124
  diffs={i for i,s in enumerate(a) if s!=b[i]}
  changed=read(new,'Changed')
  assert len(changed)==70 and {int(x[0]) for x in changed}==diffs
  assert len([x for x in changed if x[2].startswith('Cabin ')])==32
  assert len([x for x in changed if x[2].endswith(' canopy')])==20
  for idx,name,first,center,orig,now,tri in changed:
   j=int(idx)
   assert a[j][:4]==b[j][:4] and a[j][4]==orig and b[j][4]==now
   before,after=[list(map(float,r.split())) for r in (orig,now)]
   assert after[-1]==before[-1] and all(y>=x-.0001 for x,y in zip(before,after))
   assert all(x<y for x,y in zip(after,after[1:]))
   if first=='Open tide':assert tri=='26432 4416'
  for subset in ['Foot','Eyes']:
   assert read(old,subset)==read(new,subset) and len(read(new,subset))==434
  one,two=read(old,'Moves'),read(new,'Moves')
  assert len(one)==len(two)==425 and all(p[0]==q[0] and int(p[2])==int(q[2])==0 for p,q in zip(one,two))
  paired=[[p[0],int(p[1]),int(q[1]),int(q[1])-int(p[1])] for p,q in zip(one,two)]
  output(old+'Diff',[['step','prior','saved','delta']]+paired)
  for items in (one,two):
   print(old,'total',sum(int(x[1]) for x in items),'peak',max((int(x[1]),x[0]) for x in items),'large',sum(int(x[1])>120 for x in items))
  print('Worse by >120',sum(r[-1]>120 for r in paired),sorted(paired,key=lambda r:-r[-1])[:4])
  output(old+'Swaps',[['step','index','from','to','contribution','members']]+[r+[b[int(r[1])][2]] for r in read(new,'Cuts') if r[1].isdigit() and int(r[1]) in diffs])
def tables():
 old,trial,saved=[read('Table'+n,'Shots') for n in ['Prior','Trial','Saved']]
 assert len(saved)==len(old)==753
 for key in ['Shots','Swaps','Triangles']:
  assert read('TableApply',key)==read('TableTrial',key)==read('TableSaved',key)
 a,b=[read('Table'+n,'Triangles')[0][0].split(',') for n in ['Prior','Saved']]
 drop=set(map(int,(t/'ShoalPlan.tsv').read_text(encoding='utf-8-sig').strip().split('\t')[3].split(',')))
 assert len(a)==1380 and len(b)==906 and b==[v for i,v in enumerate(a) if i//3 not in drop]
 assert all(i[:6]==j[:6] and int(i[7])>=int(j[7]) and i[9]==j[9]=='0' for i,j in zip(old,saved))
 assert all(i==j for i,j in zip(old,saved) if not i[0].startswith('Lace5'))
 print('Table complete')
def mask():
 a=read('SavedMask','Pairs')
 b=read('SavedMask','Changed')
 assert b==read('SavedReturn','Changed')==read('Saved','Changed')
 target=[j for j in b if j[2].startswith("Cabin ") or j[2].endswith(" canopy") or j[2]=="Open tide"]
 expected={(j[0],j[2],str(k),str(d),str(mode)) for j in target for k in range(len(j[5].split())-1) for d in range(3) for mode in (4,5)}
 assert {tuple(j[:5]) for j in a}==expected and len(a)==len(expected)
 assert all(min(int(j[7]),int(j[8]))>0 for j in a)
 by=collections.defaultdict(list)
 for idx,label,level,angle,mode,dist,fov,f,g,lost,extra,diff in a:
  by[(idx,label,level,angle)].append((int(mode),int(f),int(g),int(lost)+int(extra)))
 pairs=[]
 for (idx,label,level,angle),values in by.items():
  u,v=sorted(values)
  assert u[0]==4 and v[0]==5
  pairs.append([idx,label,level,angle,u[1],v[1],u[-1],v[-1],v[-1]-u[-1],round(u[-1]/u[1],4),round(v[-1]/v[1],4)])
 output('Profiles',[['index','group','level','angle','prior_near','saved_near','prior_xor','saved_xor','delta','prior_fraction','saved_fraction']]+pairs)
 for name,fn in [('Car',lambda x:x.startswith('Cabin ')),('Canopy',lambda x:x.endswith(' canopy')),('Bath',lambda x:x=='Open tide')]:
  q=[r for r in pairs if fn(r[1])]
  print(name,len(q),sum(r[6] for r in q),sum(r[7] for r in q),'worse',sum(r[8]>0 for r in q),'worst',max(q,key=lambda r:r[8]),'worst ratio',max(r[-1] for r in q))

def archive():
 focus='Stair26 Stair6 Road40 Road29 Road9 Shore55 Crane18 Cloth71 Cloth49 Quay10 Cloth22 Cloth58 Cloth66 Shore61 Stair12 Upper17 Shore60 Cloth56 Shore1 Road66'.split()
 for key in ('Probe Stock Loom Walk Trial Return Fit ReturnFit Saved SavedReturn SavedMask Rope TablePrior TableTrial TableApply TableSaved').split():
  src=o/('Shoal'+key)
  out=dest/key
  out.mkdir(exist_ok=True,parents=True)
  for p in src.iterdir():
   if p.name=='Pairs.tsv' and key=='SavedReturn':continue
   if p.suffix=='.tsv' or p.suffix=='.jpg' and (
     key in ['Walk','Return','Saved','SavedReturn'] and any(p.stem in [name+'Auto',name+'Prior'] for name in focus)
     or key=='SavedMask' and p.stem.startswith('Pair')
     or key=='Loom' and p.stem in ['Rig0V0','Rig1V0','Rig2V0']):
    shutil.copyfile(p,out/p.name)
  if src.with_suffix('.txt').exists():shutil.copyfile(src.with_suffix('.txt'),out/'Result.txt')
def gallery():
 keys=['A013624','B013736','C014929','D015334','E015944','E015944Roof','F021237','F021237East','G023336','H023956','I031733']
 names=['Canal rail at Cloth','Lace Exchange counter','Grease Cup threshold','Upper ramp end','Lark steps','Lark ceiling','Long Splice west','Long Splice east','Reef drain','Draft wheel','Loft rigging']
 checks=['JointBay/Check','Bolt/Check','JointBay/Check','HeelStop/Check','LarkLive','LarkLive','Selvedge/Check','Selvedge/Check','Gutter/Check','Tackle/Check','Shoal/TableSaved']
 a=read('Cues','Report')
 assert len(a)==66 and {(q[0],q[8]) for q in a}=={(k+d,s) for k in keys for d in 'NF' for s in ('-1','0','1')}
 assert not any(int(q[-1]) for q in a)
 out=dest/'Cues'
 out.mkdir(exist_ok=True,parents=True)
 src=o/'ShoalCues'
 for k in ('Report.tsv','Pool.tsv'):
  shutil.copyfile(src/k,out/k)
 lines=['# Nine surface reports','', 'These are local Unity views at the saved build settings. The nearest landmarks identify areas. The exact spot that flickered in the recording remains uncertain. The two Splice entrances and both parts of Lark have separate comparisons.','', 'Each view has a centre and two parallel cameras offset by 32 mm. See the [camera positions and repeat counts](Report.tsv). The offsets give different viewing angles. They do not reproduce headset rendering.','', '| VOD | Site and tests | Close | Wider view |','|---|---|---|---|']
 for key,title,detail in zip(keys,names,checks):
  h,m,s=key[1:3],key[3:5],key[5:7]
  cells=[f'[{h}:{m}:{s}](https://www.twitch.tv/videos/2962663559?t={int(h)}h{int(m)}m{int(s)}s)',f'[{title}](../../{detail}/)']
  for d in 'NF':
   name=key+d
   for tail in ('','L','R'):
    f=src/(name+tail+'.jpg')
    assert f.stat().st_size>8000
    shutil.copyfile(f,out/f.name)
   cells.append(f'[Centre]({name}.jpg) · [Left]({name}L.jpg) · [Right]({name}R.jpg)')
  lines.append('| '+' | '.join(cells)+' |')
 (out/'README.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
if __name__=='__main__':
 tables();stats();mask();archive();gallery()

