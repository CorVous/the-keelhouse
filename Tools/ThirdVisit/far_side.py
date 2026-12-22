"""Check actual visible loss at the final distance, with the rest of the world rendering."""
from pathlib import Path
import csv,sys,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence/FarSide'
src=(o/'SwellProof.cs.txt').read_text(encoding='utf-8-sig')
def write(tag,fit,angles):
 s=src.replace('SwellProof','FarSide'+tag)
 a=s.index('  bool focus72=')
 b=s.index('   cam.fieldOfView=fov68;',a)
 s=s[:a]+'''  int k=lev68.Length-1;
  if(lev68[k].screenRelativeTransitionHeight<=0)continue;
  bool fit=new[]{244,2269,2703}.Contains(id68);
  if(FIT)continue;
  for(int dir=START;dir<END;dir++){
   var bias68=new[]{2f,1f,1f,2f,1f,1f,1f,1f,1f,2f}[dir];float fov68=new[]{86f,108f,112f,91f,110f,112f,84f,100f,105f,88f}[dir];
   float dist=sizes[id68]/lev68[k].screenRelativeTransitionHeight*bias68/(2*Mathf.Tan(fov68*Mathf.Deg2Rad*.5f));
   float y73=new[]{3f,11f,5f,17f,7f,13f,3f,4f,6f,21f}[dir]-center68.y;
   y73=Mathf.Clamp(y73,-dist*.8f,dist*.8f);
   var eye68=center68+Vector3.up*y73+Quaternion.Euler(0,new[]{25f,235f,128f,301f,223f,58f,165f,336f,92f,187f}[dir],0)*Vector3.forward*Mathf.Sqrt(dist*dist-y73*y73);
'''.replace('FIT',fit).replace('START',str(angles[0])).replace('END',str(angles[1]))+s[b:]
 s=s.replace('var b=Get68(k+1);var c=Get68(-1);','var b=Get68(-1);var c=Get68(k);')
 s=s.replace('if(diff68>120||(k==1&&focus72&&(dir==1||dir>=4))||(dir==0&&new[]{244,1087,2266,2629,2713}.Contains(id68)))','if(diff68>=5||fit||dir==2)')
 s=s.replace(r'visible_near\tvisible_far',r'reset\tremoved')
 (o/('FarSide'+tag+'.cs.txt')).write_text(s,encoding='utf8')
write('Sample','!fit',(0,6))
write('Panel','false',(0,10))

def records(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def analyze(tag,expected):
 p=o/('FarSide'+tag)
 y=e/tag
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 y.mkdir(parents=True,exist_ok=True)
 shutil.copyfile(p.with_suffix('.txt'),e/(tag+'.txt'))
 shutil.copyfile(p/'Color.tsv',y/'Color.tsv')
 data=records(p/'Color.tsv')
 assert len(data)==len({(r['group'],r['dir']) for r in data})==expected
 assert all(int(r['reset'])==0 and r['removed']==r['difference'] for r in data)
 names={r['id']:r['name'] for r in records(t/'Evidence/Stern/Stock/Family.tsv')}
 out=[['family','sample','pairs','under5','above120','worst','group','direction','meters']]
 for family,match in [('cabins','Cabin '),('meridians','meridian'),('charts',' chart')]:
  for sample in (['pilot'] if tag=='Sample' else ['pilot','reserve','fresh','all']):
   rows=[r for r in data if match in names[r['group']] and (sample=='all' or sample==('fresh' if int(r['dir'])>=6 else 'pilot' if r['group'] in ['244','2269','2703'] else 'reserve'))]
   worst=max(rows,key=lambda r:int(r['difference']))
   out.append([family,sample,len(rows),sum(int(r['difference'])<5 for r in rows),sum(int(r['difference'])>120 for r in rows),worst['difference'],worst['group'],worst['dir'],worst['meters']])
   print(*out[-1])
   for r in rows:
    if r is worst or int(r['difference'])>120:
     for letter in 'ab':
      key=r['group']+'L'+r['step']+'D'+r['dir']+letter+'.jpg'
      if (p/key).exists():shutil.copyfile(p/key,y/key)
 with (y/'Summary.tsv').open('w',newline='') as f: csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
if 'sample' in sys.argv:analyze('Sample',18)
if 'panel' in sys.argv:analyze('Panel',450)

def chart(tag,rows,include,limit):
 s=(o/'FarSidePanel.cs.txt').read_text().replace('FarSidePanel','FarSide'+tag)
 s=s.replace('if(false)continue;',include+'''
  foreach(float range in new float[]{'''+rows+'''})''').replace('dir<10;','dir<'+str(limit)+';')
 for orig,extra in [('1f,1f,1f,2f','1f,1f,1f,1f,1f,1f,1f,1f'),('84f,100f,105f,88f','97f,112f,111f,112f,98f,108f,109f,104f'),('165f,336f,92f,187f','1f,44f,76f,144f,200f,262f,296f,351f')]:
  assert orig+'}[dir]' in s
  s=s.replace(orig+'}[dir]',orig+','+extra+'}[dir]')
 s=s.replace('float y73=new[]{','float y73=dir>=10?new[]{-7f,-2f,4f,-14f,-5f,1f,-22f,6f}[dir-10]:new[]{')
 if rows!='0f':
  s=s.replace('sizes[id68]/lev68[k].screenRelativeTransitionHeight*bias68','range*bias68')
 s=s.replace('id68,k,dir,fov68','id68,range,dir,fov68').replace(r'group\tstep\t',r'group\trange\t').replace('id68+"L"+k','id68+"L"+range')
 s=s.replace('if(diff68>=5||fit||dir==2)','if(diff68>=50||dir==5||dir==13)')
 (o/('FarSide'+tag+'.cs.txt')).write_text(s,encoding='utf8')
chart('Ladder','390f,510f,630f,750f,870f,990f','if(id68!=2713)continue;',14)

def counts(tag):
 p=o/('FarSide'+tag)
 rows=records(p/'Color.tsv')
 assert all(int(r['reset'])==0 and r['removed']==r['difference'] for r in rows)
 y=e/tag
 y.mkdir(exist_ok=True,parents=True)
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 shutil.copyfile(p.with_suffix('.txt'),e/(tag+'.txt'))
 shutil.copyfile(p/'Color.tsv',y/'Color.tsv')
 out=[['group','range','count','weak','flags','max','sum','direction']]
 for g,reach in sorted({(r['group'],r['range']) for r in rows}):
  sel=[r for r in rows if r['group']==g and r['range']==reach]
  peak=max(sel,key=lambda r:int(r['difference']))
  v=[int(r['difference']) for r in sel]
  out.append([g,reach,len(sel),sum(x<5 for x in v),sum(x>120 for x in v),max(v),sum(v),peak['dir']])
  print(*out[-1])
  for r in sel:
   if r is peak or int(r['difference'])>120 or (g=='2713' and r['dir']=='5'):
    for side in 'ab':
     key=g+'L'+reach+'D'+r['dir']+side+'.jpg'
     if (p/key).exists():shutil.copyfile(p/key,y/key)
 with (y/'Summary.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
if 'ladder' in sys.argv:counts("Ladder")

chart('Final','0f','if(!item.Contains(" chart"))continue; if(Math.Abs(sizes[id68]/lev68[k].screenRelativeTransitionHeight-630f)>.001f)throw new Exception("Range mismatch");',18)
target=o/'FarSideFinal.cs.txt'
target.write_text(target.read_text().replace('foreach(float range in new float[]{0f})','float range=630f;'),encoding='utf8')
(o/'FarSideWalk.cs.txt').write_text((o/'SwellWalk.cs.txt').read_text().replace('SwellWalk','FarSideWalk'),encoding='utf8')
if 'final' in sys.argv:
 counts('Final')
 rows=records(e/'Final/Color.tsv')
 assert len(rows)==len({(r['group'],r['dir']) for r in rows})==162
 earlier=records(e/'Panel/Color.tsv')
 old={(r['group'],r['dir']):int(r['difference']) for r in earlier}
 for lo,hi in [(0,10),(10,14),(14,18)]:
  sub=[r for r in rows if lo<=int(r['dir'])<hi]
  v=[int(r['difference']) for r in sub]
  print('Directions',lo,hi-1,'n',len(v),'weak',sum(x<5 for x in v),'flags',sum(x>120 for x in v),'worst',max(v))
  if hi==10:
   delta=[int(r['difference'])-old[r['group'],r['dir']] for r in sub]
   print('increases',sum(x>0 for x in delta),max(delta))
if 'walk' in sys.argv:
 from offing_load import read,save
 from mirror_report import metrics
 p=o/'FarSideWalk'
 y=e/'Walk'
 y.mkdir(exist_ok=True)
 msg=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(k in msg for k in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 shutil.copyfile(p.with_suffix('.txt'),e/'Walk.txt')
 for f in 'Audit Cuts Eyes Models Moves Mask Pool Roster'.split():
  shutil.copyfile(p/(f+'.tsv'),y/(f+'.tsv'))
 prior=e.parent/'Swell/Walk'
 a=records(y/'Audit.tsv')
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 assert read(prior/'Eyes.tsv')==read(y/'Eyes.tsv')
 a,b=read(prior/'Pool.tsv'),read(y/'Pool.tsv')
 assert len(a)==len(b) and all(r[:4]==q[:4] for r,q in zip(a,b))
 changed=[(r[0],r[2].split(' | ')[0],r[4],q[4]) for r,q in zip(a,b) if r!=q]
 expected={(r['id'],r['name']) for r in records(e.parent/'Stern/Stock/Family.tsv') if r['name'].endswith(' chart')}
 assert len(changed)==9 and {(x,y) for x,y,_,_ in changed}==expected
 assert all(i.split()[:2]==j.split()[:2] and abs(float(j.split()[2])-630)<.01 for _,_,i,j in changed)
 save(e/'Ranges.tsv',[['id','chart','old','new'],*changed])
 a,b=read(prior/'Mask.tsv'),read(y/'Mask.tsv')
 assert len(a)==len(b)==857 and all(r[:5]==q[:5] for r,q in zip(a,b))
 print('changed isolated samples',sum(r!=q for r,q in zip(a,b)))
 a,b=read(prior/'Moves.tsv'),read(y/'Moves.tsv')
 assert len(a)==len(b)==850 and all(r[0]==q[0] and r[2]==q[2]=='0' for r,q in zip(a,b))
 moves=[[r[0],int(r[1]),int(q[1]),int(q[1])-int(r[1])] for r,q in zip(a,b)]
 save(e/'Moves.tsv',[['view','before','after','delta'],*moves])
 print('total',sum(r[2] for r in moves),'flags',sum(r[2]>120 for r in moves),'max',max(r[2] for r in moves),'increases',sum(r[3]>0 for r in moves),sorted(moves,key=lambda r:-r[3])[:3])

