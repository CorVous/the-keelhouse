"""Try spatial sections of the active LOD without changing the production meshes."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
script=(t/'shelter_view.py').read_text(encoding='utf8')
exec(compile(script[:script.index('code=(head')],'shelter_view.py','exec'))
tag='ShelterSection'
a=test.index('  var objects105=')
b=test.index('  foreach(float angle105 in new[]{0f,-11f')
c=test.index('   foreach(var p in groups105)',b)
d=test.index('  Rotate105(0);',c)
e=test.index('   try{',test.index('  for(int round105=',d))
f=test.index('  if(active62.Any',e)
import subprocess
source=subprocess.check_output(['git','show','4759df4f:Assets/Editor/Nightjar/KeelBays.cs'],cwd=t.parent.parent).decode('utf-8-sig').replace('\r','')
split=source[source.index('        internal static List<Mesh> Section'):source.rindex('            return result;')+len('            return result;')]+'\n        }'
split=split.replace('internal static List<Mesh> Section(Mesh m)','List<Mesh> Section106(Mesh m,int limit106,float bound106)').replace('<= Limit','<= limit106').replace('180f','bound106').replace('MeshUpdateFlags.Dont','UnityEngine.Rendering.MeshUpdateFlags.Dont')
split=split.replace('var sub = part.GetSubMesh(0);','bounds.Expand(2f);var sub = part.GetSubMesh(0);')
sections=r'''
  var g106=EditorUtility.CreateGameObjectWithHideFlags("Temporary sections",HideFlags.HideAndDontSave);
  var pool106=new HashSet<Mesh>();
  var items106=new Dictionary<MeshRenderer,(MeshRenderer copy,MeshRenderer[] parts,MeshRenderer[] fine)>();
  var parents106=new Dictionary<Transform,Transform>();
  var lines106=new List<string>{"site\tname\tshader\tfaces\tvertices\tspan\tparts\tpartVerts\tfine\tfineVerts\tclass"};
  var sums106=new List<string>{"site\tmode\tangle\tdraws\tfaces"};
  Transform Parent106(Transform tr){
   if(!tr)return g106.transform;
   if(parents106.TryGetValue(tr,out var value))return value;
   var proxy=EditorUtility.CreateGameObjectWithHideFlags("Frame",HideFlags.HideAndDontSave).transform;
   proxy.SetParent(Parent106(tr.parent),false);proxy.localPosition=tr.localPosition;proxy.localRotation=tr.localRotation;proxy.localScale=tr.localScale;
   parents106.Add(tr,proxy);
   return proxy;
  }
  MeshRenderer Instance106(MeshRenderer src,Mesh m,bool whole){
   var child=EditorUtility.CreateGameObjectWithHideFlags(m.name,HideFlags.HideAndDontSave);
   child.transform.SetParent(Parent106(src.transform),false);child.layer=src.gameObject.layer;
   child.AddComponent<MeshFilter>().sharedMesh=m;
   var dst=child.AddComponent<MeshRenderer>();
   dst.enabled=false;dst.sharedMaterial=src.sharedMaterial;
   dst.shadowCastingMode=src.shadowCastingMode;dst.receiveShadows=src.receiveShadows;
   dst.lightProbeUsage=src.lightProbeUsage;dst.reflectionProbeUsage=src.reflectionProbeUsage;
   dst.allowOcclusionWhenDynamic=src.allowOcclusionWhenDynamic;
   dst.sortingLayerID=src.sortingLayerID;dst.sortingOrder=src.sortingOrder;
   dst.renderingLayerMask=src.renderingLayerMask;
   dst.localBounds=whole?src.localBounds:m.bounds;
   if(dst.transform.localToWorldMatrix!=src.transform.localToWorldMatrix)throw new Exception("Transform mismatch "+src.name);
   return dst;
  }
  string Type106(MeshRenderer r){
   var sh=r.sharedMaterial.shader.name;
   if(sh=="Nightjar/White Forest"||sh=="Nightjar/Red Fen")return "Trees";
   if(sh=="Nightjar/Keelhouse Clay"||sh=="Nightjar/Keelhouse Rivetwork")return "Hull";
   return "Other";
  }
  bool Accept106(MeshRenderer r){
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   return !r.isPartOfStaticBatch&&m.isReadable&&m.subMeshCount==1&&m.vertexBufferCount==1&&m.GetTopology(0)==MeshTopology.Triangles&&Faces105(r)>=10000&&r.sharedMaterials.Length==1&&!r.HasPropertyBlock()&&!r.additionalVertexStreams&&r.lightmapIndex<0&&r.bounds.size.maxColorComponent>=65f&&r.sharedMaterial.shader.name.StartsWith("Nightjar/");
  }
  var modes105=new[]{"Control","Copy","Coarse","Fine","Trees","Hull","Other","Repeat"};
  IEnumerable<MeshRenderer> Chosen106(string mode,MeshRenderer r){
   var row=items106[r];
   if(mode=="Copy")return new[]{row.copy};
   if(mode=="Coarse")return row.parts;
   if(mode=="Fine"||mode==Type106(r))return row.fine;
   return new[]{r};
  }
  void Apply106(string mode){
   foreach(var row in items106){
    var r=row.Key;
    row.Value.copy.enabled=false;
    foreach(var part in row.Value.parts)part.enabled=false;
    foreach(var part in row.Value.fine)part.enabled=false;
    r.forceRenderingOff=true;
    foreach(var part in Chosen106(mode,r)){
     if(part==r)r.forceRenderingOff=false;
     else part.enabled=true;
    }
   }
  }
  try{
   foreach(var r in frustum105.Where(Accept106)){
    var m=r.GetComponent<MeshFilter>().sharedMesh;
    var scale106=r.transform.lossyScale;
    float maxScale106=Mathf.Max(Mathf.Abs(scale106.x),Mathf.Abs(scale106.y),Mathf.Abs(scale106.z));
    if(maxScale106<.99f||maxScale106>1.01f)continue;
    var coarse=Section106(m,18000,95f);
    var fine=Section106(m,4600,28f);
    foreach(var q in coarse.Concat(fine))pool106.Add(q);
    if(fine.Count==0)continue;
    var copy=Instance106(r,m,true);
    var smaller=coarse.Count==0?new[]{copy}:coarse.Select(q=>Instance106(r,q,false)).ToArray();
    var smallest=fine.Select(q=>Instance106(r,q,false)).ToArray();
    if(smaller.Sum(Faces105)!=Faces105(r)||smallest.Sum(Faces105)!=Faces105(r))throw new Exception("Triangle accounting "+r.name);
    items106.Add(r,(copy,smaller,smallest));
    lines106.Add(string.Join("\t",site62,r.name,r.sharedMaterial.shader.name,Faces105(r),m.vertexCount,r.bounds.size.ToString("F2"),smaller.Length,coarse.Count==0?m.vertexCount:coarse.Sum(q=>q.vertexCount),fine.Count,fine.Sum(q=>q.vertexCount),Type106(r)));
   }
   if(items106.Count==0)throw new Exception("No eligible parts");
   System.IO.File.WriteAllLines(outdir+"Parts.tsv",lines106);
'''.replace('r.bounds.size.maxColorComponent','Mathf.Max(r.bounds.size.x,r.bounds.size.y,r.bounds.size.z)')
frames=r'''
   var planes106=GeometryUtility.CalculateFrustumPlanes(cam);
   foreach(var mode106 in modes105){
    Apply106(mode106);
    var drawn106=items106.Keys.SelectMany(r=>Chosen106(mode106,r)).Where(r=>GeometryUtility.TestPlanesAABB(planes106,r.bounds)).ToArray();
    sums106.Add(string.Join("\t",site62,mode106,angle105,drawn106.Length,drawn106.Sum(Faces105)));
    var q=Score105(raw105,take105());
    if(angle105==0||q.n8>32)System.IO.File.WriteAllBytes(outdir+site62+mode106+angle105+".jpg",pic.EncodeToJPG(94));
    checks105.Add(string.Join("\t",site62,angle105,mode106,q.peak,q.n2,q.n8,q.n32));
   }
   Apply106("Control");
  }
  System.IO.File.WriteAllLines(outdir+"Faces.tsv",sums106);
'''
time=r'''
   Apply106(label);Measure(site62,label,round105,48);
  }
  }finally{
   foreach(var r in items106.Keys)r.forceRenderingOff=false;
   UnityEngine.Object.DestroyImmediate(g106);
   foreach(var m in pool106)UnityEngine.Object.DestroyImmediate(m);
  }
'''
test=split+test[:a]+sections+test[b:c]+frames+test[d:e].replace('  var modes105=groups105.Keys.ToArray();','')+time+test[f:]
code=(head+test+tail).replace('Tools/Visit/Output/bench/Output/AisleWalkD','Tools/ThirdVisit/Output/'+tag)
(o/(tag+'.cs.txt')).write_text(code,encoding='utf8')
