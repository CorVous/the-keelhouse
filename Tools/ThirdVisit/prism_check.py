"""Check all Crossing boards and all nine crane profiles at two distances."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var test41=new List<string>{"target\tgroup\tmember\tview\tdistance\tbeyond\tvisible\tchange1\tchange2\treset\tpoint"};
 var geometry41=new List<string>{"group\tlevel\tname\tmesh\tfaces\tbounds\tmaterial\tbatched"};
 var all41=renderers.Where(r=>r.transform.parent&&r.transform.parent.name=="The Crossing").ToArray();
 var ids41=new HashSet<int>();
 var samples41=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/OffingWalk/Eyes.tsv");
 try{
 void Check41(string key,int idx,Renderer item,string view){
    var pt=host.transform.position;
    ready=false;set(pt,key+view);
    var dist=Vector3.Distance(pt,centersLocal[idx]);
    int active=Compute(pt)[idx];
    var l=members[idx];
    OverrideLevel(idx,0);cam.Render();var before=Snap();
    var r=Shown(item);
    int shown=0;
    if(!r.forceRenderingOff&&r.enabled){
       try{r.forceRenderingOff=true;shown=Diff(Snap(),before);}finally{r.forceRenderingOff=false;}
    }
    ResetLevels();
    OverrideLevel(idx,1);var mid=Snap();ResetLevels();
    Color32[] far41=null;
    if(l.Length==3){OverrideLevel(idx,2);far41=Snap();ResetLevels();}
    OverrideLevel(idx,0);int ctrl=Diff(before,Snap());ResetLevels();
    string label=key+view;
    if(view=="Walk"||view=="Left"||view=="A"){
      Save(before,label+"Near");Save(mid,label+"Mid");if(far41!=null)Save(far41,label+"Far");
    }
    test41.Add(string.Join("\t",key,pool[idx].name,item.name,view,dist,active,shown,Diff(before,mid),far41==null?-1:Diff(mid,far41),ctrl,pt));
 }
 var forks41=renderers.Single(r=>r.name=="Bloom Tuning forks");
 int f41=Array.FindIndex(members,ls=>ls[0].renderers.Contains(forks41));ids41.Add(f41);
 foreach(var sample in new[]{("RQuay35",forks41),("RYera23",all41.Single(r=>r.name=="Tide Reeds"))}){
   aim(samples41.First(s=>s.StartsWith(sample.Item1+"\t")).Split('\t'),shot);
   Check41(sample.Item1,Array.FindIndex(members,ls=>ls[0].renderers.Contains(sample.Item2)),sample.Item2,"Walk");
 }
 int n41=0;
 foreach(var r in all41){
   int idx=Array.FindIndex(members,ls=>ls[0].renderers.Contains(r));
   var p=r.bounds.center;
   var normal=r.bounds.size.x>r.bounds.size.z?Vector3.forward:Vector3.right;
   foreach(int dir in new[]{1,-1}){
     cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=75;
     host.transform.position=p+normal*(dir*18)+new Vector3(3,-1,3);
     host.transform.LookAt(p);
     string label="Board"+n41;
     string side=dir==1?"Left":"Right";
     if(idx>=0&&members[idx].Length==2){
       ids41.Add(idx);Check41(label,idx,r,side);
     }else{
       ready=false;set(host.transform.position,label+side);cam.Render();
       var base41=Snap();int visibility41=0;
       if(!r.forceRenderingOff&&r.enabled){
         try{r.forceRenderingOff=true;visibility41=Diff(base41,Snap());}finally{r.forceRenderingOff=false;}
       }
       test41.Add(string.Join("\t",label,"Single",r.name,side,18,"-",visibility41,-1,-1,Diff(base41,Snap()),p));
     }
   }
   n41++;
 }
 int k41=0;
 foreach(var xz in new[]{new Vector2(120,25),new Vector2(133,62),new Vector2(222,7),new Vector2(275,57),new Vector2(301,95),new Vector2(113,104),new Vector2(228,103),new Vector2(296,-39),new Vector2(162,142)}){
   var c=new Vector3(xz.x,13,xz.y);
   foreach(var dir in new[]{"A","B","C"}){
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=68;
    host.transform.position=c+(dir=="A"?new Vector3(21,4,-59):dir=="B"?new Vector3(-81,41,28):new Vector3(15,55,133));
    host.transform.LookAt(c);
    Check41("Tower"+k41,f41,forks41,dir);
   }
   k41++;
 }
 foreach(int i in ids41){
  for(int j=0;j<members[i].Length;j++)foreach(var r in members[i][j].renderers){
    var m=r.GetComponent<MeshFilter>().sharedMesh;
    geometry41.Add(string.Join("\t",pool[i].name,j,r.name,m.name,m.triangles.Length/3,r.bounds.size,r.sharedMaterial.name,Shown(r).isPartOfStaticBatch));
  }
 }
 }finally{ResetLevels();}
 System.IO.File.WriteAllLines(outdir+"Check.tsv",test41);
 System.IO.File.WriteAllLines(outdir+"Models.tsv",geometry41);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'PrismCheck.cs.txt').write_text(s.replace('Output/OffingWalk','Output/PrismCheck').replace('Output/PrismCheck/Eyes.tsv','Output/OffingWalk/Eyes.tsv'),encoding='utf8')

