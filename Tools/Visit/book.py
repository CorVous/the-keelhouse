"""Create the offline review index. Leave the full-size Unity captures in Output."""
from pathlib import Path
from trades import stages,routes
import csv,re,json
base=Path(__file__).parent
def rows(path):
 with open(path,encoding='utf-8-sig') as f: return list(csv.DictReader(f,delimiter='\t'))
def table(sub):
 return [[c.strip() for c in l.strip('|').split('|')] for l in (base.parent/sub/'README.md').read_text(encoding='utf8').splitlines() if l.startswith('| ')][2:]
groups={'HarbourVisit':'Homes and shops','FoundVisit':'Exchange and repair','Mending':'Seats and tables','Visit':'Travellers and workrooms','PierVisit':'Pier rails','BelowWorks':'Beneath the buoys','SiltReturn':'Shore returns','InlayVisit':'Growing rooms','KeeperVisit':'Overnight shifts','UpperVisit':'High watch','FleeceVisit':'Outside workshops'}
groups={'EndsLife':'Outer reaches','ShoreLife':'Waterfront tools','HeightLife':'Upper works','LinesLife':'Equipment along the walks',**{k:k for k in routes},**groups}
piers={}
for span,names,objects in table('PierVisit'):
 lo,hi=map(int,span.split('–'))
 for i in range(lo,hi+1):
  def item(s):return s.split(', ')[i-lo] if len(s.split(', '))==hi-lo+1 else s
  piers[i]=(item(names)+' · '+str(i+1).zfill(2),item(objects))
dives=rows(base.parent/'BelowWorks/Survey.tsv')
work=table('BelowWorks')
work[4][1]='Broad sediment traps empty into fired clay jars. Follow the buoy horns back to the new First Soil ramp.'
items=rows(base/'Sites.tsv')
angles={'Visit239':'B','KeeperVisit016':'A','KeeperVisit020':'A','KeeperVisit024':'A','UpperVisit042':'A'}
night={s.split('\t')[0] for s in (base/'Evidence/Night.tsv').read_text().splitlines()}
images=set((base/'Output'/'FinalLight'/'Night').glob('*.jpg'))|set((base/'Output').glob('*/*.jpg'))|set((base/'Output'/'Spill').glob('*/*.jpg'))
data=[]
for r in items:
 key=r['id']
 idx=int(key[-3:])
 name=re.sub(r'^\d+ ','',r['site'])
 note=r['detail']
 group=r['group']
 if group=='PierVisit':name,note=piers[idx]
 if group=='BelowWorks':
  name=dives[idx//3]['site']+' · '+['work','float','anchor'][idx%3]
  note=work[idx//3][1]
 if group=='SiltReturn':
  name=['First Soil from the water','Up the settling slip','From the pontoon','Beside the ramp','Western dock bevel'][idx]
  note='Walk the transition in both directions.'
 if key in angles:note+=' · The extra angle looks past a foreground obstruction.'
 paths={'Before':'PRE/'+key,'After':'POST/'+key}
 if group=='Visit' and idx in stages:
  group,step,note=stages[idx]
  paths['Before']='POST/Previous'+key[-3:]
  paths['Detail']='POST/Craft'+key[-3:]
  name=f'{step} of 7 · {name}'
 if group.endswith('Life'):
  name=r['site'].split(' - ',1)[-1]
  if group=='LinesLife':name=re.sub(r' \d{4,5}$','',name)
  if base/'Output'/'POST'/('Shoulder'+key+'.jpg') in images:paths['Side']='POST/Shoulder'+key
 if key in angles:paths['Detail']='POST/Detail'+angles[key]+key
 if key in night:
  paths['Day']='Spill/High/'+key
  paths['Night']='Spill/Night/'+key
 if group=='BelowWorks':paths['Earlier night']='FinalLight/Night/'+key
 for path in paths.values():assert base/'Output'/(path+'.jpg') in images,path
 xyz='   '.join(axis.upper()+' '+str(round(float(r['eye'+axis]),2)) for axis in 'XYZ')
 data.append([key,groups[group],name,note,xyz,paths])
assert len(data)==989 and len(set(r[0] for r in data))==989 and len(night)==50
data.sort(key=lambda r:(list(groups.values()).index(r[1]),r[2] if r[1] in routes else ""))
out=base/'Fieldbook.html'
out.write_text((base/'book.template').read_text(encoding='utf8').replace('/*DATA*/',json.dumps(data,ensure_ascii=False).replace('</','<\\/')),encoding='utf8')
print('Fieldbook verified',len(data),'entries',sum(len(r[-1]) for r in data),'image references')



