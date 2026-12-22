"""Use the identical walk and course. The original 18 controls own their reduced
copies. New slots reference existing reduced models and own only combined near meshes."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def prepare(s):
 assert s.count('int nSky=')==1
 s=s.replace('int nSky=',r'''if(previewSky.skylineFilters.Length!=18)throw new Exception("Unexpected original slots");
  skyType.GetMethod("PrepareBanks",methods).Invoke(null,new object[]{previewSky,batches});
  int nSky=''').replace('if(nSky!=18)','if(nSky!=32)')
 s=s.replace('if(!m.GetVertexAttributes().SequenceEqual(close.GetVertexAttributes())||m.bounds!=close.bounds||','if((j<18&&(!m.GetVertexAttributes().SequenceEqual(close.GetVertexAttributes())||m.bounds!=close.bounds))||')
 s=s.replace('int countSky=0,flagsSky=0,deltaSky=0;','int countSky=0,deltaSky=0;long flagsSky=0;').replace('flagsSky|=1<<j','flagsSky|=1L<<j')
 s=s.replace('previewSky.skylineFilters[j].sharedMesh=previewSky.skylineDetailed[j];',r'''if(j>=18){
     previewSky.skylineFilters[j].sharedMesh=previewSky.skylineReduced[j];
     var tmp48=previewSky.skylineDetailed[j];
     if(tmp48&&!EditorUtility.IsPersistent(tmp48)&&tmp48.name.EndsWith(" submerged"))UnityEngine.Object.DestroyImmediate(tmp48);
     continue;
    }
    previewSky.skylineFilters[j].sharedMesh=previewSky.skylineDetailed[j];''')
 assert 'var tmp48' in s and 'j<18&&' in s
 return s
def snippet(name,s):
 (o/('BelowDeckFinal'+name+'.cs.txt')).write_text(s.replace('Output/PileDiveWalk','Output/BelowDeckFinal'+name),encoding='utf8')
s=prepare((o/'PileDiveWalk.cs.txt').read_text(encoding='utf-8-sig'))
snippet('Walk',s)
import sys
tag=sys.argv[1] if len(sys.argv)>1 else 'BelowDeck'
assert tag in ('BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk')
course=o/(tag+'D.cs.txt')
if course.exists():
 d=course.read_text(encoding='utf-8-sig')
 if 'GetMethod("PrepareBanks"' not in d:
  d=prepare(d)
  if tag in ('TrussWalk','AbutWalk','AbutRepeat','AisleWalk'):
   from crossing_slots import crossings
   d=crossings(d)
  course.write_text(d,encoding='utf8')
verify=(t/'OffingVerify.cs.txt').read_text(encoding='utf-8-sig')
verify=verify[verify.index('  var testsSky'):verify.index('  foreach(var vSky in views)')]
check=r'''
  // Test the backing variables with real mesh/filter references. Never edit
  // static flags on live scene objects while running the comparison.
  var backup48=previewSky.skylineFilters;
  var cloned48=backup48.Select(f=>{
     var go=new GameObject("Temporary visual slot"){hideFlags=HideFlags.HideAndDontSave};
     go.transform.SetParent(root.transform,false);var temp=go.AddComponent<MeshFilter>();
     temp.sharedMesh=f.sharedMesh;GameObjectUtility.SetStaticEditorFlags(go,StaticEditorFlags.BatchingStatic);
     return temp;
  }).ToArray();
  try{
   previewSky.skylineFilters=cloned48;
   aspect.GetMethod("BindSkyline",methods).Invoke(null,new object[]{previewSky});
   if(cloned48.Any(f=>(GameObjectUtility.GetStaticEditorFlags(f.gameObject)&StaticEditorFlags.BatchingStatic)!=0))throw new Exception("Dynamic slot batched");
  }finally{previewSky.skylineFilters=backup48;}
  UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(previewSky);
  var ud48=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(previewSky);
  bool Sent48<T>(string key,T[] values)=>ud48.publicVariables.TryGetVariableValue(key,out T[] result48)&&values.SequenceEqual(result48);
  if(!Sent48("skylineFilters",backup48)||!Sent48("skylineDetailed",previewSky.skylineDetailed)||!Sent48("skylineReduced",previewSky.skylineReduced)||
     !Sent48("skylineDistricts",previewSky.skylineDistricts)||!Sent48("skylineEntry",previewSky.skylineEntry)||!Sent48("skylineExit",previewSky.skylineExit))throw new Exception("Profiles lost");
  var trace48=new List<string>{"id\tgroup\trole\tanchor\tinner\touter\tvertices\tindices\tnewbytes\tmin_margin\tmax_delta\toutside"};
  for(int si=18;si<nSky;si++){
   var f=backup48[si];var r=f.GetComponent<MeshRenderer>();var full=previewSky.skylineDetailed[si];
   if(Shown(r)!=r||r.isPartOfStaticBatch||r.GetComponent<Collider>()||!full||r.sharedMaterials.Length!=1)throw new Exception("Invalid slot");
   int id=Array.FindIndex(members,ll=>ll.Any(l=>l.renderers.Contains(r)));
   var ll48=members[id];
   int tier=Array.FindIndex(ll48,l=>l.renderers.Contains(r));
   var source48=ll48[0].renderers.Where(x=>tier==2||r.transform.parent==x.transform).ToArray();
   var basis48=centers[previewSky.skylineDistricts[si]];
   var u48=full.vertices;int z48=0,bad48=0;float err48=0,extent48=0;
   foreach(var x in source48){
     var src48=x.GetComponent<MeshFilter>().sharedMesh;var mat=x.localToWorldMatrix;var target=r.localToWorldMatrix;
     if(x.sharedMaterial!=r.sharedMaterial)throw new Exception("Material");
     foreach(var p in src48.vertices){
      Vector3 local=u48[z48++],world=mat.MultiplyPoint3x4(p);
      err48=Mathf.Max(err48,Vector3.Distance(world,target.MultiplyPoint3x4(local)));
      if((full.bounds.ClosestPoint(local)-local).sqrMagnitude>.00000004f)bad48++;
      extent48=Mathf.Max(extent48,Vector3.Distance(world,basis48));
     }
   }
   float a48=Mathf.Sqrt(previewSky.skylineEntry[si]),b48=Mathf.Sqrt(previewSky.skylineExit[si]);
   int raw48=full.name.EndsWith(" submerged")?full.vertexCount*Enumerable.Range(0,full.vertexBufferCount).Sum(z=>full.GetVertexBufferStride(z))+(int)full.GetIndexCount(0)*(full.indexFormat==UnityEngine.Rendering.IndexFormat.UInt32?4:2):0;
   trace48.Add(string.Join("\t",si,id,tier,previewSky.skylineDistricts[si],a48,b48,z48,full.GetIndexCount(0),raw48,a48-extent48,err48,bad48));
   if(z48!=full.vertexCount||bad48>0||err48>.0005f||a48-extent48<51.99f)throw new Exception(trace48.Last());
  }
  System.IO.File.WriteAllLines(outdir+"Geometry.tsv",trace48);
'''
def limited(extra):
 return s[:s.index(' var roster=new List<string>();var cuts=')]+extra+s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
snippet('Check',limited(check+verify))

dive=r'''
 var samples49=new List<string>{"site\tidx\tk\tfov\tbias\tdistance\tanchor\tactive\ttier\tvisible\told\tchange\treset\teye"};
 foreach(int idx in new[]{2929,2930,2931,2932,2933}){
  var lev=members[idx];var center=centersLocal[idx];
  var subset49=Enumerable.Range(18,14).Where(z=>lev.Skip(1).SelectMany(l=>l.renderers).Any(r=>r.GetComponent<MeshFilter>()==previewSky.skylineFilters[z])).ToArray();
  if(subset49.Length!=lev[0].renderers.Length+1)throw new Exception("Bank assignment");
  var first49=subset49[0];var base49=centers[previewSky.skylineDistricts[first49]];
  var edge49=lev[0].renderers.SelectMany(r=>{
    var mat=r.localToWorldMatrix;return r.GetComponent<MeshFilter>().sharedMesh.vertices.Select(v=>mat.MultiplyPoint3x4(v));
  }).OrderByDescending(p=>(p-base49).sqrMagnitude).First();
  var n49=Vector3.ProjectOnPlane(edge49-base49,Vector3.up).normalized;
  float inner49=Mathf.Sqrt(previewSky.skylineEntry[first49]),outer49=Mathf.Sqrt(previewSky.skylineExit[first49]);
  for(int j=0;j<16;j++)
  for(int k=0;k<6;k++){
    string name49=new[]{"Deep","Floor","Pier","OnDeck","Cross","Chute","Well","Beam","BiasOne","LowWall","LowChannel","MidRun","MidFloor","ToeLow","ToeMid","ToeHigh"}[j];
    float fov=new[]{84f,86f,80f,84f,92f,98f,105f,110f,112f,104f,93f,112f,98f,89f,99f,110f}[j];
    float bias=j<8?2f:(j<11||j==13)?1f:j==15?2f:1.5f;
    float f49=bias/(2*Mathf.Tan(fov*.5f*Mathf.Deg2Rad));
    float d=k<3?sizes[idx]*f49/lev[k].screenRelativeTransitionHeight:k==3?inner49-.25f:k==4?outer49+.25f:inner49-16f;
    var home49=k>=3?base49:center;
    float y=Mathf.Clamp(new[]{-3.6f,-21,-.22f,3f,-7f,-11f,-18f,-2.5f,-6.2f,-12.5f,-2.8f,-9f,-30f,-24f,-35f,-16f}[j]-home49.y,-.9f*d,.9f*d);
    float yaw=j==0?127+idx%7:new[]{0,285,60,155,302,239,171,344,189,27,115,315,79,264,47,132}[j]+idx%11;
    var dir49=k>=3?Quaternion.Euler(0,new[]{-17,17,8,-5,21,0,-12,-26,1,-7,11,8,-2,3,-4,14}[j],0)*n49:Quaternion.Euler(0,yaw,0)*Vector3.forward;
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov;
    host.transform.position=home49+Vector3.up*y+dir49*Mathf.Sqrt(d*d-y*y);
    host.transform.LookAt(k>=3?Vector3.Lerp(edge49,center,.28f):(j==2||j==3)?new Vector3(center.x,-.8f,center.z):center);
    var eye=host.transform.position;
    // For handoffs start far enough either side to force a real crossing
    // even with eight-metre motion sampling and 18 m hysteresis.
    if(k>=3){
      var prior49=base49+(eye-base49).normalized*(k!=4?outer49+20:inner49-20);
      for(int h=0;h<nSky;h++)driveSky(prior49);
    }
    ready=false;set(eye,name49);
    var choices49=subset49.Select(z=>previewSky.skylineFilters[z].sharedMesh).ToArray();
    int active49=subset49.Count(z=>previewSky.skylineFilters[z].sharedMesh==previewSky.skylineDetailed[z]);
    if(k>=3&&active49!=(k!=4?subset49.Length:0))throw new Exception("Handoff "+idx);
    int tier49=k<3?k:Array.FindIndex(lev,l=>sizes[idx]*f49>=Vector3.Distance(eye,center)*l.screenRelativeTransitionHeight);
    void Select49(int mode){
      for(int h=0;h<subset49.Length;h++){
        int z=subset49[h];previewSky.skylineFilters[z].sharedMesh=mode<0?choices49[h]:mode==1?previewSky.skylineDetailed[z]:previewSky.skylineReduced[z];
      }
    }
    Color32[] See49(int tier){ResetLevels();OverrideLevel(idx,tier);return Snap();}
    try{
     cam.Render();var a=See49(tier49);var blank=See49(-1);
     if(k>=3)Select49(k!=4?0:1);
     var b=See49(k<2?k+1:k==2?-1:tier49);
     int before49=0;
     if(k<2){
       Select49(0);var oldA=See49(tier49);var oldB=See49(tier49+1);before49=Diff(oldA,oldB);
       if(j==8&&k==0){Save(oldA,name49+idx+"oldA");Save(oldB,name49+idx+"oldB");}
     }
     Select49(-1);
     int score=Diff(a,b);
     samples49.Add(string.Join("\t",name49,idx,k,fov,bias,d,Vector3.Distance(eye,base49),active49,tier49,Diff(a,blank),before49,score,Diff(a,See49(tier49)),eye));
     if(score>60||j==8||j==10||j==0||j==12||j==13){
      Save(a,name49+idx+"K"+k+"a");Save(b,name49+idx+"K"+k+"b");
     }
    }finally{ResetLevels();Select49(-1);}
  }
 }
 System.IO.File.WriteAllLines(outdir+"Dives.tsv",samples49);
'''
import re
angles=[row.split(',') for row in re.findall(r'new\[\]\{([^}]+)\}\[j\]',dive)]
assert len(angles)==5 and all(len(row)==16 for row in angles)
snippet('Dives',limited(dive))

probe=r'''
 var probes50=new List<string>{"idx\tcase\tgap\tfov\tvisible\tcurrent\tauthored\tshelf\treset"};
 foreach(int idx in new[]{2931,2932}){
   var ll=members[idx];var end=ll[2].renderers.Single();
   var dst=end.GetComponent<MeshFilter>();int slot=Array.IndexOf(previewSky.skylineFilters,dst);
   var deep=previewSky.skylineDetailed[slot];var distant50=previewSky.skylineReduced[slot];
   var anchor=centers[previewSky.skylineDistricts[slot]];
   var point=ll[0].renderers.SelectMany(r=>{var T=r.localToWorldMatrix;return r.GetComponent<MeshFilter>().sharedMesh.vertices.Select(v=>T.MultiplyPoint3x4(v));}).OrderByDescending(v=>(v-anchor).sqrMagnitude).First();
   var radius=Mathf.Ceil(Vector3.Distance(point,anchor));
   Mesh Form50(bool authored){
    var parts=ll[1].renderers.Select(r=>{
      var filter=r.GetComponent<MeshFilter>();int j=Array.IndexOf(previewSky.skylineFilters,filter);
      return new CombineInstance{mesh=authored?baseMeshes50[filter]:previewSky.skylineReduced[j],transform=end.worldToLocalMatrix*r.localToWorldMatrix};}).ToArray();
    var result=new Mesh();meshes.Add(result);result.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;result.CombineMeshes(parts,true,true);return result;
   }
   var author=Form50(true);var shelf=Form50(false);
   foreach(int j in new[]{0,1,2})
   foreach(float gap in new[]{28f,40f,52f,64f,76f,88f,100f,115f}){
     var direction=Quaternion.Euler(0,new[]{-2f,-7f,4f}[j],0)*Vector3.ProjectOnPlane(point-anchor,Vector3.up).normalized;
     float h=new[]{-30f,-12.5f,-19f}[j]-anchor.y;
     float dist=radius+gap-.25f;
     host.transform.position=anchor+Vector3.up*h+direction*Mathf.Sqrt(dist*dist-h*h);
     cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=new[]{98f,104f,76f}[j];
     host.transform.LookAt(Vector3.Lerp(point,centersLocal[idx],.28f));
     ready=false;set(host.transform.position,"trial");var backup=dst.sharedMesh;
     Color32[] Pose50(Mesh mesh){
       ResetLevels();dst.sharedMesh=mesh;OverrideLevel(idx,2);return Snap();
     }
     try{
       cam.Render();var a=Pose50(deep);var b=Pose50(distant50);var c=Pose50(author);var d=Pose50(shelf);
       int reset=Diff(a,Pose50(deep));ResetLevels();OverrideLevel(idx,-1);var blank=Snap();
       probes50.Add(string.Join("\t",idx,j,gap,cam.fieldOfView,Diff(a,blank),Diff(a,b),Diff(a,c),Diff(a,d),reset));
       if(j==0&&gap==52f){Save(a,"Close"+idx);Save(b,"End"+idx);Save(c,"Authored"+idx);Save(d,"Shelf"+idx);}
     }finally{ResetLevels();dst.sharedMesh=backup;}
   }
 }
 System.IO.File.WriteAllLines(outdir+"Probe.tsv",probes50);
'''
snippet('Probe',limited(probe).replace(' IDisposable scope=null;', ' var baseMeshes50=gs.Where(g=>g.name=="Long view 1001"||g.name=="Long view 1002").SelectMany(g=>g.GetLODs()[1].renderers).Select(r=>r.GetComponent<MeshFilter>()).ToDictionary(f=>f,f=>f.sharedMesh);\n IDisposable scope=null;'))

# Sweep the driver's actual motion gate. No clock manipulation, serialized edits or changes to scene quality.
study=r'''
  var curves51=new List<string>{"idx\tmps\tfps\tphase\tentry\tlag\tcalls"};
'''
sweep=r'''
  var worst51=new float[4];
  for(int q=0;q<4;q++)for(int phase=0;phase<32;phase++){
    float speed=new[]{2.35f,2.35f,2.35f,3.2f}[q];
    float fps=new[]{90f,60f,30f,20f}[q];
    float step51=speed/fps;
    driveSky(base49+Vector3.up*500f);
    driveSky(base49);
    float pos=inner49+48+phase*.25f;
    driveSky(base49+n49*pos);
    if(subset49.Any(z=>previewSky.skylineFilters[z].sharedMesh!=previewSky.skylineReduced[z]))throw new Exception("Jump out");
    int ticks=0;
    while(pos>=inner49-48f){
     pos-=step51;ticks++;driveSky(base49+n49*pos);
     if(pos>=inner49)continue;
     bool all51=true;
     foreach(int z in subset49)if(previewSky.skylineFilters[z].sharedMesh!=previewSky.skylineDetailed[z])all51=false;
     if(all51)break;
    }
    if(pos<inner49-48f)throw new Exception("Failed to arrive");
    worst51[q]=Mathf.Max(worst51[q],inner49-pos);
    curves51.Add(string.Join("\t",idx,speed,fps,phase,inner49,inner49-pos,ticks));
  }
'''
swim=study+dive.replace('  for(int j=0;j<16;j++)',sweep+'  for(int j=0;j<16;j++)').replace('for(int k=0;k<6;k++){','for(int speed51=0;speed51<4;speed51++){ int k=5;')
swim=swim.replace('inner49-16f','inner49-worst51[speed51]').replace('name49,idx,k,fov','name49,idx,speed51,fov').replace('name49+idx+"K"+k','name49+idx+"S"+speed51')
swim=swim.replace('if(score>60||j==8||j==10||j==0||j==12||j==13)','if(score>60||(j==14&&speed51==2))')
snippet('Swim',limited(swim+' System.IO.File.WriteAllLines(outdir+"Curves.tsv",curves51);\n'))

