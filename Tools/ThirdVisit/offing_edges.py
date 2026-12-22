"""Additional high and low crossing angles after the controller and thresholds were fixed."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingVerify.cs.txt').read_text(encoding='utf8')
s=s[:s.index('  var testsSky=')]+r'''
  var comparisons=new List<string>{"district\tdirection\tpass\trange\tfov\tx\ty\tz\tpixels1080\tpixels540\tcontrol"};
  Color32[] Photo35(){
   cam.Render();sync();pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);pic.Apply(false);
   return pic.GetPixels32();
  }
  void Keep35(Color32[] data,string name){pic.SetPixels32(data);pic.Apply(false);System.IO.File.WriteAllBytes(outdir+name+".jpg",pic.EncodeToJPG(95));}
  int Diff35(Color32[] a,Color32[] b,bool small){
   int delta=0;int stride=small?2:1;
   for(int y=0;y<1080;y+=stride)for(int x=0;x<1920;x+=stride){
    int k=y*1920+x;
    int rr=a[k].r-b[k].r,gg=a[k].g-b[k].g,bb=a[k].b-b[k].b;
    if(small){
     for(int m=1;m<=3;m++){
      int h=k+(m==1?1:m==2?1920:1921);
      rr+=a[h].r-b[h].r;gg+=a[h].g-b[h].g;bb+=a[h].b-b[h].b;
     }
    }
    if(Math.Abs(rr)+Math.Abs(gg)+Math.Abs(bb)>(small?240:60))delta++;
   }
   return delta;
  }
  for(int j=0;j<nSky;j++){
    int idx=previewSky.skylineDistricts[j];var g=live[idx];
    var mf=previewSky.skylineFilters[j];
    for(int u=0;u<5;u++)for(int side=0;side<2;side++){
     float dist=Mathf.Sqrt(side==0?previewSky.skylineEntry[j]:previewSky.skylineExit[j]);
     var dir=Quaternion.Euler(new[]{-2f,-18f,-33f,-49f,-68f}[u],new[]{203f,78f,142f,-96f,15f}[u],0)*Vector3.forward;
     string name="Q"+idx+"A"+u+"S"+side;
     var eye=g.c+dir*dist;
     host.transform.position=eye;host.transform.LookAt(g.c);
     cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=new[]{75f,89f,72f,105f,68f}[u];
     ready=false;set(eye,name);
     if(!g.r.enabled)throw new Exception("Dormant "+name);
     var original35=mf.sharedMesh;
     try{
       mf.sharedMesh=previewSky.skylineDetailed[j];var a=Photo35();
       mf.sharedMesh=previewSky.skylineReduced[j];var b=Photo35();
       mf.sharedMesh=previewSky.skylineDetailed[j];var c=Photo35();
       int score=Diff35(a,b,false),scoreHalf=Diff35(a,b,true);
       comparisons.Add(string.Join("\t",idx,u,side,dist,cam.fieldOfView,eye.x,eye.y,eye.z,score,scoreHalf,Diff35(a,c,false)));
       if(scoreHalf>50||score>420||((idx==497||idx==316)&&u==4&&side==0)){
        Keep35(a,name+"Near");Keep35(b,name+"Far");
       }
     }finally{mf.sharedMesh=original35;}
    }
  }
  System.IO.File.WriteAllLines(outdir+"Edges.tsv",comparisons);
''' + s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
(o/'OffingEdges.cs.txt').write_text(s.replace('Output/OffingVerify','Output/OffingEdges'),encoding='utf8')

