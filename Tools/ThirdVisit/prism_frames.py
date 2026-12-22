"""Measure the cranes separately, holding back the rest of the crossing geometry."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'OffingWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var test41=new List<string>{"target\tgroup\tmember\tview\tdistance\tbeyond\tvisible\tchange1\tchange2\treset\tpoint"};
 var geometry41=new List<string>{"group\tlevel\tname\tmesh\tfaces\tbounds\tmaterial\tbatched"};
 var forks41=renderers.Single(r=>r.name=="Bloom Tuning forks");
 int f41=Array.FindIndex(members,ls=>ls[0].renderers.Contains(forks41));
 var set41=members[f41];
 var m41=set41[1].renderers.Single(r=>r.transform.parent==forks41.transform);
 var e41=set41[2].renderers.Single();
 var ef41=e41.GetComponent<MeshFilter>();
 var prior41=ef41.sharedMesh;
 if(e41.isPartOfStaticBatch||Shown(e41)!=e41||prior41.GetIndexCount(0)!=17071*3)return "Unexpected end";
 var clean41=UnityEngine.Object.Instantiate(prior41);
 clean41.triangles=prior41.triangles.Skip(691*3).ToArray();
 var omit41=set41.Take(2).SelectMany(l=>l.renderers).Where(r=>r!=forks41&&r!=m41).Select(Shown).Distinct().ToArray();
 var off41=omit41.ToDictionary(r=>r,r=>r.forceRenderingOff);
 try{
 ef41.sharedMesh=clean41;
 void Check41(string key,int idx,Renderer item,string view){
    var pt=host.transform.position;
    ready=false;set(pt,key+view);
    foreach(var r in omit41)r.forceRenderingOff=true;
    var dist=Vector3.Distance(pt,centersLocal[idx]);
    int active=Compute(pt)[idx];
    OverrideLevel(idx,0);cam.Render();var before=Snap();
    int shown;
    try{item.forceRenderingOff=true;shown=Diff(Snap(),before);}finally{item.forceRenderingOff=false;}
    ResetLevels();
    OverrideLevel(idx,1);var mid=Snap();ResetLevels();
    OverrideLevel(idx,2);var far41=Snap();ResetLevels();
    OverrideLevel(idx,0);int ctrl=Diff(before,Snap());ResetLevels();
    string label=key+view;
    if(view=="B"||view=="C"||view=="Cross"){
      Save(before,label+"Near");Save(far41,label+"Far");
    }
    test41.Add(string.Join("\t",key,pool[idx].name,item.name,view,dist,active,shown,Diff(before,mid),Diff(mid,far41),ctrl,pt));
 }
 int k41=0;
 foreach(var xz in new[]{new Vector2(120,25),new Vector2(133,62),new Vector2(222,7),new Vector2(275,57),new Vector2(301,95),new Vector2(113,104),new Vector2(228,103),new Vector2(296,-39),new Vector2(162,142)}){
   var c=new Vector3(xz.x,13,xz.y);
   foreach(var dir in new[]{"A","B","C","Cross"}){
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=68;
    host.transform.position=c+(dir=="A"?new Vector3(21,4,-59):dir=="B"?new Vector3(-81,41,28):new Vector3(15,55,133));
    if(dir=="Cross"){
        var d=(c-centersLocal[f41]).normalized;
        host.transform.position=centersLocal[f41]+d*(sizes[f41]/set41[1].screenRelativeTransitionHeight*QualitySettings.lodBias/(2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad/2)));
    }
    host.transform.LookAt(c);
    Check41("Tower"+k41,f41,forks41,dir);
   }
   k41++;
 }
 }finally{
  ResetLevels();
  ef41.sharedMesh=prior41;
  foreach(var kv in off41)kv.Key.forceRenderingOff=kv.Value;
  UnityEngine.Object.DestroyImmediate(clean41);
 }
 System.IO.File.WriteAllLines(outdir+"Check.tsv",test41);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'PrismFrames.cs.txt').write_text(s.replace('Output/OffingWalk','Output/PrismFrames').replace('Output/PrismFrames/Eyes.tsv','Output/OffingWalk/Eyes.tsv'),encoding='utf8')

