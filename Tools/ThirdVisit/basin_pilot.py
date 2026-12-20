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
    foreach(var flag38 in new[]{"Current","Sea","Again"}){
      try{
       pool38.sharedMaterial=flag38=="Sea"?roof38:old38;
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
      }finally{pool38.sharedMaterial=old38;}
    }
 }
 BasinView38("End",new Vector3(61,2,-291),new Vector3(71,0,-243),73);
 BasinView38("Rim",new Vector3(57,.7f,-274),new Vector3(57,-.5f,-264),68);
 BasinView38("Under",new Vector3(58,-2,-276),new Vector3(64,-.42f,-261),77);
 BasinView38("Air",new Vector3(77,70,-260),new Vector3(73,0,-222),72);
 BasinView38("Room",new Vector3(74,1,-231),new Vector3(68,2,-198),80);
 BasinView38("High",new Vector3(62,200,-287),new Vector3(68,0,-201),64);
 BasinView38("Cross",new Vector3(50,.33f,-245),new Vector3(78,-.5f,-254),68);
 System.IO.File.WriteAllLines(outdir+"Pixels.tsv",logs38);
''' + s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
s=s.replace('Output/OffingVerify','Output/BasinPilot')
(o/'BasinPilot.cs.txt').write_text(s,encoding='utf8')

