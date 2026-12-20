"""Isolate the missing pixels at the remaining plank jumps, leaving the far bank and other tower views out."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var log41=new List<string>{"idx\tlevel\tname\tmesh\tmaterial\tfaces\tcenter\tsize\tsubmeshes\tdistrict\tactive\tbatch\tdrawn\tmissing\texcess"};
 var pics41=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/OffingWalk/Eyes.tsv");
 try{
 foreach(var sample41 in new[]{(2924,"RQuay8"),(2929,"RQuay8"),(2921,"Tower1A")}){
    int idx=sample41.Item1;
    string key=sample41.Item2;
    if(key=="Tower1A"){
      cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=68;
      host.transform.position=new Vector3(154,17,3);host.transform.LookAt(new Vector3(133,13,62));
    }else aim(pics41.First(line=>line.StartsWith(key+"\t")).Split('\t'),shot);
    key+=idx;
    ready=false;set(host.transform.position,key);
    OverrideLevel(idx,0);cam.Render();var a=Snap();ResetLevels();
    OverrideLevel(idx,1);var b=Snap();ResetLevels();
    Save(a,key+"Near"); Save(b,key+"Far");
    var lev=members[idx];
    bool Ch(Color32 c,Color32 d)=>Math.Abs(c.r-d.r)+Math.Abs(c.g-d.g)+Math.Abs(c.b-d.b)>60;
    for(int k=0;k<lev.Length;k++){
      OverrideLevel(idx,k);
      var src=Snap();
      foreach(var raw in lev[k].renderers){
       var r=Shown(raw);
       var m=raw.GetComponent<MeshFilter>().sharedMesh;
       int n=0,missing=0,excess=0;
       if(!r.forceRenderingOff&&r.enabled){
        try{
          r.forceRenderingOff=true;
          var omit=Snap();
          for(int j=0;j<a.Length;j++){
           if(!Ch(omit[j],src[j]))continue;
           n++;
           if(!Ch(a[j],b[j]))continue;
           if(k==0&& !Ch(b[j],omit[j]))missing++;
           if(k==1&& !Ch(a[j],omit[j]))excess++;
          }
        }finally{r.forceRenderingOff=false;}
       }
       log41.Add(string.Join("\t",idx,k,raw.name,m.name,raw.sharedMaterial.name,m.triangles.Length/3,raw.bounds.center,raw.bounds.size,m.subMeshCount,live.FindIndex(l=>l.p.Contains(raw)),!r.forceRenderingOff&&r.enabled,r!=raw,n,missing,excess));
      }
      ResetLevels();
    }
 }
 }finally{ResetLevels();}
 System.IO.File.WriteAllLines(outdir+"Layers.tsv",log41);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'PlankSurvey.cs.txt').write_text(s.replace('Output/OffingWalk','Output/PlankSurvey').replace('Output/PlankSurvey/Eyes.tsv','Output/OffingWalk/Eyes.tsv'),encoding='utf8')

