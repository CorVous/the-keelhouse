from pathlib import Path
import csv,shutil,re,sys,math
t=Path(__file__).resolve().parent
o=t/'Output'
base=t/'Evidence/Operculum'
def read(p):
 with p.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def load(run,label):
 d=o/run; e=base/label
 e.mkdir(exist_ok=True)
 p=o/(run+'.txt')
 msg=p.read_text(encoding='utf-8-sig')
 assert all(x in msg for x in ('same = True','isDirty = False','restored = True','reverted = 0','Count = 1370'))
 assert re.search(r'activeUndo = (\d+), afterUndo = \1\b',msg)
 shutil.copyfile(p,e/p.name)
 def use(name):
  shutil.copyfile(d/name,e/name)
  return read(d/name)
 rows=use('Boundary.tsv')
 assert len(set(x['key'] for x in rows))==len(rows)
 for x in rows:
  assert int(x['control'])==0
  cutoff=float(x['nominal'])*float(x['bias'])/(2*math.tan(math.radians(float(x['field'])/2)))
  assert int(x['autoNear' if float(x['distance'])<=cutoff else 'autoFar'])==0,x
 if label=='Pilot':
  assert len(rows)==89 and int(rows[0]['nearFar'])>=3000
  for n in [700,1100,1500,1900,2400,3200]:
   a=[x for x in rows if x['key'].startswith('M'+str(n)+'V')]
   assert len(a)==14
   print(n,'peak',max(int(x['nearFar']) for x in a),'observed',sum(int(x['nearAbsent'])>120 for x in a))
  photos=['LowWideWalk1B108','LowSurvey9x70','M700V1Out','M1900V1Out']
 else:
  a=[x for x in rows if x['key'].startswith('R')]
  b=[x for x in rows if x['key'].startswith('Lane')]
  assert len(a)==32 and len(b)==50 and len(rows)==82
  shutil.copyfile(d/'Meshes.tsv',e/'Meshes.tsv')
  assert [int(line.split('\t')[-1]) for line in (d/'Meshes.tsv').read_text(encoding='utf-8-sig').splitlines()]==[52800,8950]
  shape=use('Shapes.tsv')
  assert set(x['key'] for x in shape)==set(x['key'] for x in a)
  assert all(int(x['near'])-int(x['lost'])==int(x['far'])-int(x['added'])>0 for x in shape)
  print('exposed',sum(int(x['nearAbsent'])>120 for x in a),'worst',max((int(x['nearFar']),x['key']) for x in a),'isolated peak',max(int(x['lost'])+int(x['added']) for x in shape))
  print('walk',len(b),'max near error',max(int(x['autoNear']) for x in b),'visible',sum(int(x['nearAbsent'])>120 for x in b))
  course=use('Sites.tsv')
  assert len(course)==len(set(x['key'] for x in course))==124
  costs={x['View']:float(x['MeanMs']) for x in read(t/'Evidence/SamphireWalk/SamphireWalkDAreas.tsv')}
  assert set(costs)==set(x['key'] for x in course)
  changed=[(x['key'],round(costs[x['key']],2)) for x in course if int(x['triangleDelta'])]
  print('affected',len(changed),changed)
  photos=['R0B1Out','R1B1Out','R7B1Out','Lane0','Lane24','Lane49']
  for key in ['R0B1Out','R1B1Out','R7B1Out']:
   for face in ['High','Low']:shutil.copyfile(d/(key+face+'.png'),e/(key+face+'.png'))
 for key in photos:
  for face in ['Auto','Full','Far']:shutil.copyfile(d/(key+face+'.jpg'),e/(key+face+'.jpg'))
load('Operculum','Pilot')
load('OperculumReserve','Reserve')

