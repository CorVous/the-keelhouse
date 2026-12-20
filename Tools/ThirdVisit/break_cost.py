"""Compare temporary omissions and controls on actual desktop turns. No scene writes."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
base=(o/'LintelD.cs.txt').read_text(encoding='utf-8-sig')
walk=(o/'LintelWalk.cs.txt').read_text(encoding='utf-8-sig')
s=base[:base.index(' {\n  results.Clear();')]
s+=(t/'Costs'/'Turn.cs.txt').read_text(encoding='utf-8-sig')
s+=walk[walk.index(' var pool=scene.'):walk.index(' var savedLayers=')]
s+=walk[walk.index(' var members=pool.'):walk.index(' int[] Compute(')]
s+=r'''
 var log32=new List<string>{"site\tcategory\tdistrict\tmaterial\tmesh\tfaces\tvertices\tdistance\tnearest"};
 var deltas32=new List<string>{"site\tmode\tpdiff60"};
 int[] watched32={314,316,318,319};
 var groups32=new HashSet<int>{2363,2364,2745,2751};
 var target32=new HashSet<Renderer>();
 foreach(int i in groups32)
 foreach(var l in members[i].Skip(1))
 foreach(var r in l.renderers)
    if(r.name.StartsWith("Long view ")||r.name.StartsWith("Court 13")||r.name.StartsWith("Court 15")||r.name.StartsWith("Court 17")||r.name=="Horizon detail")target32.Add(Shown(r));
 foreach(int i in watched32)target32.Add(distant[i]);
 if(pool.Length!=4124||target32.Count!=12)throw new Exception("Target count "+target32.Count);
 var sites32=new[]{"Pier","Right","ReverseCrest","Arc","LineSound","Rain"};
 var modes32=new[]{"Profiles","Districts","Heavy","Middle"};
 try{
 foreach(var site32 in sites32){
   Ready(site32);
   var planes32=GeometryUtility.CalculateFrustumPlanes(cam);
   var sets32=modes32.ToDictionary(k=>k,k=>new HashSet<Renderer>());
   float f32=QualitySettings.lodBias/(2*Mathf.Tan(Mathf.Deg2Rad*.5f*cam.fieldOfView));
   sets32["Profiles"].UnionWith(target32);
   void Track32(Renderer r,string cat,int i){
     if(!r.enabled||r.forceRenderingOff)return;
     var mesh=r.GetComponent<MeshFilter>().sharedMesh;
     int faces=(int)mesh.GetIndexCount(0)/3;
     if(cat=="far"){
       sets32["Districts"].Add(r);
       if(faces>24000)sets32["Heavy"].Add(r);
     }else if(cat=="middle")sets32["Middle"].Add(r);
     if(!GeometryUtility.TestPlanesAABB(planes32,r.bounds))return;
     log32.Add(string.Join("\t",site32,target32.Contains(r)?"profile."+cat:cat,i,r.sharedMaterial.name,mesh.name,faces,mesh.vertexCount,Vector3.Distance(host.transform.position,r.bounds.center),Mathf.Sqrt(r.bounds.SqrDistance(host.transform.position))));
   }
   for(int i=0;i<distant.Length;i++)Track32(distant[i],"far",i);
   for(int i=0;i<members.Length;i++){
    float d=Vector3.Distance(host.transform.position,centersLocal[i])/f32;
    int k=Array.FindIndex(members[i],l=>d*l.screenRelativeTransitionHeight<=sizes[i]);
    if(k>=0)foreach(var r in members[i][k].renderers)if(r)Track32(Shown(r),k==0?"near":"middle",i);
   }
   void Pick32(string mode){
    ResetLevels();
    if(!sets32.TryGetValue(mode,out var set32))return;
    foreach(var r in set32){oldOff[r]=r.forceRenderingOff;r.forceRenderingOff=true;}
   }
   Color32[] control32=null;
   foreach(string trial32 in new[]{"Normal","Profiles","Districts","Heavy","Middle","Repeat"}){
    Pick32(trial32);
    SaveFrame(site32+trial32);
    var rgb32=pic.GetPixels32();if(control32==null)control32=rgb32;
    int diff32=0;
    for(int i=0;i<rgb32.Length;i++){
     var a=rgb32[i];var b=control32[i];
     if(Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b)>60)diff32++;
    }
    deltas32.Add(string.Join("\t",site32,trial32,diff32));
   }
   for(int k=0;k<4;k++){
    var order=new[]{"Normal"}.Concat(modes32.Skip(k)).Concat(modes32.Take(k)).Concat(new[]{"Repeat"});
    foreach(var trial32 in order){Pick32(trial32);Measure(site32,trial32,k,46);}
   }
   ResetLevels();
   System.IO.File.WriteAllLines(outdir+"Sight.tsv",log32);
   System.IO.File.WriteAllLines(outdir+"Differences.tsv",deltas32);
   System.IO.File.WriteAllLines(outdir+"Intervals.tsv",results);
 }
 }finally{ResetLevels();}
'''
s+=base[base.index(' }finally{scope?.Dispose()'):]
s=s.replace('Tools/Visit/Output/bench/Output/LintelD','Tools/ThirdVisit/Output/BreakCost')
(o/'BreakCost.cs.txt').write_text(s,encoding='utf8')

