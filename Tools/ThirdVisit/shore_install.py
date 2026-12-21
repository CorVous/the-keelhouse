"""Check final export hook in the common desktop rig, then run the unchanged timed route."""
from pathlib import Path
import sys,subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
timing=sys.argv[1:2]==['timing']
route=sys.argv[2] if timing and len(sys.argv)>2 else 'ShoreWalk'
assert route in ('ShoreWalk','VeilWalk','SamphireWalk','OperculumWalk','BendWalk','SextantWalk','SpanReachWalk')
if timing or not (o/'AisleWalkD.cs.txt').exists():
 subprocess.run([sys.executable,'-B',str(t/'timing.py'),'prepare','AisleWalk'],check=True)
base=(o/'AisleWalkD.cs.txt').read_text(encoding='utf-8-sig')
install=r'''
  undoShore=(Action)type.GetMethod("DivideShore",methods).Invoke(null,new object[]{previewSky,shadowRoot,scene});
  if(previewSky.details.Length!=details.Length+1||previewSky.starts.Length!=starts.Length||
    !previewSky.details.Where((r,j)=>j!=5358).SequenceEqual(details)||
    !previewSky.starts.SequenceEqual(starts.Select((v,j)=>j>289?v+1:v))||
    previewSky.starts[290]-previewSky.starts[289]!=48)throw new Exception("Unexpected district insertion");
  details=previewSky.details;starts=previewSky.starts;
'''
reset='foreach(var x in live)x.r.enabled=false;foreach(var item in details)item.forceRenderingOff=false;'
base=base.replace(' IDisposable scope=null;',' Action undoShore=null;\n IDisposable scope=null;').replace(' }finally{\n  if(previewSky.skylineFilters',' }finally{\n  undoShore?.Invoke();\n  if(previewSky.skylineFilters')
assert base.count('undoShore?.Invoke()')==1
if timing:
 key='  skyType.GetMethod("PrepareBanks",methods).Invoke(null,new object[]{previewSky,batches});'
 old='foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}'
 assert base.count(key)==1 and base.count(old)==5
 output=base.replace(key,key+install).replace(old,reset).replace('AisleWalkD',route+'D')
 if route in ('OperculumWalk','BendWalk','SextantWalk','SpanReachWalk'):
  from operculum_proof import fit
  output=fit(output,False)
 if route in ('SextantWalk','SpanReachWalk'):
  pin='  proxy.localBounds=old.localBounds;'
  assert output.count(pin)==1
  output=output.replace(pin,'  if(!old.localBounds.Equals(old.GetComponent<MeshFilter>().sharedMesh.bounds))proxy.localBounds=old.localBounds;')
 (o/(route+'D.cs.txt')).write_text(output,encoding='utf8')
 sys.exit()
head=base[:base.index(' {\n  results.Clear();')]
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
test=r'''
  var selected107=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<LODGroup>(true))
      .Concat(shadowRoot.GetComponentsInChildren<LODGroup>(true)).Distinct().Where(g=>g.enabled&&g.gameObject.activeInHierarchy)
      .Where(g=>g.GetLODs().Length>0&&g.GetLODs()[0].renderers.Length==1&&g.GetLODs()[0].renderers[0]&&
      new[]{"10 Pearl arcade","Fen Intertidal shelf"}.Contains(g.GetLODs()[0].renderers[0].name))
      .Select(g=>(g,levels:g.GetLODs(),point:g.localReferencePoint,size:g.size)).ToArray();
  if(selected107.Length!=2)throw new Exception("Selected "+selected107.Length);
  var collisions107=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshCollider>(true)).ToDictionary(m=>m,m=>m.sharedMesh);
  var tables107=new List<string>{"name\tpiece\tvertices\tstride\tfaces"};
  void Save107(string id,int j,Renderer r){
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   using(var d=Mesh.AcquireReadOnlyMeshData(m)){
    System.IO.File.WriteAllBytes(outdir+id+j+".v",d[0].GetVertexData<byte>(0).ToArray());
    var indices=m.triangles;
    using(var w=new System.IO.BinaryWriter(System.IO.File.Create(outdir+id+j+".i")))foreach(int x in indices)w.Write(x);
    tables107.Add(string.Join("\t",id,j,m.vertexCount,m.GetVertexBufferStride(0),indices.Length/3));
   }
  }
  var snapshots107=new List<string>{"view\tfar\tpass"};
  views=views.Concat(new[]{
   new[]{"Reeds","-122","1.8","50","-146","0","20","88"},
   new[]{"Below","-210","-2.3","-30","-156","-3","10","83"},
   new[]{"Arch","32","4","-47","73","65","-91","78"},
   new[]{"Ledge","113","121","-39","52","144","-153","87"},
   new[]{"Slope","-59","2.4","-31","-122","-0.25","29","82"},
   new[]{"Cove","-275","1","-60","-125","1.4","-48","86"}
  }).ToArray();
  for(int pass107=0;pass107<2;pass107++){
   if(pass107==1){
    @INSTALL@
    UdonSharpEditor.UdonSharpEditorUtility.CopyProxyToUdon(previewSky);
    var ud=UdonSharpEditor.UdonSharpEditorUtility.GetBackingUdonBehaviour(previewSky);
    if(!ud.publicVariables.TryGetVariableValue("details",out Renderer[] dd)||!dd.SequenceEqual(details)||
      !ud.publicVariables.TryGetVariableValue("starts",out int[] ss)||!ss.SequenceEqual(starts))throw new Exception("Binding");
    if(collisions107.Any(kv=>!kv.Key||kv.Key.sharedMesh!=kv.Value)||scene.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<MeshCollider>(true).Length)!=collisions107.Count)
      throw new Exception("Changed collision");
   }
   foreach(var item107 in selected107){
    var early=item107.levels;var late=item107.g.GetLODs();
    var orig=early[0].renderers[0];var id=orig.name.StartsWith("Fen ")?"Fen":"Pearl";
    if(early.Length!=late.Length||item107.g.size!=item107.size||item107.g.localReferencePoint!=item107.point||
     late[0].renderers.Length!=(pass107==0?1:id=="Fen"?2:4))throw new Exception("Bounds or membership "+id);
    for(int i=0;i<late.Length;i++)if(early[i].screenRelativeTransitionHeight!=late[i].screenRelativeTransitionHeight||
     early[i].fadeTransitionWidth!=late[i].fadeTransitionWidth||(i>0&&!early[i].renderers.SequenceEqual(late[i].renderers)))throw new Exception("Changed LOD "+id);
    int n107=0;
    foreach(var r in late[0].renderers){
      if(r.sharedMaterial!=orig.sharedMaterial||r.localToWorldMatrix!=orig.localToWorldMatrix||r.gameObject.layer!=orig.gameObject.layer||
       r.enabled!=orig.enabled||r.shadowCastingMode!=orig.shadowCastingMode||r.receiveShadows!=orig.receiveShadows)throw new Exception("Renderer "+id);
      if(id=="Fen"&&details[5357+n107]!=r)throw new Exception("Shelf reference");
      Save107(id,pass107+n107,r);n107++;
    }
   }
   System.IO.File.WriteAllLines(outdir+"Geometry.tsv",tables107);
   @RESET@
   cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
   foreach(var v in views){
    aim(v,shot);ready=false;set(host.transform.position,v[0]);
    var rot107=host.transform.rotation;
    foreach(int degree in new[]{"Pier","Right","West","Arch","Reeds","Ledge","Slope","Cove","Below"}.Contains(v[0])?new[]{0,-10,11}:new[]{0}){
     host.transform.rotation=Quaternion.AngleAxis(degree,Vector3.up)*rot107;
     cam.Render();cam.Render();RenderTexture.active=shot;
     pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);
     string label=v[0]+"_"+degree;
     snapshots107.Add(string.Join("\t",label,distant[289].enabled,pass107));
     System.IO.File.WriteAllBytes(outdir+label+"_"+pass107+".rgb",pic.GetRawTextureData());
     if(degree==0&&new[]{"Pier","Right","West","Arch","Reeds","Ledge","Slope","Cove","Below"}.Contains(v[0]))
      System.IO.File.WriteAllBytes(outdir+label+"_"+pass107+".jpg",pic.EncodeToJPG(92));
    }
   }
   System.IO.File.WriteAllLines(outdir+"Eyes.tsv",snapshots107);
   @RESET@
  }
'''.replace('@INSTALL@',install).replace('@RESET@',reset)
code=(head+test+tail).replace('Tools/Visit/Output/bench/Output/AisleWalkD','Tools/ThirdVisit/Output/ShoreInstall')
(o/'ShoreInstall.cs.txt').write_text(code,encoding='utf8')

