"""Swap two view pairs, leaving render counts and the primary course intact."""
from pathlib import Path
from interval_clock import split_clock
import csv,sys,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
q=t.parent/'Visit'/'Output'/'bench'/'Output'
target=t/'Evidence'/'Shoal'/'Sequence'
if sys.argv[1]=='prepare':
 v=(o/'ShoalD.cs.txt').read_text(encoding='utf-8-sig')
 assert v.count('ShoalD')==2
 v=v.replace('ShoalD','ShoalSwap')
 before=' var trial=repeatTurns?names.Select'
 assert v.count(before)>=2
 v=v.replace(before,''' int left7=Array.FindIndex(views,v=>v[0]=="Rail2_4");
 int right7=Array.FindIndex(views,v=>v[0]=="Rail2_5");
 if(left7<0||right7!=left7+1)return "Missing rail";
 var swap7=views[left7];views[left7]=views[right7];views[right7]=swap7;
'''+before,1)
 p='  if(results.Count!=4836)return "Wrong count for Sweep";'
 assert v.count(p)==1
 v=v.replace(p,p+'\n  views[right7]=views[left7];views[left7]=swap7;')
 p='  var v=views.Single(x=>x[0]==seq[at]);'
 assert p in v
 v=v.replace(p,'''  int pick7=run==6&&at==1?5:run==6&&at==5?1:at;
  var v=views.Single(x=>x[0]==seq[pick7]);''',1)
 (o/'ShoalSwap.cs.txt').write_text(v,encoding='utf8')
else:
 target.mkdir(exist_ok=True)
 report=[]
 for case in ['Sweep','Back','Turns','Stress','Revisit']:
  def read(key):
   path=q/key/('Normal'+case+'.tsv')
   if key=='ShoalSwap':shutil.copyfile(path,target/path.name)
   groups={}
   for site,i,start,after,batch,end,delta in csv.reader(path.open(encoding='utf-8-sig'),delimiter='\t'):
    row=groups.setdefault(site,[])
    assert int(i)==len(row)
    row.append((float(start),float(after),int(batch),float(end),float(delta)))
   return groups
  a,b=read('ShoalD'),read('ShoalSwap')
  assert len(a)==len(b)
  for index,(first,last) in enumerate(zip(a,b)):
   expect={'Sweep':{'Rail2_4':'Rail2_5','Rail2_5':'Rail2_4'},'Stress':{'Right_6_1':'Harp_6_1','Harp_6_5':'Right_6_5'}}.get(case,{}).get(first,first)
   assert last==expect and len(a[first])==len(b[last]),(first,last)
   if first==last:continue
   for name,group in [('original',a[first]),('swap',b[last])]:
    k=30 if case=='Sweep' else 29
    active,submit,wait=list(split_clock(group))[k]
    report.append([case,index,name,first if name=='original' else last,k,group[k][-1],submit,wait,max(v[-1] for v in group[3:])])
 assert len(report)==8
 with (target/'Comparison.tsv').open('w',newline='') as f:
  csv.writer(f,delimiter='\t',lineterminator='\n').writerows([['pass','slot','test','view','frame','interval','submit','remainder','peak']]+report)
 for row in report:print(*row)

