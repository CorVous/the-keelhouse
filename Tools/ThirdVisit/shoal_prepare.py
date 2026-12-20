"""Use the live distance settings, bay splits, static batches and shadows from the desktop timing course."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
name=sys.argv[1]
assert name.isalpha() and name.startswith('Shoal')
def load(f):return f.read_text(encoding='utf-8-sig')
raw=load(o/'JointBayD.cs.txt')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
pre=raw[:a].replace("Tools/Visit/Output/bench/Output/JointBayD/","Tools/ThirdVisit/Output/"+name+"/").replace('1920','960').replace('1080','540')
assert 'Output/'+name+'/' in pre
end=raw[b:].replace('Tools/Visit/Output/bench/Output/JointBayD.txt','Tools/ThirdVisit/Output/'+name+'.txt')
s=load(t/'PierScan.cs.txt')
before=s[:s.index(' if(outdir.Contains("BellGrade"))')]
after=s[s.index(' System.IO.File.WriteAllLines(outdir+"Eyes.tsv"'):]
after=after.replace("moves.Count%8==0","moves.Count%20==0").replace("if(contribution>120)Save","if(contribution>900)Save")
before=before.replace(' var members=pool',load(t/'ShoalTry.cs.txt')+' var members=pool')
after=after.replace(' }finally{foreach(var e in savedLayers)', ' }finally{foreach(var entry7 in restoredLevels){var g=entry7.Key;float size7=g.size;var local7=g.localReferencePoint;g.SetLODs(entry7.Value);g.size=size7;g.localReferencePoint=local7;}}\n }finally{foreach(var e in savedLayers)')
extra=load(t/'ShoalInstrument.cs.txt')+load(t/'Shoal.cs.txt')
if name.endswith("Mask"):extra=extra.split(" var held=")[0]
after=after.replace('if(score>120||moves.Count%20==0', 'if(score>120||new[]{"Stair26","Stair6","Road40","Road29","Road9","Shore55","Crane18","Cloth71","Cloth49","Quay10","Cloth22","Cloth58","Cloth66","Shore61","Stair12","Upper17","Shore60","Cloth56","Shore1"}.Contains(key)||moves.Count%20==0')
# Fixed frames for the nine reports and their neighbouring structures.
def refs(p):
 rows={}
 for r in (t/'Evidence'/p/'Views.tsv').read_text(encoding='utf-8-sig').splitlines():
  k,a,b,c=r.split('\t')
  rows[k]=[x.strip() for v in (a,b) for x in v.strip('()').split(',')]+[c]
 return rows
def viewset():
 frames=[]
 def pair(label,source,near,far):
  for flag,row in [('N',source[near]),('F',source[far] if isinstance(far,str) else far)]:
   frames.append('\t'.join([label+flag]+list(map(str,row))))
 pair('A013624',refs('JointBay/Check'),'Reach',[89,7.6,134.1,75,5.5,134.4,60])
 pair('B013736',refs('Bolt/Check'),'Yellow','Canal')
 pair('C014929',refs('JointBay/Check'),'Exit',[190,26.7,-3250.9,161.9,25,-3250,52])
 pair('D015334',refs('HeelStop/Check'),'Upper45Stop',[137,47,-3221,146.298,44.78,-3235.087,54])
 lark=dict((r[0],r[1:]) for r in (v.split('\t') for v in (t/'WatchViews.tsv').read_text(encoding='utf-8-sig').splitlines()))
 pair('E015944',lark,'Trim','Wide')
 pair('E015944Roof',lark,'Rake','West')
 pair('F021237',refs('Selvedge/Check'),'WestPath','WestLong')
 pair('F021237East',refs('Selvedge/Check'),'EastPath','EastLong')
 pair('G023336',refs('Gutter/Check'),'REEFAcross','REEFFar')
 pair('H023956',refs('Tackle/Check'),'Horn0','HornLong')
 pair('I031733',refs('Tackle/Check'),'Weight0','Far0')
 return frames
if name=='ShoalCues':
 extra=""" var reports7=new List<string>();
 foreach(string datum7 in new string[]{"""+','.join('"'+q+'"' for q in viewset())+"""}){
  var line7=datum7.Split((char)9);string key7=line7[0];
  aim(line7,shot);var middle7=host.transform.position;
  var offset7=host.transform.right*.032f;
  foreach(int j7 in new[]{0,-1,1}){
   var eye7=middle7+offset7*j7;host.transform.position=eye7;
   ready=false;set(eye7,key7);cam.Render();var image7=Snap();var again7=Snap();
   Save(image7,key7+(j7==0?"":j7==-1?"L":"R"));
   reports7.Add(string.Join("\\t",datum7,j7,eye7.ToString("F4"),Diff(image7,again7)));
  }
 }
 System.IO.File.WriteAllLines(outdir+"Report.tsv",reports7);
"""

(o/(name+'.cs.txt')).write_text(pre+before+extra+after+'\n'+end,encoding='utf-8')

