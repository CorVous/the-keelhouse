"""Reuse the desktop preparation and cleanup around the Second Wash approach."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'WeirD.cs.txt').read_text(encoding='utf-8-sig')
p=s[:s.index('  results.Clear();')]+r'''
  var saved9="Tools/ThirdVisit/Output/WeirProcessed/";
  System.IO.Directory.CreateDirectory(saved9);
  var g9=batches.Single(g=>g.GetLODs().Last().renderers.Any(r=>r&&r.name=="Long view 1382"));
  var record9=new List<string>{"tier\trenderer\tmesh\ttriangles\tbatch\tforceOff\tthreshold"};
  var scene9=new List<string>{"pose\tmode\tchanged\tresidual"};
  var levels9=g9.GetLODs();
  void Snap9(string key,Vector3 pose,Vector3 target,float fov,bool compare){
   host.transform.position=pose;host.transform.LookAt(target);
   cam.targetTexture=shot;cam.fieldOfView=fov;cam.aspect=16f/9;
   ready=false;set(pose,key);
   Color32[] Take(string mode){
    cam.Render();cam.Render();RenderTexture.active=shot;
    pic.ReadPixels(new Rect(0,0,shot.width,shot.height),0,0);pic.Apply();
    if(mode!="restore")System.IO.File.WriteAllBytes(saved9+key+mode+".jpg",pic.EncodeToJPG(92));
    return pic.GetPixels32();
   }
   int diff(Color32[] a,Color32[] b){
    int n=0;
    for(int i=0;i<a.Length;i++)if(Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b)>60)n++;
    return n;
   }
   var image=Take("Auto");
   if(!compare)return;
   try{
    for(int l=0;l<levels9.Length;l++){
     g9.ForceLOD(l);
     var change=diff(image,Take("L"+l));
     g9.ForceLOD(-1);
     scene9.Add(string.Join("\t",key,l,change,diff(image,Take("restore"))));
    }
   }finally{g9.ForceLOD(-1);}
  }
  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  Snap9("Aboard",new Vector3(1020.66f,1.98f,-1443),new Vector3(1020.66f,.98f,-1439.4f),72,false);
  Snap9("Port",new Vector3(1017.66f,.65f,-1436),new Vector3(1020.72f,.71f,-1439.45f),68,false);
  Snap9("Below",new Vector3(1018.24f,-1.85f,-1436.26f),new Vector3(1020.66f,-.23f,-1439.55f),78,false);
  Snap9("Across",new Vector3(1007,3.16f,-1434),new Vector3(1020.57f,1.12f,-1439.45f),38,true);
  for(int j=0;j<levels9.Length;j++)foreach(var r in levels9[j].renderers){
   var mesh=r.GetComponent<MeshFilter>().sharedMesh;
   record9.Add(string.Join("\t",j,r.name,mesh.name,mesh.GetIndexCount(0)/3,r.isPartOfStaticBatch,r.forceRenderingOff,levels9[j].screenRelativeTransitionHeight));
  }
  var mid9=g9.transform.TransformPoint(g9.localReferencePoint);
  for(int j=0;j<levels9.Length-1;j++){
   float dist=g9.size*QualitySettings.lodBias/(levels9[j].screenRelativeTransitionHeight*2*Mathf.Tan(40*Mathf.Deg2Rad));
   if(dist>3500)continue;
   var dirs9=new[]{new Vector3(.73f,.068f,-.66f),new Vector3(-1,.092f,0),new Vector3(-.18f,.185f,.986f),new Vector3(-.8f,.34f,-.55f),new Vector3(.97f,.143f,.24f)};
   for(int i=0;i<dirs9.Length;i++){
    var pose=mid9+dirs9[i].normalized*dist;
    Snap9("Switch"+j+"D"+i,pose,mid9,80,true);
   }
  }
  System.IO.File.WriteAllLines(saved9+"Models.tsv",record9);
  System.IO.File.WriteAllLines(saved9+"Comparison.tsv",scene9);
 }
''' +s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
(o/'WeirProcessed.cs.txt').write_text(p.replace('WeirD','WeirProcessed'),encoding='utf8')

