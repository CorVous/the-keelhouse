"""Inspect automatic transitions with the installed ShoreWalk generation path and a fixed eye."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(f):return f.read_text(encoding='utf-8-sig')
base=read(o/'VeilWalkD.cs.txt')
walk=read(t/'WalkProfiles.cs.txt')
head=base[:base.index(' {\n  results.Clear();')].replace('1920,1080','960,540')
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
setup=walk[walk.index(' var pool=scene.'):walk.index(' var savedLayers=')]+walk[walk.index(' var members=pool.'):walk.index(' var roster=new List<string>();var cuts=')]
tag=sys.argv[1]
assert tag in ('SamphireFirst','SamphireRange','SamphireSaved','SamphireHold','SamphireLine','SamphireQuarter')
probe=r'''
 int reed112=Array.FindIndex(pool,g=>g.name=="Long view 1046");
 if(reed112!=2967||members[reed112][0].renderers[0].name!="12 Samphire and reed")throw new Exception("Reed index "+reed112);
 var roster112=new List<string>{"id\tgroup\tlevel\traw\tshown\tmaterial\tmesh\tfaces\tvertex\tbatch\tmirror\tdistrict\tcenter\tsize\tpivot\tthreshold\tenabled\toff"};
 int district112(Renderer r){
   int idx=Array.IndexOf(details,r);
   return idx<0?-1:Array.FindIndex(starts,k=>k>idx)-1;
 }
 int[] family112=new[]{181,182,183,184,185,186,187,188,189,2443,2966,2967,2968,2969,2970};
 foreach(int id in family112){
  for(int k=0;k<members[id].Length;k++)foreach(var raw in members[id][k].renderers){
   var sr=Shown(raw);var mesh=sr.GetComponent<MeshFilter>().sharedMesh;
   roster112.Add(string.Join("\t",id,pool[id].name,k,raw.name,sr.name,sr.sharedMaterial.name,mesh.name,mesh.GetIndexCount(sr.isPartOfStaticBatch?((MeshRenderer)sr).subMeshStartIndex:0)/3,mesh.vertexCount,sr.isPartOfStaticBatch,mirrors.ContainsKey(sr),district112(sr),sr.bounds.center.ToString("F3"),sr.bounds.size.ToString("F3"),centersLocal[id].ToString("F3"),sizes[id]/members[id][k].screenRelativeTransitionHeight,sr.enabled,sr.forceRenderingOff));
  }
 }
 System.IO.File.WriteAllLines(outdir+"Inventory.tsv",roster112);
 var reedMeshes112=new HashSet<Mesh>(members[reed112].SelectMany(l=>l.renderers).Select(r=>r.GetComponent<MeshFilter>().sharedMesh));
 var usage112=renderers.Where(r=>reedMeshes112.Contains(r.GetComponent<MeshFilter>().sharedMesh)).Select(r=>string.Join("\t",r.name,r.GetComponent<MeshFilter>().sharedMesh.name,r.bounds,district112(r))).ToArray();
 System.IO.File.WriteAllLines(outdir+"Users.tsv",usage112);
 var scores112=new List<string>{"name\tid\trequested\tfov\teye\ttarget\ta\tb\tchoice\tbetween\tvisible_a\tvisible_b\tauto_a\tauto_b\tauto_empty\tredraw\tminX\tminY\tmaxX\tmaxY\tswapped"};
 var size112=pool.Concat(mirrors.Values).Distinct().ToDictionary(g=>g,g=>g.size);
 var original112=sizes.ToArray();
 void Bias112(float bias){
  float fac=bias/QualitySettings.lodBias;
  foreach(var kv in size112)kv.Key.size=kv.Value*fac;
  for(int i=0;i<sizes.Length;i++)sizes[i]=original112[i]*fac;
 }
 void file112(string path,Color32[] rgb){
  pic.SetPixels32(rgb);pic.Apply(false);
  System.IO.File.WriteAllBytes(outdir+path+".png",pic.EncodeToPNG());
 }
 void View112(int id,string key,Vector3 eye,Vector3 target,float fov,float bias,int left,int right,bool save){
   host.transform.position=eye;host.transform.LookAt(target);cam.fieldOfView=fov;cam.aspect=16f/9;cam.targetTexture=shot;
   ready=false;set(eye,key);
   int choice=Compute(eye)[id];
   cam.Render();var automatic=Snap();
   Color32[] Hold(int k){OverrideLevel(id,k);var buf=Snap();ResetLevels();return buf;}
   var off=Hold(-1);
   var a=left<0?off:Hold(left);
   var b=right<0?off:Hold(right);
   var repeat=Snap();
   int score=Diff(a,b);
   int minX=960,minY=540,maxX=-1,maxY=-1;
   for(int i=0;i<a.Length;i++){
    if(Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b)<=60)continue;
    int x=i%960,y=539-i/960;
    minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);
   }
   var districtList=members[id].SelectMany(l=>l.renderers).Select(r=>district112(Shown(r))).Where(j=>j>=0&&distant[j].enabled).Distinct().ToArray();
   scores112.Add(string.Join("\t",key,id,bias,fov,eye.ToString("F4"),target.ToString("F4"),left,right,choice,score,Diff(a,off),Diff(b,off),Diff(automatic,a),Diff(automatic,b),Diff(automatic,off),Diff(automatic,repeat),minX,minY,maxX,maxY,string.Join(" ",districtList)));
   if(save||score>120){
    file112(key+"A",a);file112(key+"B",b);
    if(save){file112(key+"Off",off);file112(key+"Live",automatic);}
   }
 }
 var tests112=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Platform/PlatformFinal/High/Eyes.tsv").Select(l=>l.Split('\t')).ToArray();
 try{
   @WORK@
   System.IO.File.WriteAllLines(outdir+"Angles.tsv",scores112);
 }finally{
   ResetLevels();foreach(var kv in size112)kv.Key.size=kv.Value;
 }
 if(size112.Any(kv=>kv.Key.size!=kv.Value))throw new Exception("Restore sizes");
'''
first=r'''
  Bias112(2f);
  foreach(var v in tests112.Where(v=>v[0]=="WQuay7"||v[0]=="WQuay8"||v[0]=="WQuay9")){
    aim(v,shot);var eye=host.transform.position;var look=eye+host.transform.forward*25f;
    View112(reed112,v[0],eye,look,84,2,1,2,true);
    View112(reed112,v[0]+"Look",eye,new Vector3(70,4,-28),84,2,1,2,true);
  }
  foreach(var request in new[]{(bias:2f,fov:84f),(bias:1f,fov:106f)}){
   Bias112(request.bias);
   var id=reed112;var center=centersLocal[id];
   for(int k=0;k<members[id].Length;k++){
    float radius=sizes[id]*QualitySettings.lodBias/(2*Mathf.Tan(request.fov*.5f*Mathf.Deg2Rad)*members[id][k].screenRelativeTransitionHeight);
    foreach(float angle in new[]{0f,34f,116f,201f,260f}){
     var dir=Quaternion.AngleAxis(angle,Vector3.up)*Vector3.forward;
     var dy=Mathf.Clamp(1.63f-center.y,-.78f*radius,.78f*radius);
     var delta=dir*Mathf.Sqrt(radius*radius-dy*dy)+Vector3.up*dy;
     foreach(float side in new[]{.995f,1.005f}){
      string name="C"+(int)request.bias+"L"+k+"A"+(int)angle+(side<1?"In":"Out");
      View112(id,name,center+delta*side,center,request.fov,request.bias,k,k+1<members[id].Length?k+1:-1,angle==0&&side<1);
     }
    }
   }
  }
'''
body=first if tag=='SamphireFirst' else read(t/'Costs'/(tag+'.cs.txt'))
if tag in ('SamphireSaved','SamphireQuarter'):
 probe=probe.replace('189,2443,2966','189,2442,2443,2444,2445,2966')
 body=body.replace('@SWEEP@',read(t/'Costs/SamphireSweep.cs.txt'))
if tag=='SamphireHold':
 probe=read(t/'Costs/SamphireRules.cs.txt').replace('static void ProtectNursery','void ProtectNursery')+'\n'+probe.replace('189,2443,2966','189,2442,2443,2444,2445,2966')
 body=body.replace('@SWEEP@',read(t/'Costs/SamphireSweep.cs.txt'))
if tag=='SamphireLine':probe=probe.replace('if(save||score>120)','if(save||score>3000)')
code=(head+setup+probe.replace('@WORK@',body)+tail).replace('Tools/Visit/Output/bench/Output/VeilWalkD','Tools/ThirdVisit/Output/'+tag)
(o/(tag+'.cs.txt')).write_text(code,encoding='utf8')

