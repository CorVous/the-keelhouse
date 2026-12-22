"""Actual current, unreduced and targeted profiles at the development quay. No changes to assets."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace(' IDisposable scope=null;',r'''
 var initial44=gs.Where(g=>g.name=="Long view 990"||g.name=="Long view 999").SelectMany(g=>g.GetLODs()[1].renderers).ToDictionary(r=>r,r=>r.GetComponent<MeshFilter>().sharedMesh);
 IDisposable scope=null;''')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var logs44=new List<string>{"site\tidx\tmode\tfaces\tchange\treset"};
 var eyes44=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/PrismWalk/Eyes.tsv");
 var old44=initial44.Keys.ToDictionary(r=>r,r=>r.GetComponent<MeshFilter>().sharedMesh);
 var cache44=new Dictionary<(Renderer,string),Mesh>();
 Mesh Keep44(Mesh m,Renderer r,bool shallow,float cut){
  var v=m.vertices;var t=m.triangles;
  var parent=new int[v.Length];for(int i=0;i<parent.Length;i++)parent[i]=i;
  int Root(int n){while(parent[n]!=n){parent[n]=parent[parent[n]];n=parent[n];}return n;}
  for(int j=0;j<t.Length;j+=3){int a=Root(t[j]);parent[Root(t[j+1])]=a;parent[Root(t[j+2])]=a;}
  var top=new HashSet<int>();
  for(int i=0;i<v.Length;i++)if(r.localToWorldMatrix.MultiplyPoint3x4(v[i]).y>cut)top.Add(Root(i));
  var sel=new List<int>();
  for(int j=0;j<t.Length;j+=3)if(top.Contains(Root(t[j]))==shallow){sel.Add(t[j]);sel.Add(t[j+1]);sel.Add(t[j+2]);}
  if(sel.Count==0)return null;
  var q=UnityEngine.Object.Instantiate(m);meshes.Add(q);q.triangles=sel.ToArray();return q;
 }
 Mesh Trial44(int idx,Renderer r,string mode44){
  var near=r.transform.parent.GetComponent<MeshRenderer>();
  var full=near.GetComponent<MeshFilter>().sharedMesh;
  if(near.localToWorldMatrix!=r.localToWorldMatrix||Shown(r)!=r)throw new Exception("Transform "+r.name);
  if(mode44=="Stock")return old44[r];
  if(mode44=="Source")return initial44[r];
  if(mode44=="Full")return full;
  if(cache44.TryGetValue((r,mode44),out var shared))return shared;
  Mesh alt=null;
  if(idx==2924){
    var v=full.vertices;var t=full.triangles;var sel=new List<int>();
    for(int j=0;j<t.Length;j+=3){
      var p=r.transform.TransformPoint(v[t[j]]);var b=r.transform.TransformPoint(v[t[j+1]]);var c=r.transform.TransformPoint(v[t[j+2]]);
      var n=Vector3.Cross(b-p,c-p).normalized;
      if(Mathf.Abs(n.y)<.5f&&Mathf.Max((b-p).sqrMagnitude,Mathf.Max((c-b).sqrMagnitude,(p-c).sqrMagnitude))>.49f)continue;
      sel.Add(t[j]);sel.Add(t[j+1]);sel.Add(t[j+2]);
    }
    alt=UnityEngine.Object.Instantiate(full);meshes.Add(alt);alt.triangles=sel.ToArray();
  }else{
    float cut=mode44=="Crown"?-1f:-2.5f;
    var top=Keep44(full,near,true,cut);var low=Keep44(initial44[r],r,false,cut);
    var items=new[]{top,low}.Where(x=>x).Select(x=>new CombineInstance{mesh=x,transform=Matrix4x4.identity}).ToArray();
    alt=new Mesh();meshes.Add(alt);alt.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
    alt.CombineMeshes(items,true,false);
  }
  cache44[(r,mode44)]=alt;return alt;
 }
 try{
 foreach(int idx in new[]{2924,2929}){
  var lev=members[idx];
  foreach(string site in new[]{"Route","Tread","Above","Swim","Below"}){
    if(site=="Route")aim(eyes44.First(a=>a.StartsWith("RQuay8\t")).Split('\t'),shot);
    else{
      var eye=site=="Tread"?new Vector3(94,2,45):site=="Above"?new Vector3(96,30,23):site=="Swim"?new Vector3(97,-.28f,40):new Vector3(96,-3.18f,44);
      cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=84;
      host.transform.position=eye;host.transform.LookAt(new Vector3(116,site=="Below"?-4f:0,41));
    }
    ready=false;set(host.transform.position,site);
    OverrideLevel(idx,0);cam.Render();var a=Snap();ResetLevels();
    Save(a,site+idx+"Close");
    foreach(var mode44 in idx==2924?new[]{"Stock","Source","Edges","Full"}:new[]{"Stock","Source","Crown","Bed","Full"}){
      int faces=0;
      try{
        foreach(var r in lev[1].renderers){
          var m=Trial44(idx,r,mode44);
          r.GetComponent<MeshFilter>().sharedMesh=m;
          faces+=(int)m.GetIndexCount(0)/3;
        }
        OverrideLevel(idx,1);var b=Snap();Save(b,site+idx+mode44);
        ResetLevels();OverrideLevel(idx,0);
        logs44.Add(string.Join("\t",site,idx,mode44,faces,Diff(a,b),Diff(a,Snap())));
      }finally{
        ResetLevels();
        foreach(var r in lev[1].renderers)r.GetComponent<MeshFilter>().sharedMesh=old44[r];
      }
    }
  }
 }
 }finally{ResetLevels();foreach(var kv in old44)kv.Key.GetComponent<MeshFilter>().sharedMesh=kv.Value;}
 System.IO.File.WriteAllLines(outdir+"Pilot.tsv",logs44);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'CovePilot.cs.txt').write_text(s.replace('Output/PrismWalk','Output/CovePilot').replace('Output/CovePilot/Eyes.tsv','Output/PrismWalk/Eyes.tsv'),encoding='utf8')
