from pathlib import Path
import csv,statistics as st,math
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence/DivingReplay'
U=T.parent/'Visit/Output/bench/Output'
def prepare():
 s=(O/'SpanReachWalkD.cs.txt').read_text(encoding='utf-8-sig')
 intro=s[:s.index(' {\n  results.Clear();')]
 body=s[s.rindex(' {\n  results.Clear();',0,s.index('repeatTurns=true;')):s.index('return "Wrong count for Turns";')]
 body=body.replace('repeatTurns?6:1','repeatTurns?16:1').replace('results.Count!=3600','results.Count!=4800')
 body=body.replace('"ReverseHomes","Right","Pier","LineGale","LineReturn","Harp","Orchard","Water_Diving"','"Water_Diving","Water_Low","Harp","Water_Down"')
 tail=s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 body+='''return "Wrong count for Turns";
  foreach(var v in trial){
    aim(v,shot);ready=false;set(host.transform.position,v[0]);
    host.transform.rotation=Quaternion.AngleAxis(-.6f,Vector3.up)*host.transform.rotation;
    cam.Render();RenderTexture.active=shot;
    pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false,false);
    System.IO.File.WriteAllBytes(outdir+v[0]+".jpg",pic.EncodeToJPG(93));
  }
 }
'''
 out=(intro+body+tail).replace('Tools/Visit/Output/bench/Output/SpanReachWalkD','Tools/ThirdVisit/Output/DivingReplay')
 assert out.count('results.Clear()')==1 and 'SpanReachWalkD' not in out and out.count('undoShore?.Invoke()')==1
 (O/'DivingReplay.cs.txt').write_text(out,encoding='utf8')
def save(key,data):
 with (E/(key+'.tsv')).open('w',encoding='utf8',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
def gather(replay):
 with (T/'Evidence/SpanReachPacing/History.tsv').open(encoding='utf-8-sig') as f:tags=list(dict.fromkeys(x['run'] for x in csv.DictReader(f,delimiter='\t')))
 assert len(tags)==16
 data=[['run','site','pass','heading','wait','submit','pending','first','mean','maxInner','angleAtMax','maxNear','spikes']]
 spikes=[['run','site','pass','index','angle','wait','submit','pending']]
 for tag in tags+(['Replay'] if replay else []):
  base=O/'DivingReplay' if tag=='Replay' else U/(tag+'D')
  grouped={}
  with (base/'NormalTurns.tsv').open(encoding='utf-8-sig') as f:
   for key,i,a,b,slot,end,wait in csv.reader(f,delimiter='\t'):
    name,n=key.rsplit('_',1)
    if tag!='Replay' and name!='Water_Diving':continue
    i=int(i)
    rec=grouped.setdefault((name,int(n)),[])
    assert len(rec)==i and int(slot)==min(i+2,74)
    angle=round((i-37)*(-.3 if int(n)%2 else .3),1)
    rec.append((angle,float(wait),float(b)-float(a),float(end)-float(b)))
    if 0<i<73 and float(wait)>=16.67:spikes.append([tag,name,n,i,*[round(x,5) for x in rec[-1]]])
  assert len(grouped)==(64 if tag=='Replay' else 6)
  for (name,n),r in grouped.items():
   assert len(r)==75
   h=next(t for t in r if t[0]==-.6)
   worst=max(r[1:-2],key=lambda x:x[1])
   data.append([tag,name,n,*[round(x,5) for x in (*h,r[0][1],st.mean(x[1] for x in r),worst[1],worst[0],max(x[1] for x in r if -1.2<=x[0]<=0),sum(x[1]>=16.67 for x in r[1:-2]))]])
 save('Turns',data);save('LongIntervals',spikes)
 for name in ['History','Water_Diving','Water_Low','Water_Down','Harp']:
  a=[r for r in data[1:] if (r[0]!='Replay' if name=='History' else r[0]=='Replay' and r[1]==name)]
  if a:print(name,len(a),st.median(r[4] for r in a),max(r[4] for r in a),sum(r[4]>5 for r in a),sum(r[11]>=16.67 for r in a),sum(r[12] for r in a),round(st.mean(r[8] for r in a),3))
if __name__=='__main__':
 import sys
 if sys.argv[1:]==['prepare']:prepare();gather(False)
 else:gather(True)
