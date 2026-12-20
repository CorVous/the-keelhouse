from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
src=(o/'SwivelD.cs.txt').read_text(encoding='utf-8-sig')
i=src.index(' {\n  results.Clear();')
j=src.index(' }finally{scope?.Dispose();',i)
s=src[:i]+r'''
 {
  var picks=new[]{"Lark","Intake","ReverseCrest","Arc","Pier","Rain","Water_Foam","Orchard","ReverseYard"};
  for(int cycle=0;cycle<10;cycle++){
   for(int s=0;s<picks.Length;s++){
    var key=picks[(cycle*5+(cycle%2==0?s:picks.Length-1-s))%picks.Length];
    var v=views.Single(x=>x[0]==key);
    aim(v,shot);ready=false;set(host.transform.position,key);
    var heading=host.transform.rotation;
    for(int k=0;k<4;k++)cam.Render();
    sync();
    int count=key=="Lark"?39:114;
    var marks=new UnityEngine.Rendering.AsyncGPUReadbackRequest[count];
    var startAt=new double[count];var renderAt=new double[count];var after=new double[count];var waitAt=new double[count];var endAt=new double[count];
    var batch=new int[count];var gen0=new int[count];var gen2=new int[count];
    int done=0;
    var before0=GC.CollectionCount(0);var before2=GC.CollectionCount(2);
    sw.Restart();
    for(int i=0;i<count;i++){
     float angle=key=="Lark"?(i-19f)*.58f:(i-56.5f)*.197f;
     host.transform.rotation=Quaternion.AngleAxis(angle,Vector3.up)*heading;
     startAt[i]=sw.Elapsed.TotalMilliseconds;
     cam.Render();
     renderAt[i]=sw.Elapsed.TotalMilliseconds;
     marks[i]=UnityEngine.Rendering.AsyncGPUReadback.Request(shot,0,0,1,0,1,0,1);
     after[i]=sw.Elapsed.TotalMilliseconds;
     while(done<=i && (i-done>=2 || i==count-1)){
      waitAt[done]=sw.Elapsed.TotalMilliseconds;
      marks[done].WaitForCompletion();
      if(marks[done].hasError)return new{key,i,done,why="read error"};
      endAt[done]=sw.Elapsed.TotalMilliseconds;
      batch[done]=i;gen0[done]=GC.CollectionCount(0);gen2[done]=GC.CollectionCount(2);done++;
     }
    }
    sw.Stop();sync();
    for(int i=0;i<count;i++){
     var prev=i==0?0:endAt[i-1];
     results.Add(string.Join("\t",key,cycle,s,i,batch[i],startAt[i],renderAt[i],after[i],waitAt[i],endAt[i],endAt[i]-prev,gen0[i]-(i==0?before0:gen0[i-1]),gen2[i]-(i==0?before2:gen2[i-1])));
    }
   }
   System.IO.File.WriteAllLines(outdir+"Trace.tsv",results);
  }
  if(results.Count!=9510)return "Wrong count";
 }
'''+src[j:]
(o/'Chime.cs.txt').write_text(s.replace('Tools/Visit/Output/bench/Output/SwivelD','Tools/ThirdVisit/Output/Chime'),encoding='utf8')

