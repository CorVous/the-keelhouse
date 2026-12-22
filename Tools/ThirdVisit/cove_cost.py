"""Measure broad frame costs at Pier. Reserve Right and ReverseHomes until testing a change."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismD.cs.txt').read_text(encoding='utf-8-sig')
walk=(o/'PrismWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' {\n  results.Clear();')]+(t/'Costs/Turn.cs.txt').read_text(encoding='utf-8-sig')+r'''
 var geometry43=new List<string>{"site\tindex\trole\tname\tmesh\tshader\tmat\tfaces\tdistance\tcenter\tspan\tlevel\tdistrict"};
 var pools43=allr.SelectMany(x=>x.GetComponentsInParent<LODGroup>()).Concat(gs).Concat(mirrors.Values).Concat(root.GetComponentsInChildren<LODGroup>(true)).Where(g=>g&&g.enabled&&g.gameObject.activeInHierarchy).Distinct().ToArray();
 int k43=0;
 var modes43=new[]{"All","Structure","Casings","City","Other","Wind","Layers","District","Banks","Half","Depth","All2"};
 var target43=RenderTexture.GetTemporary(960,540,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
 try{
 foreach(string key in new[]{"Pier","Arc"}){
    Ready(key);
    var eye=host.transform.position;
    var planes43=GeometryUtility.CalculateFrustumPlanes(cam);
    float f43=QualitySettings.lodBias/(2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
    var blocked43=new HashSet<Renderer>();var tier43=new Dictionary<Renderer,int>();
    foreach(var g in pools43){
       var ls=g.GetLODs();var p=g.transform.TransformPoint(g.localReferencePoint);var sc=g.transform.lossyScale;
       int idx=Array.FindIndex(ls,l=>g.size*Mathf.Max(sc.x,sc.y,sc.z)*f43>=(p-eye).magnitude*l.screenRelativeTransitionHeight);
       for(int a=0;a<ls.Length;a++)foreach(var r in ls[a].renderers)if(r){
         if(idx==a)tier43[r]=a;else blocked43.Add(r);
       }
    }
    var tests=modes43.ToDictionary(x=>x,x=>new List<Renderer>());
    foreach(var r in allr){
      if(!r.enabled||r.forceRenderingOff||!GeometryUtility.TestPlanesAABB(planes43,r.bounds)||blocked43.Contains(r)&&!tier43.ContainsKey(r))continue;
      var m=r.GetComponent<MeshFilter>().sharedMesh;
      var name=r.sharedMaterial.shader.name;
      int sub=r.isPartOfStaticBatch?r.subMeshStartIndex:0;
      int count=r.isPartOfStaticBatch?(int)m.GetIndexCount(sub)/3:Enumerable.Range(0,m.subMeshCount).Sum(i=>(int)m.GetIndexCount(i))/3;
      var dist=Mathf.Sqrt(r.bounds.SqrDistance(eye));var span=r.bounds.size.magnitude;
      int idx=Array.IndexOf(distant,r);
      string role=name=="Nightjar/Keelhouse Clay"||name=="Nightjar/Outer Works"?
          (span>650?"Structure":dist>310?"Casings":"City"):"Other";
      tests[role].Add(r);
      if(idx>=0)tests["District"].Add(r);
      if(name.Contains("Keelhouse")&&name.Contains("Water")||name.Contains("Volumetric Fog"))tests["Layers"].Add(r);
      if(name=="Nightjar/Low Road"||name=="Nightjar/Undercurrent"||name=="Nightjar/Cloth district")tests["Banks"].Add(r);
      if(dist>900)tests["Wind"].Add(r);
      geometry43.Add(string.Join("\t",key,k43++,role,r.name,m.name,name,r.sharedMaterial.name,count,dist,r.bounds.center,span,tier43.TryGetValue(r,out int lev)?lev:-1,idx));
    }
    var prev43=cam.depthTextureMode;
    for(int pass=0;pass<3;pass++)
    foreach(string token in pass%2==0?modes43:modes43.Reverse().ToArray()){
      try{
        foreach(var r in tests[token])r.forceRenderingOff=true;
        if(token=="Half")cam.targetTexture=target43;
        if(token=="Depth")cam.depthTextureMode=DepthTextureMode.None;
        Measure(key,token,pass,45);
      }finally{
        foreach(var r in tests[token])r.forceRenderingOff=false;
        cam.targetTexture=shot;cam.depthTextureMode=prev43;
      }
    }
 }
 System.IO.File.WriteAllLines(outdir+"Geometry.tsv",geometry43);
 System.IO.File.WriteAllLines(outdir+"Probe.tsv",results);
 }finally{RenderTexture.ReleaseTemporary(target43);}
''' +s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
(o/'CoveCost.cs.txt').write_text(s.replace('Tools/Visit/Output/bench/Output/PrismD','Tools/ThirdVisit/Output/CoveCost'),encoding='utf8')
