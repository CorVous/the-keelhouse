"""Alternate original and installed shapes under identical camera conditions."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismD.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace(' IDisposable scope=null;',r'''
 var orig42=gs.Where(g=>new[]{"Long view 272","Long view 273","Long view 274","Long view 275","Long view 279","Long view 281","Long view 969"}.Contains(g.name))
 .SelectMany(g=>g.GetLODs().SelectMany((l,j)=>l.renderers.Where(r=>r&&j>0&&(g.name!="Long view 969"||j==2||r.transform.parent.name=="Bloom Tuning forks")).Select(r=>(g,j,r:(MeshRenderer)r,mesh:r.GetComponent<MeshFilter>().sharedMesh)))).ToArray();
 if(orig42.Length!=8)return "Check originals";
 IDisposable scope=null;''')
s=s[:s.index(' {\n  results.Clear();')]+r'''
 var side42=new List<string>{"site\tgroups\tremoved\tbefore\treset"};
 var times42=new List<string>{"site\tpair\tmode\tms"};
 foreach(var key in new[]{"Arc","Pier","Right","Bank","Rail2_2","ReverseHomes","Start","Orchard"}){
   var v=views.Single(q=>q[0]==key);
   aim(v,shot);ready=false;set(host.transform.position,key);var heading=host.transform.rotation;
   var keep42=new List<(Renderer src,Renderer substitute,string label)>();
   foreach(var entry42 in orig42){
    var g=entry42.g;
    var src=entry42.r;
    var sc=g.transform.lossyScale;
    float dist=Vector3.Distance(g.transform.TransformPoint(g.localReferencePoint),host.transform.position);
    float rel=g.size*Mathf.Max(sc.x,sc.y,sc.z)*QualitySettings.lodBias/(2*dist*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
    int chosen=Array.FindIndex(g.GetLODs(),r=>rel>=r.screenRelativeTransitionHeight);
    var actual=pairs.TryGetValue(src,out var mr42)?mr42:src;
    if(chosen!=entry42.j||!actual.enabled||actual.forceRenderingOff)continue;
    var dummy=new GameObject("Trial "+src.name){layer=src.gameObject.layer,hideFlags=HideFlags.HideAndDontSave};
    dummy.transform.SetParent(root.transform,false);
    dummy.transform.SetPositionAndRotation(src.transform.position,src.transform.rotation);dummy.transform.localScale=src.transform.lossyScale;
    dummy.AddComponent<MeshFilter>().sharedMesh=entry42.mesh;
    var target=dummy.AddComponent<MeshRenderer>(); target.enabled=false;target.sharedMaterial=src.sharedMaterial;
    target.shadowCastingMode=src.shadowCastingMode;target.receiveShadows=src.receiveShadows;
    target.lightProbeUsage=src.lightProbeUsage;target.reflectionProbeUsage=src.reflectionProbeUsage;
    keep42.Add((actual,target,g.name+"."+entry42.j));
   }
   void Toggle42(int phase){
    foreach(var entry in keep42){entry.src.forceRenderingOff=phase!=0;entry.substitute.enabled=phase==1;}
   }
   Color32[] Photo42(int phase){
     Toggle42(phase);cam.Render();cam.Render();sync();
     pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);return pic.GetPixels32();
   }
   int D42(Color32[] a,Color32[] b){
    int count=0;
    for(int i=0;i<a.Length;i++)if(Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b)>60)count++;
    return count;
   }
   try{
     var a=Photo42(0);
     side42.Add(string.Join("\t",key,string.Join(",",keep42.Select(p=>p.label)),D42(a,Photo42(2)),D42(a,Photo42(1)),D42(a,Photo42(0))));
     for(int j=0;j<8;j++)for(int order=0;order<2;order++){
       int mode42=(order+j)%2;
       Toggle42(mode42);
       host.transform.rotation=heading;
       for(int i=0;i<4;i++)cam.Render();sync();
       sw.Restart();
       for(int i=0;i<39;i++){
        host.transform.rotation=Quaternion.AngleAxis((j%2==0?i-19:19-i)*.58f,Vector3.up)*heading;
        cam.Render();
       }
       sync();sw.Stop();
       times42.Add(string.Join("\t",key,j,mode42==0?"current":"original",sw.Elapsed.TotalMilliseconds/39));
     }
   }finally{Toggle42(0);foreach(var e42 in keep42)UnityEngine.Object.DestroyImmediate(e42.substitute.gameObject);}
 }
 System.IO.File.WriteAllLines(outdir+"Costs.tsv",times42);
 System.IO.File.WriteAllLines(outdir+"Pixels.tsv",side42);
''' +s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
(o/'PrismCost.cs.txt').write_text(s.replace('Tools/Visit/Output/bench/Output/PrismD','Tools/ThirdVisit/Output/PrismCost'),encoding='utf8')

