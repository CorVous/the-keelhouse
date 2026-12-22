from pathlib import Path
here=Path('Tools/Visit')
def read(path):return Path(path).read_text(encoding='utf-8-sig')
s=read(here/'Carried.cs.txt').replace('The things we carry','Mended with scraps').replace('Freight.bin','Mending.bin').replace('Carried ','Mending ').replace('carried','mending')
(here/'Mending.cs.txt').write_text(s,encoding='utf8')
code=read(here/'Install.cs.txt').split('var roots=')[0].replace('install.txt','second.txt')
code+='''
var names=new[]{"Leave for the next hand","Hand to hand","Mended with scraps","South settling slip","West return nosing"};
if(names.Any(n=>GameObject.Find(n)))return "Check existing visit";
var notes=new List<string>();
'''
for i,item in enumerate(['KeeperVisit/KeeperVisit','FoundVisit/FoundVisit','Visit/Mending','SiltReturn/Install']):
 code+='string Step'+str(i)+'(){\n'+read('Tools/'+item+'.cs.txt').replace('||scene.isDirty','')+'\n}\n'
code+='''
try{
 foreach(var stage in new Func<string>[]{Step0,Step1,Step2,Step3}){
  var message=stage();notes.Add(message);System.IO.File.WriteAllLines(report,notes);
  if(!message.Contains("triangles"))return "Stopped "+message;
 }
 Physics.SyncTransforms();
 foreach(var n in names){
  var g=GameObject.Find(n);if(!g)return "Missing "+n;
  var f=g.GetComponentsInChildren<MeshFilter>(true);
  if(f.Length==0||f.Any(t=>!t.sharedMesh||!AssetDatabase.Contains(t.sharedMesh)))return "Invalid "+n;
  notes.Add(n+" "+f.Length+" "+f.Sum(t=>t.sharedMesh.triangles.Length/3));
 }
 notes.Add("Checked");System.IO.File.WriteAllLines(report,notes);return notes;
}catch(Exception e){notes.Add(e.GetBaseException().ToString());System.IO.File.WriteAllLines(report,notes);return notes;}
'''
(here/'Second.cs.txt').write_text(code,encoding='utf8')
