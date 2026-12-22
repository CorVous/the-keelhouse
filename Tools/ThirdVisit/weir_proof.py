"""Validate persisted records against the checkpoint backups and pre-registered routes."""
from pathlib import Path
import csv,hashlib,re,shutil,struct
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Weir'
e.mkdir(exist_ok=True,parents=True)
def read(key,table):
 with (o/('Weir'+key)/(table+'.tsv')).open(encoding='utf-8-sig') as f:
  return list(csv.reader(f,delimiter='\t'))
def write(key,rows):
 with (e/(key+'.tsv')).open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
def doc(path):
 data=path.read_bytes().replace(b'\r\n',b'\n')
 return {d.split(b'\n',1)[0]:d for d in data.split(b'--- !u!')[1:]}
def buffers(blob):
 n,k=struct.unpack_from('<ii',blob);a=8;parts=[]
 for size in [n*12,n*12,n*4,k*4,n*16]:
  parts.append(blob[a:a+size]);a+=size
 assert a==len(blob)
 return parts
proof=[['item','records','changed','vertices','triangles','disk_delta','sha256_vertex_dump','changed_id']]
for num,n,k,name,cols,path in read('Saved','Mesh'):
 stock=(o/'WeirStock'/('Deck'+num+'.bin')).read_bytes()
 fitted=(o/'WeirStock'/('Boat'+num+'.bin')).read_bytes()
 saved=(o/'WeirSaved'/('Deck'+num+'.bin')).read_bytes()
 assert saved==fitted and all(y.startswith(x) for x,y in zip(buffers(stock),buffers(saved)))
 orig=o/'WeirSave'/(name+'.asset')
 file=t.parents[1]/path
 before,after=doc(orig),doc(file)
 assert before.keys()==after.keys()
 edits=[key for key in before if before[key]!=after[key]]
 assert len(edits)==1 and b'm_Name: '+name.encode()+b'\n' in after[edits[0]],(name,len(edits))
 proof.append([name,len(before),len(edits),n,k,file.stat().st_size-orig.stat().st_size,hashlib.sha256(saved).hexdigest(),edits[0].decode()])
write('Persisted',proof)
print('Records',sum(int(r[1]) for r in proof[1:]),'delta bytes',sum(r[5] for r in proof[1:]))
for key in ['Survey','Stock','Pilot','Trial','Float','Saved']:
 dest=e/key
 dest.mkdir(exist_ok=True)
 for f in (o/('Weir'+key)).iterdir():
  if f.suffix=='.tsv' or f.suffix=='.jpg' and (key in ['Saved','Survey'] or f.stem in ['Pilot','Below','Stem','LowBow','Level3','Aisle']):shutil.copy(f,dest/f.name)
for label in ['Traffic','Walk','Drifts','Sight','Cameras']:
 assert read('Saved',label)==read('Float',label),label
assert read('Saved','Drifts')==[]
q=read('Saved','Walk')
assert len(q)==12 and all(x[4:7]==['0','0','0'] for x in q)
for typ in ['Wash','Board']:
 r=[x for x in q if x[0]==typ]
 print(typ,len(r),sum(int(x[3]) for x in r),sum(float(x[8]) for x in r),max(float(x[7]) for x in r))
 if typ=='Wash':
  base=(t/'Evidence'/'Grade'/'GradeSaved'/'Walk.tsv').read_text(encoding='utf-8-sig').splitlines()
  assert base==['\t'.join(v) for v in r]
lanes=read('Saved','Traffic')[1:]
assert len(lanes)==4 and all(x[2]=='0' for x in lanes)
print('Traffic',sum(int(x[1]) for x in lanes))
assert len(read('Saved','Sight'))==31
print('Cameras',len(read('Saved','Cameras')))

p=o/'WeirProcessed'
dst=e/'Processed'
dst.mkdir(exist_ok=True)
for f in ['Comparison.tsv','Models.tsv','AboardAuto.jpg','AcrossL0.jpg','AcrossL1.jpg','AcrossL2.jpg','AcrossL3.jpg','BelowAuto.jpg','PortAuto.jpg']:
 shutil.copy(p/f,dst/f)
shutil.copy(t.parent/'Visit'/'Output'/'bench'/'Output'/'WeirProcessed.txt',dst/'Restored.txt')
vals={(k,int(m)):int(diff) for k,m,diff,res in read('Processed','Comparison')[1:] if res=='0'}
assert len(vals)==64
marks=[['step','view','old_vs_auto','next_vs_auto','both_zero']]
for level in range(3):
 for view in range(5):
  label=f'Switch{level}D{view}'
  a,b=[vals[label,j] for j in [level,level+1]]
  marks.append([level,view,a,b,int(a==0 and b==0)])
  if max(a,b)>100 or view==0:
   for suffix in ['Auto','L'+str(level),'L'+str(level+1)]:
    path=p/(label+suffix+'.jpg')
    shutil.copy(path,dst/path.name)
for r in marks:print(*r)
write('Switches',marks)

