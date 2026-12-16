from pathlib import Path
import csv,collections
out=Path('Tools/Winnow/Output')
def tsv(name):
 return list(csv.reader((out/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
changes=tsv('../Selected')
def reads(phase):
 stock=tsv(phase+'/Stock')
 ids=[r[7]for r in stock]
 assert len(set(ids))==len(ids)
 cameras={k:{ids[int(n)]for n in subset.split(',')}for k,subset in tsv(phase+'/Visible')}
 db={r[7]:r for r in stock}
 for key,n,t in tsv(phase+'/Cost'):
  assert len(cameras[key])==int(n)
  assert sum(int(db[i][4])for i in cameras[key])==int(t)
 return db,cameras
def compare(phase):
 old,base=reads('Before')
 new,after=reads(phase)
 assert new.keys()==old.keys() and base.keys()==after.keys()
 diffs={j for j in new if new[j]!=old[j]}
 print('Patched',len(diffs),[new[j][3]for j in diffs][:3])
 assert len(diffs)==2 and {new[j][3]for j in diffs}=={'East water steps','West water steps'}
 replacements={r[1]:r[2]for r in changes}
 seen=collections.Counter()
 report=[]
 for k,a in base.items():
  b=after[k]
  gone,added=a-b,b-a
  assert gone.issubset(replacements) and {replacements[x] for x in gone}==added,(k,gone,added)
  seen.update(gone)
  high=sum(int(old[i][4])for i in a);low=sum(int(new[i][4])for i in b)
  assert high>=low
  report.append((k,len(a),high,low,high-low,len(gone),len(b&diffs)))
 print('Measured',len(seen),'of',len(changes),'in',sum(1 for r in report if r[4]),'views')
 print('Triangle reduction',sum(r[4]for r in report),sum(r[4]for r in report)*100/sum(r[2]for r in report))
 print(sorted(report,key=lambda r:-r[4])[:5])
 print('Unused',[r[6]for r in changes if not seen[r[1]]])
 return report,seen
if __name__=='__main__':
 import sys,re
 sys.path.insert(0,'Tools')
 from Range.verify import split,git
 report,seen=compare('After')
 assert len(seen)==len(changes)==26 and reads('After')[1]==reads('Trial')[1]
 scene='Assets/Scenes/Keelhouse.unity'
 before=split(git('show','c29dc30b:'+scene));after=split(Path(scene).read_bytes())
 assert before.keys()==after.keys()
 diff={k for k in before if before[k]!=after[k]}
 print(collections.Counter(k[0]for k in diff))
 assert {k for k in diff if k[0]==205}=={(205,int(r[0]))for r in changes}
 assert collections.Counter(k[0]for k in diff)=={205:26,33:2}
 for k in diff:
  pat=rb'(?m)^    screenRelativeHeight: .*' if k[0]==205 else rb'(?m)^  m_Mesh: .*'
  if k[0]==205:pat=rb'(?m)^ *-? *screenRelativeHeight: .*'
  if k[0]==205:
   for field in [b'm_Size',b'm_LocalReferencePoint']:
    def nums(blob):
     return [float(v)for v in re.findall(rb'-?[\d.]+(?:e[-+]?\d+)?',re.search(field+rb': (.*)',blob)[1])]
    x,y=nums(before[k]),nums(after[k])
    if x!=y:
     assert k[1] in {15416699,108344353,735245559,769629667,1389386209,2020370014,2051819058}
     assert len(x)==len(y) and max(abs(l-r) for l,r in zip(x,y))<(.56 if field==b'm_Size'else .28)
   pat=rb'(?m)^ *(?:m_LocalReferencePoint|m_Size|- screenRelativeHeight): .*'
  assert re.sub(pat,b'',before[k],count=3)==re.sub(pat,b'',after[k],count=3),k
 with (out/'Measured.tsv').open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(report)
 print('Two mesh references, 26 LOD thresholds and associated recalculated bounds.')
