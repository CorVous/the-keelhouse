"""Shift and reverse a rail turn. Keep sampling, settings and editor restoration from ShoalD."""
from pathlib import Path
from statistics import median
import sys,csv
t=Path(__file__).resolve().parent
o=t/'Output'
offset=int(sys.argv[2]) if len(sys.argv)>2 else 0
assert offset in (0,1,2)
label='RailAngle'+(str(offset) if offset else '')
if sys.argv[1]=='prepare':
 raw=(o/'ShoalD.cs.txt').read_text(encoding='utf-8-sig')
 a=raw.index(' var names=',raw.index(' views=views.Concat('))
 b=raw.index('  aim(v,shot);',a)
 c=raw.index('  System.IO.File.WriteAllLines(outdir+(repeatTurns?',b)
 d=raw.index(' }finally{scope?.Dispose();',c)
 tests=''' for(int pass7=0;pass7<8;pass7++){
 for(int test7=0;test7<7;test7++){
  int kind7=(pass7+test7)%7;
  var v=views.Single(x=>x[0]==(kind7==6?"Rail2_4":"Rail2_5"));
  var key=kind7+"_"+pass7;
  bool reverse=kind7==3;
  int shift7=kind7==1?5:kind7==2?-5:0;
'''
 body=raw[b:c].replace('(reverse?19f-i:i-19f)*.58f','(kind7==4?13f:kind7==5?0f:reverse?19f-i:i-19f+shift7)*.58f')
 tail=''' }
 }
 System.IO.File.WriteAllLines(outdir+"Angles.tsv",results);
 }
'''
 code=(raw[:a]+tests+body+tail+raw[d:]).replace('Tools/Visit/Output/bench/Output/ShoalD','Tools/ThirdVisit/Output/RailAngle')
 (o/(label+'.cs.txt')).write_text(code.replace('Output/RailAngle','Output/'+label).replace('pass7+test7','pass7+test7+'+str(offset)),encoding='utf8')
else:
 p=t/'Evidence'/label
 p.mkdir(exist_ok=True)
 lines=(o/label/'Angles.tsv').read_text(encoding='utf-8-sig')
 data={}
 for k,i,s,u,b,e,dt in csv.reader(lines.splitlines(),delimiter='\t'):
  test,run=map(int,k.split('_'))
  seq=data.setdefault((test,run),[])
  assert len(seq)==int(i)
  seq.append((float(dt),float(u)-float(s),int(b)))
 assert len(data)==56 and all(len(x)==39 for x in data.values())
 (p/'Angles.tsv').write_text(lines)
 (p/'Restore.txt').write_text((o/(label+'.txt')).read_text())
 summary=['test\trun\tmedian_ms\tpeak_index\tpeak_ms\tsubmit_index\tsubmit_ms\twait_ms\tprediction_ms']
 for j,name in enumerate(['normal','ahead','behind','reverse','fixed13','fixed0','rail4']):
  for n in range(8):
   seq=data[j,n]
   i=max(range(3,37),key=lambda i:seq[i][0])
   peak,_,batch=seq[i]
   cpu=seq[batch][1]
   pred=[30,25,35,4,30,30,30][j]
   summary.append('\t'.join(map(str,[name,n,median(x[0] for x in seq[3:37]),i,peak,batch,round(cpu,4),round(peak-cpu,4),seq[pred][0]])))
  print(name,[(int(row.split('\t')[3]),round(float(row.split('\t')[4]),2)) for row in summary[-8:]])
 (p/'Peaks.tsv').write_text('\n'.join(summary)+'\n')

if sys.argv[1]=='compare':
 from interval_clock import split_clock
 output=['offset_steps\trun\tcompleted_index\tsubmitted_index\tcompleted_yaw\tsubmitted_yaw\tinterval_ms\tsubmit_ms\tother_ms\tfirst_three_ms']
 for folder,tag,offset in [('RailAngle',0,0),('RailAngle1',1,5),('RailAngle2',2,-5)]:
  path=t/'Evidence'/folder/'Angles.tsv'
  tracks={}
  for key,i,s,u,b,e,dt in csv.reader(path.read_text().splitlines(),delimiter='\t'):
   seq=tracks.setdefault(key,[])
   assert len(seq)==int(i)
   seq.append((float(s),float(u),int(b),float(e),float(dt)))
  for run in range(8):
   seq=tracks[f'{tag}_{run}']
   j=30-offset
   active,cpu,other=split_clock(seq)[j]
   assert list(active)==[j+2]
   output.append('\t'.join(map(str,[offset,run,j,j+2,round((j+offset-19)*.58,3),round((j+offset-17)*.58,3),seq[j][4],round(cpu,5),round(other,5),seq[2][3]])))
  print(output[-8],max(float(row.split('\t')[6]) for row in output[-7:]))
 (t/'Evidence'/'RailAngle'/'Comparison.tsv').write_text('\n'.join(output)+'\n')
