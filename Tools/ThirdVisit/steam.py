"""Find which members of the Bloom shore block change at the returning footbridge."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'SteamTemplate.cs.txt').read_text(encoding='utf8')
head=s[:s.index(' var roster=new List<string>')]
end=s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
def emit(tag,part):
 (o/(tag+'.cs.txt')).write_text((head+part+end).replace('Output/VelaWalk','Output/'+tag),encoding='utf8')
pilot=r'''
 var inventory64=new List<string>{"index\tlevel\tname\tparent\tmesh\tmaterial\ttriangles\tbounds_min\tbounds_max\tvisible\tresidual\tnear_edge\tfar_edge\tbatch\tcopy"};
 var track64=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/ShoalSavedReturn/Eyes.tsv");
 var col64=track64.First(z=>z.StartsWith("Shore31\t")).Split('\t');
 aim(col64,shot);var eye64=host.transform.position;
 ready=false;set(eye64,"Shore31");
 int idx64=2920;
 if(members[idx64][0].renderers[0].name!="Bloom 16 By the steam yard")throw new Exception("Wrong group");
 try{
  var pics64=new List<Color32[]>();
  for(int j=0;j<3;j++){OverrideLevel(idx64,j);cam.Render();pics64.Add(Snap());ResetLevels();}
  OverrideLevel(idx64,-1);pics64.Add(Snap());ResetLevels();
  for(int j=0;j<4;j++)Save(pics64[j],"Level"+j);
  var study64=new List<string>{"from\tto\tchanged\tleft\ttop\tright\tbottom"};
  for(int j=0;j<3;j++){
   var a=pics64[j];var b=pics64[j+1];
   int loX=960,loY=540,hiX=-1,hiY=-1;
   var diff=new Color32[a.Length];
   for(int i=0;i<a.Length;i++){
    if(Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b)>60){
     int x=i%960;int y=539-i/960;
     loX=Math.Min(loX,x);loY=Math.Min(loY,y);hiX=Math.Max(hiX,x);hiY=Math.Max(hiY,y);
     diff[i]=new Color32(255,56,13,255);
    }else diff[i]=new Color32((byte)(a[i].r/3),(byte)(a[i].g/3),(byte)(a[i].b/3),255);
   }
   Save(diff,"Diff"+j);
   study64.Add(string.Join("\t",j,j+1,Diff(a,b),loX,loY,hiX,hiY));
  }
  System.IO.File.WriteAllLines(outdir+"Study.tsv",study64);
  for(int j=0;j<3;j++){
   OverrideLevel(idx64,j);int index64=0;
   foreach(var raw in members[idx64][j].renderers){
    var r=Shown(raw);
    var m=raw.GetComponent<MeshFilter>().sharedMesh;
    var vs=m.vertices;var tf=raw.localToWorldMatrix;
    float a=float.PositiveInfinity,b=0;
    foreach(int k in m.triangles){
     var p=tf.MultiplyPoint3x4(vs[k]);float dist=Vector3.Distance(p,eye64);
     a=Mathf.Min(a,dist);b=Mathf.Max(b,Vector3.Distance(p,centersLocal[idx64]));
    }
    oldOff.Add(r,r.forceRenderingOff);r.forceRenderingOff=true;
    var off=Snap();r.forceRenderingOff=oldOff[r];oldOff.Remove(r);
    inventory64.Add(string.Join("\t",index64++,j,raw.name,raw.transform.parent.name,m.name,r.sharedMaterial.name,m.GetIndexCount(0)/3,raw.bounds.min.ToString("F3"),raw.bounds.max.ToString("F3"),Diff(off,pics64[j]),Diff(off,pics64[j==0?1:0]),a,b,r.isPartOfStaticBatch,raw!=r));
   }
   ResetLevels();
  }
  System.IO.File.WriteAllLines(outdir+"Objects.tsv",inventory64);
 }finally{ResetLevels();}
'''
emit('SteamPilot',pilot)

rays=pilot[:pilot.index(' try{')]+r'''
 var rows64=new List<string>{"x\ty\tlevel\tindex\tmesh\tdistance\ttriangle\tworld\tnormalY\tlongest\tplane"};
 var surf64=new List<string>{"level\tmember\tmesh\ttris\tsamples\thits\tabove\tmin\tp50\tp98\tmax"};
 var query64=new List<(Ray ray,int x,int y)>();
 for(int x=620;x<=638;x+=3)for(int y=321;y<=342;y+=3)
   query64.Add((cam.ScreenPointToRay(new Vector3(x+.5f,539-y+.5f,0)),x,y));
 float Hit64(Ray ray,Vector3 a,Vector3 b,Vector3 c){
  var e=b-a;var f=c-a;var h=Vector3.Cross(ray.direction,f);float det=Vector3.Dot(e,h);
  if(Mathf.Abs(det)<1e-8f)return -1;
  var p=ray.origin-a;float u=Vector3.Dot(p,h)/det;
  if(u<0||u>1)return -1;
  var v=Vector3.Cross(p,e);float w=Vector3.Dot(ray.direction,v)/det;
  if(w<0||w+u>1)return -1;
  return Vector3.Dot(f,v)/det;
 }
 var planks64=members[2924][0].renderers.Single(r=>r.name=="Bloom Planks 9");
 (Vector3[] v,int[] t) Read64(Renderer r){
  var m=r.GetComponent<MeshFilter>().sharedMesh;var tf=r.localToWorldMatrix;
  return (m.vertices.Select(p=>tf.MultiplyPoint3x4(p)).ToArray(),m.triangles);
 }
 var board64=Read64(planks64);
 var samples64=new List<Vector3>();
 for(int j=0;j<board64.t.Length;j+=3){
  var a=board64.v[board64.t[j]];var b=board64.v[board64.t[j+1]];var c=board64.v[board64.t[j+2]];
  var normal=Vector3.Cross(b-a,c-a).normalized;
  if(Mathf.Abs(normal.y)>.94f)samples64.Add((a+b+c)/3f);
 }
 foreach(int cluster64 in new[]{2920,2924}){
  for(int k=0;k<3;k++){
   int j=-1;
   foreach(var raw in members[cluster64][k].renderers){
    j++;var box=raw.bounds;box.Expand(.01f);
    if(!query64.Any(z=>box.IntersectRay(z.ray))&&!box.Intersects(planks64.bounds))continue;
    var geo=Read64(raw);var m=raw.GetComponent<MeshFilter>().sharedMesh;
    var heights=Enumerable.Repeat(-100f,samples64.Count).ToArray();
    for(int n=0;n<geo.t.Length;n+=3){
     var a=geo.v[geo.t[n]];var b=geo.v[geo.t[n+1]];var c=geo.v[geo.t[n+2]];
     var face=Vector3.Cross(b-a,c-a).normalized;
     var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
     float span=Mathf.Max((b-a).magnitude,(c-a).magnitude,(c-b).magnitude);
     foreach(var z in query64){
      float dist=Hit64(z.ray,a,b,c);
      if(dist<0||dist>70)continue;
      var point=z.ray.GetPoint(dist);
      rows64.Add(string.Join("\t",z.x,z.y,cluster64+"L"+k,j,m.name,dist,n/3,point.ToString("F4"),face.y,span,a.ToString("F3")+" "+b.ToString("F3")+" "+c.ToString("F3")));
     }
     if(Mathf.Abs(face.y)<.8f||cluster64==2924)continue;
     for(int w=0;w<samples64.Count;w++){
      var q=samples64[w];
      if(q.x<lo.x||q.x>hi.x||q.z<lo.z||q.z>hi.z)continue;
      float gap=Hit64(new Ray(q+Vector3.up,Vector3.down),a,b,c);
      if(gap>=0&&gap<2)heights[w]=Mathf.Max(heights[w],1-gap);
     }
    }
    var gaps=heights.Where(x=>x>-90).OrderBy(x=>x).ToArray();
    if(gaps.Length>0)surf64.Add(string.Join("\t",k,j,m.name,geo.t.Length/3,samples64.Count,gaps.Length,gaps.Count(x=>x>=-.002f),gaps.First(),gaps[gaps.Length/2],gaps[gaps.Length*98/100],gaps.Last()));
   }
  }
 }
 System.IO.File.WriteAllLines(outdir+"Rays.tsv",rows64);
 System.IO.File.WriteAllLines(outdir+"Gaps.tsv",surf64);
'''
emit("SteamRays",rays)

family=pilot[:pilot.index(' var track64')]+rays[rays.index(' float Hit64'):rays.index(' var planks64=')]+rays[rays.index(' (Vector3[] v'):rays.index(' var board64=')]+r'''
 var fit64=new List<string>{"jetty\tid\tlevel\tsamples\tabove\tclear\tabsent\tp50\tp98\tmax\tjump0\tjump1"};
 foreach(int id64 in new[]{2920,2921,2922}){
  for(int k=0;k<3;k++)foreach(var r in members[id64][k].renderers){
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   inventory64.Add(string.Join("\t",id64,k,r.name,r.transform.parent.name,m.name,r.sharedMaterial.name,m.GetIndexCount(0)/3,r.bounds.min.ToString("F3"),r.bounds.max.ToString("F3")));
  }
 }
 System.IO.File.WriteAllLines(outdir+"Geometry.tsv",inventory64);
 for(int jetty=3;jetty<=15;jetty++){
  int id64=jetty<=6?2921:jetty<=9?2920:2922;
  var slats=members[2924][0].renderers.Single(r=>r.name=="Bloom Planks "+jetty);
  var board64=Read64(slats);
  var samples64=new List<Vector3>();
  for(int j=0;j<board64.t.Length;j+=3){
   var a=board64.v[board64.t[j]];var b=board64.v[board64.t[j+1]];var c=board64.v[board64.t[j+2]];
   if(Vector3.Cross(b-a,c-a).normalized.y>.94f)samples64.Add((a+b+c)/3f);
  }
  var focus64=slats.bounds.center;focus64.y=.35f;
  var vantage64=focus64+(jetty<=6?new Vector3(14,16,34):new Vector3(19,15,24));
  cam.targetTexture=shot;cam.fieldOfView=57;cam.aspect=16f/9;host.transform.position=vantage64;host.transform.LookAt(focus64);
  ready=false;set(vantage64,"Planks"+jetty);
  var pics64=new List<Color32[]>();
  for(int k=0;k<3;k++){
   OverrideLevel(id64,k);OverrideLevel(2924,0);cam.Render();pics64.Add(Snap());ResetLevels();
   Save(pics64[k],"Cross"+jetty+"L"+k);
   var heights=Enumerable.Repeat(-100f,samples64.Count).ToArray();
   foreach(var raw in members[id64][k].renderers){
    var box=raw.bounds;box.Expand(2f);
    if(!box.Intersects(slats.bounds))continue;
    var geo=Read64(raw);
    for(int n=0;n<geo.t.Length;n+=3){
     var a=geo.v[geo.t[n]];var b=geo.v[geo.t[n+1]];var c=geo.v[geo.t[n+2]];
     if(Mathf.Abs(Vector3.Cross(b-a,c-a).normalized.y)<.01f)continue;
     var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
     if(lo.y>1.6f||hi.y<-.8f)continue;
     for(int w=0;w<samples64.Count;w++){
      var q=samples64[w];if(q.x<lo.x||q.x>hi.x||q.z<lo.z||q.z>hi.z)continue;
      float gap=Hit64(new Ray(q+Vector3.up,Vector3.down),a,b,c);
      if(gap>=0&&gap<2)heights[w]=Mathf.Max(heights[w],1-gap);
     }
    }
   }
   System.IO.File.WriteAllLines(outdir+"Heights"+jetty+"L"+k+".txt",heights.Select(v=>v.ToString("R")));
   var gaps=heights.Where(x=>x>-90).OrderBy(x=>x).ToArray();
   fit64.Add(string.Join("\t",jetty,id64,k,heights.Length,gaps.Count(x=>x>=-.002f),gaps.Count(x=>x<-.002f),heights.Length-gaps.Length,gaps.ElementAtOrDefault(gaps.Length/2),gaps.ElementAtOrDefault(gaps.Length*98/100),gaps.LastOrDefault(),Diff(pics64[0],pics64[k]),k==0?0:Diff(pics64[k-1],pics64[k])));
  }
  System.IO.File.WriteAllLines(outdir+"Deck.tsv",fit64);
 }
'''
for name in ['SteamBase','SteamTest']:emit(name,family)


walk=s.replace('Output/VelaWalk','Output/SteamWalk').replace('||score>120','||key=="RShore31"||score>120')
assert walk.count('key=="RShore31"')>=1
(o/'SteamWalk.cs.txt').write_text(walk,encoding='utf8')

inspect=family[:family.index(' var fit64=')]+r'''
 var errors64=new List<string>{"jetty\tlevel\tslat\tcenter\tmesh\tface\theight\tnormalY\ta\tb\tc"};
 var contact64 = new[]{(4,1,new[]{968,1077}),(4,2,new[]{278,279,421}),(6,1,new[]{359,779,870,871}),(6,2,new[]{91,93})};
 foreach(var item in contact64){
  var jetty=item.Item1;var level64=item.Item2;
  var slats=members[2924][0].renderers.Single(r=>r.name=="Bloom Planks "+jetty);
  var board64=Read64(slats);
  var samples64=new List<Vector3>();
  for(int j=0;j<board64.t.Length;j+=3){
   var a=board64.v[board64.t[j]];var b=board64.v[board64.t[j+1]];var c=board64.v[board64.t[j+2]];
   if(Vector3.Cross(b-a,c-a).normalized.y>.94f)samples64.Add((a+b+c)/3f);
  }
  foreach(int k in new[]{0,level64}){
   foreach(var raw in members[2921][k].renderers){
    var geo=Read64(raw);
    for(int n=0;n<geo.t.Length;n+=3){
     var a=geo.v[geo.t[n]];var b=geo.v[geo.t[n+1]];var c=geo.v[geo.t[n+2]];
     foreach(int z in item.Item3){
      var q=samples64[z];
      float dist=Hit64(new Ray(q+Vector3.up*7,Vector3.down),a,b,c);
      if(dist<0||dist>7.25f)continue;
      errors64.Add(string.Join("\t",jetty,k,z,q.ToString("F3"),raw.GetComponent<MeshFilter>().sharedMesh.name,n/3,7-dist,Vector3.Cross(b-a,c-a).normalized.y,a.ToString("F3"),b.ToString("F3"),c.ToString("F3")));
     }
    }
   }
  }
  if(level64==2&&jetty==6){
   var focus64=samples64[91];
   foreach(int side in new[]{-1,1}){
    var vantage64=focus64+new Vector3(3,4,6*side);
    cam.targetTexture=shot;cam.fieldOfView=60;cam.aspect=16f/9;host.transform.position=vantage64;host.transform.LookAt(focus64);
    ready=false;set(vantage64,"Landing");
    for(int k=0;k<3;k++){
     OverrideLevel(2921,k);OverrideLevel(2924,0);cam.Render();Save(Snap(),"Side"+side+"L"+k);ResetLevels();
    }
   }
  }
 }
 System.IO.File.WriteAllLines(outdir+"Checks.tsv",errors64);
'''
emit("SteamCheck",inspect)

# The fifth tide climbs to the market. Cover the entire ramp and two additional
# off-centre samples per upward triangle, including the ends of the boards.
grade=family.replace('if(lo.y>1.6f||hi.y<-.8f)continue;','').replace('normalized.y>.94f)samples64.Add((a+b+c)/3f);', '''normalized.y>.75f){
   var ctr=(a+b+c)/3f;
   var longest=new[]{a,b,c}.OrderByDescending(v=>(v-ctr).sqrMagnitude).ToArray();
   samples64.Add(ctr);samples64.Add(Vector3.Lerp(ctr,longest[0],.63f));samples64.Add(Vector3.Lerp(ctr,longest[1],.63f));
  }''').replace('focus64.y=.35f;', 'focus64.y=.35f;').replace('var pics64=new List<Color32[]>();','''if(jetty==6){
   var rise64=samples64.OrderBy(x=>Vector3.Distance(x,new Vector3(103.5f,2.2f,127.6f))).First();
   foreach(int sign in new[]{-1,1}){
    var from64=rise64+new Vector3(3,4,6*sign);
    host.transform.position=from64;host.transform.LookAt(rise64);
    ready=false;set(from64,"Grade");
    for(int k=0;k<3;k++){
     OverrideLevel(id64,k);OverrideLevel(2924,0);cam.Render();Save(Snap(),"Ramp"+sign+"L"+k);ResetLevels();
    }
   }
   host.transform.position=vantage64;host.transform.LookAt(focus64);ready=false;set(vantage64,"Planks"+jetty);
  }
  var pics64=new List<Color32[]>();''')
assert '1.6f||hi' not in grade and 'longest[1]' in grade
for tag in ('SteamGrade','SteamRise'):emit(tag,grade)

