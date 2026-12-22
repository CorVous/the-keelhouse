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
pilots=[244,719,3559,222,2509,2651,0,3774,2417,2897,2760]
def span(a,b):return range(a,b+1)
ids=pilots if stage in ('Pilot','Check') else sorted({*pilots,*span(241,252),*span(298,305),*span(363,374),*span(718,727),*span(2516,2523),*span(3543,3562),*span(218,226),*span(283,288),*span(335,343),2508,*span(0,4),*span(3769,3790),2415,2416,2898,2899})
setup=''
if stage not in ('Pilot','Final'):
 rule=(t/'PlatformRule.cs.txt').read_text(encoding='utf-8-sig').replace('static void','void')
 if stage in ('Check','Reserve'):rule=rule.replace('middle = 520f; end = 610f;', 'middle = 315f; end = 410f;')
 setup=rule+r'''
 var edits91=new List<string>();
 for(int i=0;i<pool.Length;i++){
  var lv=members[i];
  if(!new[]{$IDS}.Contains(i))continue;
  var revised=lv.ToArray();
  ProtectPlatform(revised,centersLocal[i],sizes[i]);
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
ref=ref.replace('$GROUPS','$IDS').replace('if(!levels77[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))','if(levels77.Length<1)')
ref=ref[:ref.index('  if(idx==1663)')]+r'''
  foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
  foreach(string point in idx==244?new[]{"WStair24"}:idx==719?new[]{"WStair26"}:idx==3559?new[]{"WUpper3"}:idx==222?new[]{"WRoad65"}:idx==3774?new[]{"WYera13"}:idx==2509?new[]{"WCrane14"}:idx==2651?new[]{"WUpper18"}:idx==0?new[]{"WQuay36"}:Array.Empty<string>()){
   aim(System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Petal/PetalFinal/Saved/Eyes.tsv").Single(l=>l.StartsWith(point+"\t")).Split('\t'),shot);
   Compare77(point,idx==2651?2:0,true);
  }
  if($BENTS && !(idx>=218&&idx<=226||idx>=283&&idx<=288||idx>=335&&idx<=343)){System.IO.File.WriteAllLines(outdir+"Models.tsv",sheet77);System.IO.File.WriteAllLines(outdir+"Views.tsv",scores77);continue;}
  for(int k=0;k<levels77.Length;k++){
   var limit=levels77[k].screenRelativeTransitionHeight;
   if(limit<=0)continue;
   foreach(float shift91 in new float[]{$STEP}){
   float distance=shift91+sizes[idx]/limit/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
   foreach(int side in new[]{$SIDES}){
    float h=origin77.y+Mathf.Clamp(new float[]{-1.7f,1.8f,-4.2f,.65f,-2.3f,8.5f,1.1f,-3f}[side],-.65f*distance,.65f*distance);
    float angle=new float[]{0,90,141,225,289,36,197,253}[side];
    var dir=Quaternion.AngleAxis(angle,Vector3.up)*Vector3.forward;
    Vector3 at77=origin77+dir*Mathf.Sqrt(Mathf.Max(.01f,distance*distance-(origin77.y-h)*(origin77.y-h)));
    at77.y=h;
    var label77="S"+idx+"L"+k+"V"+side+(shift91>0?"D"+shift91:"");
    aim(new[]{label77,at77.x.ToString(),at77.y.ToString(),at77.z.ToString(),origin77.x.ToString(),origin77.y.ToString(),origin77.z.ToString(),"115","False"},shot);
    foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
    Compare77(label77,k,(side==0||side==3)&&shift91==0&&k==0);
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
ref=ref.replace('if(keep||d>500)','if(keep||d>120)').replace('$SIDES',{'Pilot':'3,4','Check':'3,4','Reserve':'0,1','Recheck':'0,1,6,7','Final':'0,1,2,3,4,5'}[stage])
code=(setup+ref).replace('$BENTS',str(stage=='Recheck').lower()).replace('$IDS',','.join(map(str,ids))).replace('$STEP','0,25,60,110,175' if stage=='Pilot' else '0')
if stage in ('Reserve','Final'):
 code+=(t/'PlatformBridge.cs.txt').read_text(encoding='utf-8-sig')+'\n'
if stage=='Final':
 code+=s[a:b].replace('"RCloth7","RCloth15"','"RCloth7","RCloth15","WStair24","WStair26","WUpper3","WRoad65","WYera13","WCrane14","WUpper18","WQuay36","RCloth18","RShore45","RShore63","WRoad16","WCloth10"')
tag='Platform'+stage
(o/(tag+'.cs.txt')).write_text((s[:a]+code+s[b:]).replace('WalkProfiles',tag),encoding='utf8')
