"""Challenge the production LOD distances while holding the projected image constant."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
tag=sys.argv[1]
assert tag in ('Low','Medium','Retest','Cross','Both','Proof')
# Historical reproduction on the pre-change a110ca3b build, after far_side.py.
# The stable regression runner for the installed version is WalkProfiles.cs.txt.
assert not (O/('Widen'+tag+'.txt')).exists(), 'Choose a fresh output workspace.'
s=(O/'FarSideWalk.cs.txt').read_text(encoding='utf-8-sig')
assert (T/'Evidence/FarSide/Walk/Eyes.tsv').read_bytes()==(O/'FarSideWalk/Eyes.tsv').read_bytes()
i=s.index(' bool hdr7=cam.allowHDR')
j=s.index(' int[] oldLevels=null;',i)
p=s.index('   if(new[]{"WStair38"',j)
q=s.index('   moves.Add(',p)
end=s.index(' }finally{foreach(var entry7 in restoredLevels)',q)
body=r'''
 var adjusted71=new Dictionary<LODGroup,float>();
 var before71=QualitySettings.lodBias;
 bool home71=$HOME;
 float bias71=$BIAS;
 float effective71=bias71/before71;
 try{
  foreach(var g in pool.Concat(mirrors.Values).Distinct()){
   adjusted71.Add(g,g.size);
   g.size*=effective71;
  }
  for(int i=0;i<pool.Length;i++)sizes[i]*=effective71;
  var audit71=new List<string>{"native\trequested\tgroups\tfov\theight\tyaw"};
  float fov71=home71?98f:106f;float dh71=home71?.53f:-.18f;
  float yaw71=home71?-27:24;
  audit71.Add(string.Join("\t",before71,bias71,adjusted71.Count,fov71,dh71,yaw71));
  System.IO.File.WriteAllLines(outdir+"Profile.tsv",audit71);
  foreach(string line in System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/FarSide/Walk/Eyes.tsv")){
   var a=line.Split('\t');if(!a[0].StartsWith(home71?"R":"W"))continue;
   var pt=new Vector3(float.Parse(a[1]),float.Parse(a[2]),float.Parse(a[3]));
   var focus=new Vector3(float.Parse(a[4]),float.Parse(a[5]),float.Parse(a[6]));
   var dir71=(focus-pt).normalized;
   var side71=Vector3.Cross(Vector3.up,dir71).normalized;
   pt+=Vector3.up*dh71+side71*(home71?-.16f:.11f);
   focus=pt+Quaternion.AngleAxis(yaw71,Vector3.up)*dir71*18f;
   paths.Add(string.Join("\t",a[0],pt.x,pt.y,pt.z,focus.x,focus.y,focus.z,fov71,a[8]));
  }
  System.IO.File.WriteAllLines(outdir+"Eyes.tsv",paths);
'''
finish=r'''
 }finally{foreach(var kv in adjusted71)kv.Key.size=kv.Value;}
 if(adjusted71.Any(x=>x.Key.size!=x.Value)||QualitySettings.lodBias!=before71)throw new Exception("LOD restore");
'''
test=body+s[j:p]+'''   if(score>120||restoredScore>0||new[]{"WBend3","WBend10","WBend2","WYera12","WCloth26","WCloth12","WCloth71","WQuay17","WQuay23","WQuay25","WShore5"}.Contains(key)){Save(current,key+"Auto");Save(before,key+"Prior");}
'''+s[q:end]+finish
if tag not in ['Low','Medium']:
 code=r'''bool EdgeCoverage(LOD[] levels, Vector3 center, float size)
{
    if (levels.Length < 2 || levels.Length > 3) return false;
    float reach = 0;
    bool frontage = false;
    foreach (var part in levels[0].renderers)
    {
        if (!part) continue;
        string feature = part.name;
        if (!(feature == "Pilo - lantern rail" || feature == "Mero - tide lanterns" ||
              feature == "Pinu - inspection boards and incline" || feature == "Pinu - lantern walk" ||
              feature == "Naku - drying net and window bays" || feature == "Teku - sealed tunnel" ||
              feature.StartsWith("Vela - canal stalls", StringComparison.Ordinal) ||
              feature.StartsWith("Cantor Guard ", StringComparison.Ordinal) ||
              feature.StartsWith("Fen Flag bed ", StringComparison.Ordinal) ||
              feature.Contains(" meridian "))) continue;
        if (feature == "Naku - drying net and window bays" || feature == "Teku - sealed tunnel") frontage = true;
        var box = part.bounds;
        Vector3 d = box.center - center;
        var corner = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
        reach = Mathf.Max(reach, corner.magnitude);
    }
    if (reach <= 0) return false;
    float limit = (reach + (frontage ? 36f : 10f)) * 2.98f;
    for (int j = 0; j < levels.Length; j++)
    {
        levels[j].screenRelativeTransitionHeight = Mathf.Min(levels[j].screenRelativeTransitionHeight, size / limit);
        limit = Mathf.Max(limit + 54f, 1.04f * size / Mathf.Max(0.00001f, levels[j].screenRelativeTransitionHeight));
    }
    return true;
}'''
 if tag=='Both':
  code=code.replace('(reach + (frontage ? 36f : 10f))','(reach + 10f)').replace('limit + 54f','limit + (frontage && j == 0 ? 116f : 54f)')
 if tag=='Retest':
  code=r'''bool EdgeCoverage(LOD[] levels, Vector3 center, float size)
{
    if (levels.Length < 2 || levels.Length > 3) return false;
    float reach = 0;
    foreach (var part in levels[0].renderers)
    {
        if (!part) continue;
        string feature = part.name;
        if (!(feature == "Pilo - lantern rail" || feature == "Mero - tide lanterns" ||
              feature == "Pinu - inspection boards and incline" || feature == "Mero - copper handrails" ||
              feature.StartsWith("Naku - drying net", StringComparison.Ordinal) ||
              feature.StartsWith("Vela - canal stalls", StringComparison.Ordinal) ||
              feature.StartsWith("Cantor Guard ", StringComparison.Ordinal) ||
              feature.StartsWith("Fen Flag bed ", StringComparison.Ordinal) ||
              feature.Contains(" meridian "))) continue;
        var box = part.bounds;
        Vector3 d = box.center - center;
        var corner = new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)) + box.extents;
        reach = Mathf.Max(reach, corner.magnitude);
    }
    if (reach <= 0) return false;
    float limit = (reach + 10f) * 2.98f;
    for (int j = 0; j < levels.Length; j++)
    {
        levels[j].screenRelativeTransitionHeight = Mathf.Min(levels[j].screenRelativeTransitionHeight, size / limit);
        limit = Mathf.Max(limit + 54f, 1.04f * size / Mathf.Max(0.00001f, levels[j].screenRelativeTransitionHeight));
    }
    return true;
}'''
 replace=r'''  $CODE
  var protect73=new List<string>();
  for(int i=0;i<pool.Length;i++){
   var lv=members[i].ToArray();
   if(!EdgeCoverage(lv,centersLocal[i],sizes[i]/effective71))continue;
   protect73.Add(string.Join("\t",i,pool[i].name,string.Join(" ",members[i].Select(l=>sizes[i]/effective71/l.screenRelativeTransitionHeight)),string.Join(" ",lv.Select(l=>sizes[i]/effective71/l.screenRelativeTransitionHeight))));
   foreach(var g in copyGroups[i].Concat(new[]{pool[i]}).Distinct()){
    var arr=g.GetLODs();if(arr.Length!=lv.Length)throw new Exception("Mirror count");
    if(!restoredLevels.ContainsKey(g))restoredLevels.Add(g,g.GetLODs());
    var sz=g.size;var pt=g.localReferencePoint;
    for(int m=0;m<arr.Length;m++)arr[m].screenRelativeTransitionHeight=lv[m].screenRelativeTransitionHeight;
    g.SetLODs(arr);g.size=sz;g.localReferencePoint=pt;
   }
   members[i]=pool[i].GetLODs();
  }
  System.IO.File.WriteAllLines(outdir+"Changes.tsv",protect73);
'''
 test=test.replace('  var audit71',replace.replace('$CODE',code)+'  var audit71')
test=test.replace('$HOME',str(tag in ['Medium','Cross','Reverse']).lower()).replace('$BIAS','1.5f' if tag in ('Medium','Cross') else '1f')
s=(s[:i]+test+s[end:]).replace('FarSideWalk','Widen'+tag)
(O/('Widen'+tag+'.cs.txt')).write_text(s,encoding='utf8')
