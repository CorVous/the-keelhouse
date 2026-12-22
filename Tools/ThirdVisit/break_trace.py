"""Locate the dark water rectangles by comparing the existing scene with single-surface omissions."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'BreakPilot.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var all33=')]+r'''
 var all34=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshRenderer>(true)).Concat(root.GetComponentsInChildren<MeshRenderer>(true)).Where(r=>r.gameObject.activeInHierarchy&&r.sharedMaterial&&r.GetComponent<MeshFilter>()?.sharedMesh!=null).Distinct().ToArray();
 var data34=new List<string>{"view\tpixel\tordinal\tname\tmesh\tmaterial\tshader\tentry\tcenter\tsize\tchange\tlocal_delta\tsample_before\tsample_after\tplane"};
 var control34=new List<string>{"view\tcandidates\tchanged\tcontrol"};
 foreach(var p34 in new[]{(497,875,226,429),(316,922,310,493)}){
   var q=live[p34.Item1];
   var offset=Quaternion.Euler(-56f,135,0)*Vector3.forward;
   host.transform.position=q.c+p34.Item2*offset;host.transform.LookAt(q.c);
   cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=64f;
   string key="Q"+p34.Item1;
   ready=false;set(host.transform.position,key);
   var a=Snap();Save(a,key+"Before");
   int ix=p34.Item3,iy=539-p34.Item4;
   var ray=cam.ScreenPointToRay(new Vector3(ix+.5f,iy+.5f,0));
   var plane=new Plane(Vector3.up,Vector3.zero);plane.Raycast(ray,out float hit);
   int n=0,changed34=0;
   foreach(var r in all34){
     if(!r.enabled||r.forceRenderingOff||!r.bounds.IntersectRay(ray,out float d)||d>hit+120)continue;
     n++;
     try{
       r.forceRenderingOff=true;
       var b=Snap();
       int delta=0;
       for(int x=ix-10;x<ix+10;x++)for(int y=iy-10;y<iy+10;y++){
        var u=a[960*y+x];var v=b[960*y+x];
        if(Math.Abs(u.r-v.r)+Math.Abs(u.g-v.g)+Math.Abs(u.b-v.b)>60)delta++;
       }
       data34.Add(string.Join("\t",key,ix+","+iy,n,r.name,r.GetComponent<MeshFilter>().sharedMesh.name,r.sharedMaterial.name,r.sharedMaterial.shader.name,d,r.bounds.center,r.bounds.size,Diff(a,b),delta,a[960*iy+ix],b[960*iy+ix],ray.GetPoint(hit)));
       if(delta>8){changed34++;Save(b,key+"Omit"+n);}
     }finally{r.forceRenderingOff=false;}
   }
   control34.Add(string.Join("\t",key,n,changed34,Diff(a,Snap())));
 }
 System.IO.File.WriteAllLines(outdir+"Trace.tsv",data34);
 System.IO.File.WriteAllLines(outdir+"Controls.tsv",control34);
''' + s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
s=s.replace('Output/BreakPilot','Output/BreakTrace')
(o/'BreakTrace.cs.txt').write_text(s,encoding='utf8')
