"""Produce the post-install walk and original plank tests using immutable UV identities."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
import sys, shutil
if sys.argv[1:]==['check']:
 e=t/'Evidence'/'Perches'
 p=o/'PerchSaved'
 for k in ('WashController','WashProfile','OakCheck','OakEdges'):
  file=k+'.tsv'
  q=(p/file).read_text().splitlines()
  ref=(t/'Evidence'/'Cord'/'Saved'/file).read_text().splitlines()
  if k.startswith('Wash'):
   assert q==ref and len(q)==(40 if k=='WashController' else 20)
  else:
   assert len(q)==20 and [r.rsplit('\t',1)[0] for r in q]==ref
   assert not (p/(k.replace('Check','')+'Detail.tsv')).read_text().strip()
   print(k,[sum(int(r.split('\t')[c]) for r in q) for c in (1,3,-1)])
  shutil.copyfile(p/file,e/file)
 shutil.copyfile(p/'WashBindings.tsv',e/'WashBindings.tsv')
 sys.exit()
dest='Tools/ThirdVisit/Output/PerchSaved/'
def code(name):
 return (t/(name+'.cs.txt')).read_text(encoding='utf-8-sig').replace('var directory="Tools/ThirdVisit/Output/";','var directory="'+dest+'";')
(o/'PerchRoute.cs.txt').write_text(code('WashProfile'))
for k in ('OakCheck','OakEdges'):
 s=code(k).replace('var data=new List<string>();',r'''var frames=System.IO.File.ReadAllLines(directory+"../Perches/Cases.tsv").Select(r=>r.Split('\t')).ToDictionary(r=>r[0]);
 var old=System.IO.File.ReadAllLines(directory+"../Perches/Plan.tsv").Select(r=>r.Split('\t')).ToDictionary(r=>r[0],r=>int.Parse(r[1])-int.Parse(r[2]));
 var data=new List<string>();''')
 s=s.replace('var boards=Enumerable.Range(0,uv.Count)',r'''int retained=old.TryGetValue(f.name+" near",out var count)?tri.Take(count*3).Max()+1:uv.Count;
 int plated=0;
 var boards=Enumerable.Range(0,retained)''')
 s=s.replace('if(excess>.0015f){bad++;',r'''if(excess>.0015f&&excess<.008f&&frames.TryGetValue(f.name,out var line)&&hit.collider.gameObject==f.gameObject){
        Vector3 Vec(int j)=>new Vector3(float.Parse(line[j]),float.Parse(line[j+1]),float.Parse(line[j+2]));
        var rel=q-Vec(1);float x=Vector3.Dot(rel,Vec(4)),z=Vector3.Dot(rel,Vec(7));
        if(x>=.096f&&x<=float.Parse(line[10])-.096f&&z>=-.177f&&z<=.029f){plated++;continue;}
       }
       if(excess>.0015f){bad++;''').replace('worst,where.ToString("F4")','worst,where.ToString("F4"),plated')
 (o/('Perch'+k+'.cs.txt')).write_text(s,encoding='utf8')

