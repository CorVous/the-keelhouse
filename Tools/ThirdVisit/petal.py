"""Test shell and landing detail against the original walk and independent viewing angles."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage=sys.argv[1]
assert stage in ('Pilot','Check','Recheck','Reserve','Final')
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'lace.py').read_text(encoding='utf-8-sig').split("code=r'''")[1].split("'''")[0]
pilots=[2733,778,3101,2626]
ids=pilots if stage in ('Pilot','Check') else sorted(pilots+[2732,777,779]+list(range(3102,3110)))
setup=''
if stage not in ('Pilot','Final'):
 setup=(t/'PetalRule.cs.txt').read_text(encoding='utf-8-sig').replace('static void','void')+r'''
 var edits91=new List<string>();
 for(int i=0;i<pool.Length;i++){
  var lv=members[i];
  if(!new[]{$IDS}.Contains(i))continue;
  var revised=lv.ToArray();
  ProtectPetals(revised,centersLocal[i],sizes[i]);
  edits91.Add(string.Join("\t",i,pool[i].name,string.Join(" ",lv.Select(l=>sizes[i]/l.screenRelativeTransitionHeight)),string.Join(" ",revised.Select(l=>sizes[i]/l.screenRelativeTransitionHeight)),copyGroups[i].Length));
  foreach(var mirror91 in copyGroups[i]){
   var m91=mirror91.GetLODs();restoredLevels.Add(mirror91,m91.ToArray());
   var pos91=mirror91.localReferencePoint;float sz91=mirror91.size;
   for(int h=0;h<m91.Length;h++)m91[h].screenRelativeTransitionHeight=revised[h].screenRelativeTransitionHeight;
   mirror91.SetLODs(m91);mirror91.localReferencePoint=pos91;mirror91.size=sz91;
  }
  var g=pool[i];var p=g.localReferencePoint;float extent=g.size;
  restoredLevels.Add(g,lv);members[i]=revised;g.SetLODs(revised);g.size=extent;g.localReferencePoint=p;
 }
 System.IO.File.WriteAllLines(outdir+"Transitions.tsv",edits91);
'''
ref=ref.replace('$GROUPS','$IDS').replace('if(!levels77[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))','if(levels77.Length<2)')
ref=ref[:ref.index('  if(idx==1663)')]+r'''
  foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
  foreach(string point in idx==2733?new[]{"WCloth71"}:idx==778?new[]{"WCloth48"}:idx==3101?new[]{"WCloth66"}:idx==2626?new[]{"WQuay55"}:Array.Empty<string>()){
   aim(System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Spans/CanalFinal/Saved/Eyes.tsv").Single(l=>l.StartsWith(point+"\t")).Split('\t'),shot);
   Compare77(point,0,true);
  }
  for(int k=0;k<levels77.Length;k++){
   var limit=levels77[k].screenRelativeTransitionHeight;
   if(limit<=0)continue;
   foreach(float shift91 in new float[]{$STEP}){
   float distance=shift91+sizes[idx]/limit/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
   foreach(int side in new[]{$SIDES}){
    float h=side==0?1.28f:side==1?3.4f:side==2?14.8f:side==3?1.75f:side==4?7.2f:side==5?5.1f:side==6?1f:9.8f;
    float angle=new float[]{0,90,141,225,289,36,197,253}[side];
    var dir=Quaternion.AngleAxis(angle,Vector3.up)*Vector3.forward;
    Vector3 at77=origin77+dir*Mathf.Sqrt(Mathf.Max(.01f,distance*distance-(origin77.y-h)*(origin77.y-h)));
    at77.y=h;
    var label77="S"+idx+"L"+k+"V"+side+(shift91>0?"D"+shift91:"");
    aim(new[]{label77,at77.x.ToString(),at77.y.ToString(),at77.z.ToString(),origin77.x.ToString(),origin77.y.ToString(),origin77.z.ToString(),"115","False"},shot);
    foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
    Compare77(label77,k,side==0||side==3);
   }}
  }
  System.IO.File.WriteAllLines(outdir+"Models.tsv",sheet77);
  System.IO.File.WriteAllLines(outdir+"Views.tsv",scores77);
 }
 }finally{
  ResetLevels();foreach(var kv in old77)kv.Key.size=kv.Value;
  cb77.Release();UnityEngine.Object.DestroyImmediate(ink77);UnityEngine.Object.DestroyImmediate(shader77);
 }
'''
ref=ref.replace('if(keep||d>500)','if(keep||d>120)').replace('$SIDES',{'Pilot':'3,4,5','Check':'3,4,5','Reserve':'0,1,2','Recheck':'0,1,2,3,4,5','Final':'0,1,2,3,4,5,6,7'}[stage])
code=(setup+ref).replace('$IDS',','.join(map(str,ids))).replace('$STEP','0,35,80,135,210' if stage=='Pilot' else '0')
if stage=='Final':
 code+=s[a:b].replace('"RCloth7","RCloth15"','"RCloth7","RCloth15","WCloth71","RCloth46","WCloth48","WQuay56","WShore34","WShore27","WQuay12","RShore47","WQuay55","WCloth66","WQuay65","WCrane1"')
tag='Petal'+stage
(o/(tag+'.cs.txt')).write_text((s[:a]+code+s[b:]).replace('WalkProfiles',tag),encoding='utf8')
