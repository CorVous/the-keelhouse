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
    var in38=gs.Where(g=>g.GetLODs()[0].renderers.Any(r=>r && (r.name=="13 Gantry"||r.name=="14 Eight live cradles and one empty"))).ToArray();
    if(in38.Length!=2||in38.Any(g=>g.GetLODs().Last().screenRelativeTransitionHeight!=0f))throw new Exception("Check compiled visibility");
    var orig38=in38.Select(g=>(g:g,levels:g.GetLODs(),c:g.localReferencePoint,size:g.size)).ToArray();
    foreach(var flag38 in new[]{"Fixed","Before","Reference","Again"}){
      try{
       foreach(var a38 in orig38){
         var g=a38.g;
         if(flag38=="Before"){
           var l=a38.levels.ToArray();
           l[l.Length-1].screenRelativeTransitionHeight=g.name=="Long view 232"?.1294502f:.2188021f;
           g.SetLODs(l);g.localReferencePoint=a38.c;g.size=a38.size;
         }
         if(flag38=="Reference"&&key!="Room"&&key!="Nursery")g.ForceLOD(g.lodCount-1);
       }
       cam.Render();cam.Render();sync();
       pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
       var a=pic.GetPixels32();if(control==null)control=a;
       int high=0;long diff=0;
       for(int j=0;j<a.Length;j++){
        var x=a[j];var y=control[j];int k=Math.Abs(x.r-y.r)+Math.Abs(x.g-y.g)+Math.Abs(x.b-y.b);
        diff+=k;if(k>60)high++;
       }
       logs38.Add(string.Join("\t",key,flag38,diff/(3.0*a.Length),high));
       if(flag38=="Before"||flag38=="Fixed")System.IO.File.WriteAllBytes(outdir+key+flag38+".jpg",pic.EncodeToJPG(95));
      }finally{foreach(var a38 in orig38){
        a38.g.ForceLOD(-1);
        if(flag38=="Before"){a38.g.SetLODs(a38.levels);a38.g.localReferencePoint=a38.c;a38.g.size=a38.size;}
       }}
    }
 }
 var q38=live[497];
 BasinView38("Over",q38.c+875*(Quaternion.Euler(-56,135,0)*Vector3.forward),q38.c,64);
 BasinView38("Front",new Vector3(64,35,-649),new Vector3(73,24,-211),70);
 var q39=live[316];
 BasinView38("Bridge",q39.c+922*(Quaternion.Euler(-56,135,0)*Vector3.forward),q39.c,64);
 var to38=new Vector3(73,24,-211);
 BasinView38("Room",new Vector3(74,1,-231),new Vector3(68,2,-198),80);
 BasinView38("Nursery",new Vector3(83,73,-59),new Vector3(73,0,-100),74);
 float oldBias38=QualitySettings.lodBias;
 try{
   foreach(int bias38 in new[]{1,2}){
    QualitySettings.lodBias=bias38;
    int j38=0;
    foreach(var offset38 in new[]{new Vector3(770,339,-110),new Vector3(-643,479,35),new Vector3(72,485,832),new Vector3(-68,760,-279)}){
     BasinView38("Side"+bias38+"_"+(++j38),to38+offset38,to38,bias38==1?108:72);
    }
   }
 }finally{QualitySettings.lodBias=oldBias38;}
 System.IO.File.WriteAllLines(outdir+"Pixels.tsv",logs38);
''' + s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
s=s.replace('Output/OffingVerify','Output/BasinCheck')
(o/'BasinCheck.cs.txt').write_text(s,encoding='utf8')

s=s[:s.index(' var q38=live[497]')]+r"""
 var to38=new Vector3(73,24,-211);
 BasinView38("Nursery",new Vector3(73,1,-91),new Vector3(71,4,-148),75);
 BasinView38("Canal",new Vector3(39,8,-96),new Vector3(72,3,-115),64);
 BasinView38("Pier",new Vector3(82,5,-138),new Vector3(73,2,-62),73);
 float oldBias38=QualitySettings.lodBias;
 try{
  foreach(int bias38 in new[]{1,2}){
    QualitySettings.lodBias=bias38;
    BasinView38("West"+bias38,new Vector3(-278,205,-160),to38,bias38==1?108:72);
    BasinView38("North"+bias38,new Vector3(-193,347,439),to38,bias38==1?108:72);
    BasinView38("South"+bias38,new Vector3(-203,421,-948),to38,bias38==1?108:72);
  }
 }finally{QualitySettings.lodBias=oldBias38;}
"""+s[s.index(' System.IO.File.WriteAllLines(outdir+"Pixels.tsv"'):]
(o/'BasinFurther.cs.txt').write_text(s.replace('Output/BasinCheck','Output/BasinFurther'),encoding='utf8')

