"""Instrument warmup, submission, readback and managed collections on the same desktop route."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'AisleWalkD.cs.txt').read_text(encoding='utf8')
a=s.index(' {\n  results.Clear();',s.index('Shore.tsv'))
b=s.index('  if(results.Count!=4836)return "Wrong count for Sweep";',a)
c=s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"',b)
part=s[a:b]
part=part.replace('  results.Clear();',r'''
  var fullViews104=views;
  var controls104=new List<string>{"round\tsite\torder\tsetup\twarm\tgcBefore\tgcAfter\tgcEnd"};
  int collect104=GC.MaxGeneration;
  for(int round104=0;round104<3;round104++){
  int order104=0;
  int start104=new[]{0,41,83}[round104];
  views=Enumerable.Range(0,124).Select(k=>fullViews104[(start104+124+(round104==2?-k:k))%124]).ToArray();
  results.Clear();''')
part=part.replace('  aim(v,shot);',r'''  var setup104=System.Diagnostics.Stopwatch.StartNew();int setupGC104=GC.CollectionCount(0);
  aim(v,shot);''')
part=part.replace('  for(int i=0;i<4;i++)cam.Render();',r'''  double setupMs104=setup104.Elapsed.TotalMilliseconds;
  for(int i=0;i<4;i++)cam.Render();''')
part=part.replace('  sw.Restart();',r'''  double warm104=setup104.Elapsed.TotalMilliseconds-setupMs104;
  int gcWarm104=GC.CollectionCount(0);
  int[] gb104=new int[N],gs104=new int[N],gw104=new int[N],mb104=new int[N],mw104=new int[N];
  sw.Restart();''')
part=part.replace('   startAt[i]=',r'''   gb104[i]=GC.CollectionCount(0);mb104[i]=GC.CollectionCount(collect104);
   startAt[i]=''').replace('   while(done<=i',r'''   gs104[i]=GC.CollectionCount(0);
   while(done<=i''')
part=part.replace('  sw.Stop();sync();',r'''  sw.Stop();sync();
  controls104.Add(string.Join("\t",round104,key,order104++,setupMs104,warm104,setupGC104,gcWarm104,GC.CollectionCount(0)));''')
part=part.replace('batch[done]=i;done++;','batch[done]=i;done++;').replace('   }\n  }\n  sw.Stop()', '   }\n   gw104[i]=GC.CollectionCount(0);mw104[i]=GC.CollectionCount(collect104);\n  }\n  sw.Stop()')
assert part.count('gw104[i]=')==1
part=part.replace('endAt[i-1])));','endAt[i-1]),gb104[i],gs104[i],gw104[i],mb104[i],mw104[i]));')
part=part.replace('outdir+(repeatTurns?"NormalTurns.tsv":backwards?"NormalBack.tsv":"NormalSweep.tsv")','outdir+"Run"+round104+".tsv"')
part+=r'''  if(results.Count!=4836)throw new Exception("Incomplete sweep");
  System.IO.File.WriteAllLines(outdir+"Setup.tsv",controls104);
  }
 }
'''
s=s[:a]+part+s[c:]
s=s.replace('Tools/Visit/Output/bench/Output/AisleWalkD','Tools/ThirdVisit/Output/Waits')
(o/'Waits.cs.txt').write_text(s,encoding='utf8')
