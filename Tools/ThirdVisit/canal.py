"""Test canal street detail against the original walk and independent viewing angles."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage=sys.argv[1]
assert stage in ('Pilot','Check','Reserve','Final')
s=(t/'WalkProfiles.cs.txt').read_text(encoding='utf-8-sig')
a=s.index(' // Set the same bias')
b=s.index(' }finally{foreach(var entry7 in restoredLevels)',a)
ref=(t/'lace.py').read_text(encoding='utf-8-sig').split("code=r'''")[1].split("'''")[0]
rule=(t/'CanalRule.cs.txt').read_text(encoding='utf-8-sig').replace('static void','void')
if stage=='Pilot':rule=rule.replace('100f : k == 1 ? 155f : 220f','60f : k == 1 ? 110f : 180f')
setup=r'''
 var plans88=new List<string>{"group\tkey\tsize\told\trevised\tmirrors"};
 var edits88=new List<int>();
 string Range88(int i,LOD[] levels)=>string.Join(" ",levels.Select(l=>sizes[i]/l.screenRelativeTransitionHeight));
 for(int i=0;i<pool.Length;i++){
  var lv=members[i];if(lv.Length!=3)continue;
  if($PILOT&&i!=2921)continue;
  var revised=lv.ToArray();
  ProtectCanals(revised,centersLocal[i],sizes[i]);
  if(Range88(i,lv)==Range88(i,revised))continue;
  plans88.Add(string.Join("\t",i,pool[i].name,sizes[i],Range88(i,lv),Range88(i,revised),copyGroups[i].Length));
  edits88.Add(i);
  if(copyGroups[i].Length!=0)throw new Exception("Inspect mirror "+i);
  if(!($LIVE)){
   var g=pool[i];var p=g.localReferencePoint;float extent=g.size;
   restoredLevels.Add(g,lv);members[i]=revised;g.SetLODs(revised);g.size=extent;g.localReferencePoint=p;
  }
 }
 System.IO.File.WriteAllLines(outdir+"Transitions.tsv",plans88);
'''
if stage=='Final':
 setup=r'''
 var edits88=new List<int>{2918,2919,2920,2921,2922};
 '''
ref=ref.replace('var ids77=new[]{$GROUPS};','var ids77=edits88.ToArray();')
ref=ref.replace('if(!levels77[0].renderers.Any(r=>r&&r.name.StartsWith("Bloom Lace stair mantle ")))','if(idx<2918||idx>2922)')
ref=ref[:ref.index('  if(idx==1663)')]+r'''
  for(int k=0;k<levels77.Length;k++){
   var limit=levels77[k].screenRelativeTransitionHeight;
   if(limit<=0)continue;
   float distance=sizes[idx]/limit/(2*Mathf.Tan(57.5f*Mathf.Deg2Rad));
   foreach(int side in new[]{$SIDES}){
    float h=side==0?1.28f:side==1?3.4f:side==2?14.8f:side==3?1.75f:side==4?7.2f:side==5?5.1f:side==6?1f:9.8f;
    float angle=new float[]{0,90,141,225,289,36,197,253}[side];
    var dir=Quaternion.AngleAxis(angle,Vector3.up)*Vector3.forward;
    Vector3 at77=origin77+dir*Mathf.Sqrt(Mathf.Max(.01f,distance*distance-(origin77.y-h)*(origin77.y-h)));
    at77.y=h;
    var label77="S"+idx+"L"+k+"V"+side;
    aim(new[]{label77,at77.x.ToString(),at77.y.ToString(),at77.z.ToString(),origin77.x.ToString(),origin77.y.ToString(),origin77.z.ToString(),"115","False"},shot);
    foreach(var kv in old77)kv.Key.size=kv.Value/QualitySettings.lodBias;
    Compare77(label77,k,side==0||side==3);
   }
  }
  System.IO.File.WriteAllLines(outdir+"Models.tsv",sheet77);
  System.IO.File.WriteAllLines(outdir+"Views.tsv",scores77);
 }
 }finally{
  ResetLevels();foreach(var kv in old77)kv.Key.size=kv.Value;
  cb77.Release();UnityEngine.Object.DestroyImmediate(ink77);UnityEngine.Object.DestroyImmediate(shader77);
 }
'''
ref=ref.replace('if(keep||d>500)','if(keep||d>120)').replace('$SIDES',{'Pilot':'3,4,5','Check':'3,4,5','Reserve':'0,1,2','Final':'0,1,2,3,4,5,6,7'}[stage])
code=rule+setup.replace('$PILOT',str(stage in ('Pilot','Check')).lower()).replace('$LIVE','false')+ref
if stage=='Final':
 code+=s[a:b].replace('"RCloth7","RCloth15"','"RCloth7","RCloth15","RShore76","WShore39","WCloth32","WCrane20"')
tag='Canal'+stage
(o/(tag+'.cs.txt')).write_text((s[:a]+code+s[b:]).replace('WalkProfiles',tag),encoding='utf8')
