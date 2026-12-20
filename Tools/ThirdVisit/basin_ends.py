"""Cameras against the current build copy. Keep the Nursery and three sides for a later test."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingVerify.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index('  var testsSky=')]+r'''
 var sea38=renderers.Single(r=>r.name=="13  Tidal datum");
 var pool38=renderers.Single(r=>r.name=="18 Sling pool");
 var old38=pool38.sharedMaterial;
 var roof38=sea38.sharedMaterials.Single(m=>m.name=="Under the roof");
 var logs38=new List<string>{"name\tstudy\tmean\tabove60"};
 void BasinView38(string key,Vector3 eye,Vector3 to,float angle){
    cam.targetTexture=shot;cam.fieldOfView=angle;
    host.transform.position=eye;host.transform.LookAt(to);
    ready=false;set(eye,key);
    Color32[] control=null;
    var box38=new Bounds(new Vector3(73,25,-212),new Vector3(80,67,120));
    var info38=new List<string>{"group\tcenter\tsize\theight\tlevel\ttransition\tname\tfaces\tactive\tforced\tdistrict"};
    var in38=gs.Where(g=>g.GetLODs().Any(k=>k.renderers.Any(r=>r&&r.sharedMaterial&&r.sharedMaterial.shader.name=="Nightjar/Shell passage"&&r.bounds.Intersects(box38)))).ToArray();
    foreach(var g in in38){
      var c=g.transform.TransformPoint(g.localReferencePoint);
      float sz=g.size*Math.Max(g.transform.lossyScale.x,Math.Max(g.transform.lossyScale.y,g.transform.lossyScale.z));
      int level=0;
      foreach(var k in g.GetLODs()){
        foreach(var r in k.renderers)if(r)info38.Add(string.Join("\t",g.name,c,sz,QualitySettings.lodBias*sz/(2*(c-eye).magnitude*Mathf.Tan(Mathf.Deg2Rad*angle/2)),level,k.screenRelativeTransitionHeight,r.name,r.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3,r.enabled,r.forceRenderingOff,live.FindIndex(q=>q.p.Contains(r))));
        level++;
      }
    }
    System.IO.File.WriteAllLines(outdir+key+".tsv",info38);
    foreach(var flag38 in new[]{"Current","Ends","All","Again"}){
      try{
       foreach(var g in in38)if((flag38=="Ends"||flag38=="All")&&g.GetLODs()[0].renderers.Any(x=>x.name.StartsWith("13 Gantry"))||flag38=="All"&&g.GetLODs()[0].renderers.Any(x=>x.name.StartsWith("14 Eight")))g.ForceLOD(g.lodCount-1);
       cam.Render();cam.Render();sync();
       pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
       var a=pic.GetPixels32();if(control==null)control=a;
       int high=0;long diff=0;
       for(int j=0;j<a.Length;j++){
        var x=a[j];var y=control[j];int k=Math.Abs(x.r-y.r)+Math.Abs(x.g-y.g)+Math.Abs(x.b-y.b);
        diff+=k;if(k>60)high++;
       }
       logs38.Add(string.Join("\t",key,flag38,diff/(3.0*a.Length),high));
       if(flag38!="Again")System.IO.File.WriteAllBytes(outdir+key+flag38+".jpg",pic.EncodeToJPG(95));
      }finally{foreach(var g in in38)g.ForceLOD(-1);}
    }
 }
 var q38=live[497];
 BasinView38("Over",q38.c+875*(Quaternion.Euler(-56,135,0)*Vector3.forward),q38.c,64);
 BasinView38("Front",new Vector3(64,35,-649),new Vector3(73,24,-211),70);
 System.IO.File.WriteAllLines(outdir+"Pixels.tsv",logs38);
''' + s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
s=s.replace('Output/OffingVerify','Output/BasinEnds')
(o/'BasinEnds.cs.txt').write_text(s,encoding='utf8')

