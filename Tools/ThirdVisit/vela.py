"""Vela waterfront comparisons. Requires the original BelowDeckFinalWalk template."""
from pathlib import Path
o=Path(__file__).resolve().parent/'Output'
base=(o/'BelowDeckFinalWalk.cs.txt').read_text(encoding='utf-8-sig')
intro=base[:base.index(' var roster=new List<string>')]
end=base[base.index(' }finally{foreach(var entry7 in restoredLevels)'):]
def emit(tag,body):
    (o/(tag+'.cs.txt')).write_text(body.replace('BelowDeckFinalWalk',tag),encoding='utf8')
emit('VelaPilot',intro+r'''
 var trial61=new List<string>{"angle\tspan\tpiece\ttriangles\tchanged\tresidual\tshown"};
 var lst61=new List<string>{"piece\tclose\tmiddle\tsame_matrix\tsame_material\tstatic\tcopy\tlightmapA\tlightmapB"};
 var get61=skyType.GetMethod("LongMembers",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
 var lev61=members[2650];
 var f61=lev61[0].renderers;var m61=lev61[1].renderers;
 if(f61[0].name!="Vela - winding stair 1"||m61.Length!=f61.Length)throw new Exception("pilot roster");
 var close61=f61.Select(r=>r.GetComponent<MeshFilter>().sharedMesh).ToArray();
 var mids61=m61.Select(r=>r.GetComponent<MeshFilter>()).ToArray();
 var normal61=mids61.Select(f=>f.sharedMesh).ToArray();
 long Count61(Mesh m)=>m.GetIndexCount(0)/3;
 for(int j=0;j<f61.Length;j++){
  var a=f61[j];var b=m61[j];
  lst61.Add(string.Join("\t",a.name,Count61(close61[j]),Count61(normal61[j]),a.localToWorldMatrix==b.localToWorldMatrix,a.sharedMaterial==b.sharedMaterial,b.isPartOfStaticBatch,b!=Shown(b),a.lightmapIndex,b.lightmapIndex));
 }
 System.IO.File.WriteAllLines(outdir+"Objects.tsv",lst61);
 var temp61=new List<Mesh>();
 try{
 var poses61=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/ShoalSavedReturn/Eyes.tsv");
 for(int ix=0;ix<4;ix++){
  string label61="v"+ix;
  if(ix==0)aim(poses61.First(x=>x.StartsWith("Yera16\t")).Split('\t'),shot);
  else{
   var axis61=Quaternion.Euler(new[]{0,3,-5,8}[ix],new[]{0,42,-40,117}[ix],0)*Vector3.forward;
   cam.fieldOfView=new[]{104,104,80,112}[ix];cam.targetTexture=shot;cam.aspect=16f/9;
   float radius61=sizes[2650]/lev61[0].screenRelativeTransitionHeight*(ix==3?1f:2f)/(2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
   host.transform.position=centersLocal[2650]+axis61*radius61;host.transform.LookAt(centersLocal[2650]);
  }
  ready=false;set(host.transform.position,label61);
  OverrideLevel(2650,0);cam.Render();var ref61=Snap();ResetLevels();
  OverrideLevel(2650,-1);var off61=Snap();ResetLevels();
  OverrideLevel(2650,1);var reg61=Snap();
  Save(ref61,label61+"a");Save(reg61,label61+"b");
  int visible61=Diff(ref61,off61);
  trial61.Add(string.Join("\t",ix,-1,"all",normal61.Sum(Count61),0,Diff(ref61,reg61),visible61));
  foreach(float span61 in new[]{0f,.22f,.42f,.66f,1f}){
   var candidates61=new Mesh[f61.Length];
   for(int j=0;j<f61.Length;j++){
    var mesh61=close61[j];var a=f61[j];var b=m61[j];
    if(a.localToWorldMatrix!=b.localToWorldMatrix||b.isPartOfStaticBatch||Shown(b)!=b)throw new Exception("incompatible "+a.name);
    if(span61>0f){
     var tri61=(int[])get61.Invoke(null,new object[]{mesh61,a.localToWorldMatrix,span61});
     mesh61=UnityEngine.Object.Instantiate(mesh61);temp61.Add(mesh61);
     mesh61.triangles=tri61;
    }
    candidates61[j]=mesh61;mids61[j].sharedMesh=mesh61;
    if(span61==0f||ix==0){
     var y61=Snap();
     trial61.Add(string.Join("\t",ix,span61,a.name,Count61(mesh61),Diff(y61,reg61),Diff(y61,ref61),visible61));
    }
    mids61[j].sharedMesh=normal61[j];
   }
   for(int j=0;j<mids61.Length;j++)mids61[j].sharedMesh=candidates61[j];
   var z61=Snap();
   trial61.Add(string.Join("\t",ix,span61,"all",candidates61.Sum(Count61),Diff(reg61,z61),Diff(ref61,z61),visible61));
   for(int j=0;j<mids61.Length;j++)mids61[j].sharedMesh=normal61[j];
   foreach(var q in temp61)UnityEngine.Object.DestroyImmediate(q);temp61.Clear();
  }
  ResetLevels();
  System.IO.File.WriteAllLines(outdir+"Trial.tsv",trial61);
 }
 }finally{
  ResetLevels();
  for(int j=0;j<mids61.Length;j++)mids61[j].sharedMesh=normal61[j];
  foreach(var q in temp61)UnityEngine.Object.DestroyImmediate(q);
 }
'''+end)
# Use paired cameras on the existing route plus new bearings. The same poses
# are used both ways. Match the water-level walk even at wide FOV.
compare=r'''
 var measured61=new List<string>{"bank\tcut\tangle\tbias\tfov\tdistance\tshown\tchanged\trepeat\tx\ty\tz"};
 var rows61=new List<string>{"bank\tlevel\tname\tmaterial\tmesh\tvertex\ttriangles\tmin\tmax\tbatch\tcopy"};
 var stock61=outdir.Contains("Final")?System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/VelaStock/Angles.tsv").Skip(1).Select(z=>z.Split('\t')).ToDictionary(z=>z[0]+"-"+z[1]+"-"+z[2]):null;
 var ids61=new[]{2650,2651,2343,2344};
 try{
  foreach(int i in ids61){
   var l61=members[i];var pivot61=centersLocal[i];
   if(!l61[0].renderers.Any(r=>r.name.StartsWith("Vela - ")))throw new Exception("roster");
   for(int k=0;k<l61.Length;k++){
    foreach(var r in l61[k].renderers){
     var mm=r.GetComponent<MeshFilter>().sharedMesh;
     rows61.Add(string.Join("\t",i,k,r.name,r.sharedMaterial.name,mm.name,mm.vertexCount,mm.GetIndexCount(0)/3,r.bounds.min.ToString("F4"),r.bounds.max.ToString("F4"),r.isPartOfStaticBatch,Shown(r)!=r));
    }
    for(int test61=0;test61<(stock61==null?13:26);test61++){
     int d=test61%13;
     var width61=new[]{104,80,112,100,76,86,102,74,85,110,89,91,96}[d];
     var bias61=new[]{2,2,1,2,2,1.5f,1,2,1.5f,1,2,1,2}[d];
     float radius61=sizes[i]/l61[k].screenRelativeTransitionHeight*bias61/(2*Mathf.Tan(width61*Mathf.Deg2Rad*.5f));
     if(test61>=13)radius61=float.Parse(stock61[i+"-"+k+"-"+d][5]);
     var view61=Quaternion.Euler(0,new[]{42,-40,117,177,-132,10,69,97,151,209,269,315,196}[d],0)*Vector3.forward;
     float dy61=Mathf.Clamp(new[]{1.8f,5.7f,1.62f,2.4f,6.5f,12,2.8f,1.55f,16,4,2.1f,7,5.1f}[d]-pivot61.y,-radius61*.8f,radius61*.8f);
     var point61=pivot61+dy61*Vector3.up+view61*Mathf.Sqrt(radius61*radius61-dy61*dy61);
     cam.fieldOfView=width61;cam.targetTexture=shot;cam.aspect=16f/9;
     host.transform.position=point61;host.transform.LookAt(pivot61);
     string name61="V"+i+"L"+k+"D"+test61;
     ready=false;set(point61,name61);
     OverrideLevel(i,k);cam.Render();var a61=Snap();var repeat61=Diff(a61,Snap());ResetLevels();
     OverrideLevel(i,-1);var off61=Snap();ResetLevels();
     Color32[] b61=off61;
     if(k+1<l61.Length){OverrideLevel(i,k+1);b61=Snap();ResetLevels();}
     int delta61=Diff(a61,b61);
     measured61.Add(string.Join("\t",i,k,test61,bias61,width61,radius61,Diff(a61,off61),delta61,repeat61,point61.x,point61.y,point61.z));
     if(d==3||d==6||delta61>120){Save(a61,name61+"a");Save(b61,name61+"b");}
    }
   }
   System.IO.File.WriteAllLines(outdir+"Angles.tsv",measured61);
   System.IO.File.WriteAllLines(outdir+"Members.tsv",rows61);
  }
 }finally{ResetLevels();}
'''
for x in ('Stock','Final'):
    emit('Vela'+x,intro+compare+end)
emit('VelaWalk',base.replace('||score>120','||new[]{"RYera16","RYera20","WYera13"}.Contains(key)||score>120'))

# The original headings are rerun both at the old positions and at the
# new distances. Seven reserved headings use only the actual new handoff.
reserve=compare.replace('outdir.Contains("Final")','true').replace('stock61==null?13:26','33').replace(
    'int d=test61%13;', 'int d=test61>=26?test61-13:test61%13;').replace(
    'if(test61>=13)radius61=', 'if(test61>=13&&test61<26)radius61=')
for x,extra in [
 ('110,89,91,96','112,103,82,96,106,75,86'),
 ('1.5f,1,2,1,2','1,1,2,1.5f,1,2,1'),
 ('269,315,196','7,62,128,164,222,253,304'),
 ('4,2.1f,7,5.1f','2.75f,4.45f,8.1f,1.87f,6.6f,9,1.5f')]:
 assert reserve.count(x+'}[d]')==1
 reserve=reserve.replace(x+'}[d]',x+','+extra+'}[d]')
reserve=reserve.replace('if(d==3||d==6||delta61>120)','if(d==3||d==6||d==13||d==17||delta61>120)')
emit('VelaReach',intro+reserve+end)

# Reuse the exact frozen trial inputs when replaying on a different computer.
# Never overwrite a fresh set of original measurements.
import shutil
store=o.parent/'Evidence/Vela'
for tag in ('Pilot','Stock','Final'):
    src=store/tag
    dest=o/('Vela'+tag)
    if not src.is_dir() or dest.exists():continue
    shutil.copytree(src,dest)
    if not dest.with_suffix('.txt').exists():
        shutil.copyfile(src.with_suffix('.txt'),dest.with_suffix('.txt'))

