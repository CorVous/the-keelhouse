"""Isolate lit contributions and time temporary removal sets, using the full production geometry."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
base=(o/'AisleWalkD.cs.txt').read_text(encoding='utf-8-sig')
turn=(t/'Costs/Turn.cs.txt').read_text(encoding='utf-8-sig')
head=base[:base.index(' {\n  results.Clear();')]+turn
tail=base[base.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
scan=(t/'soundings.py').read_text(encoding='utf-8-sig').split("scan=r'''")[1].split("'''")[0]
scan=scan[scan.index(' var eye62='):scan.index(' var estimate62=')]
tag='ShelterPier'
test=r'''
 var scores105=new List<string>{"site\tid\tname\tshader\tmaterial\tfaces\tlevel\tbatch\tdistrict\tdistance\tclearance\tcenter\tsize\tpeak\tover2\tover8\tover32"};
 var single105=new List<string>{"site\tangle\tid\tpeak\tover2\tover8\tover32"};
 var checks105=new List<string>{"site\tangle\tmode\tpeak\tover2\tover8\tover32"};
 var counts105=new List<string>{"site\tmode\tobjects\tfaces"};
 byte[] take105(){
  cam.Render();RenderTexture.active=shot;
  pic.ReadPixels(new Rect(0,0,1920,1080),0,0,false);
  return pic.GetRawTextureData();
 }
 (int peak,int n2,int n8,int n32) Score105(byte[] a,byte[] b){
  int peak=0,n2=0,n8=0,n32=0;
  if(a.Length!=1920*1080*3||b.Length!=a.Length)throw new Exception("Unexpected readback");
  for(int p=0;p<a.Length;p+=3){
   if(a[p]==b[p]&&a[p+1]==b[p+1]&&a[p+2]==b[p+2])continue;
   int v=Math.Max(Math.Max(Math.Abs(a[p]-b[p]),Math.Abs(a[p+1]-b[p+1])),Math.Abs(a[p+2]-b[p+2]));
   if(v>peak)peak=v;
   if(v>2)n2++;if(v>8)n8++;if(v>32)n32++;
  }
  return (peak,n2,n8,n32);
 }
 foreach(var site62 in new[]{"Pier"}){
  foreach(var entry105 in views){
   aim(entry105,shot);ready=false;set(host.transform.position,entry105[0]);
   if(entry105[0]==site62)break;
  }
  if(!views.Any(v=>v[0]==site62))throw new Exception(site62);
  cam.Render();cam.Render();sync();
  $SCAN
  var heading105=host.transform.rotation;
  void Rotate105(float angle){host.transform.rotation=Quaternion.AngleAxis(angle,Vector3.up)*heading105;}
  var sweep105=new[]{0f,-11f,11f};
  var fields105=sweep105.Select(a=>{Rotate105(a);return GeometryUtility.CalculateFrustumPlanes(cam);}).ToArray();
  Rotate105(0);
  int Faces105(MeshRenderer r){
   var m=r.GetComponent<MeshFilter>().sharedMesh;
   if(r.isPartOfStaticBatch)return (int)m.GetIndexCount(r.subMeshStartIndex)/3;
   return Enumerable.Range(0,m.subMeshCount).Sum(j=>(int)m.GetIndexCount(j)/3);
  }
  var frustum105=active62.Where(r=>!hidden62.Contains(r)&&r.sharedMaterial.renderQueue<=2500&&fields105.Any(v=>GeometryUtility.TestPlanesAABB(v,r.bounds))).ToArray();
  var objects105=frustum105.Where(r=>Faces105(r)>=1000).OrderByDescending(r=>Faces105(r)).ToArray();
  if(objects105.Length<100)throw new Exception("No candidates");
  int count105=objects105.Length;
  var peak105=new int[count105];var n2105=new int[count105];var n8105=new int[count105];var n32105=new int[count105];
  foreach(float angle105 in sweep105){
   Rotate105(angle105);cam.Render();sync();
   var raw105=take105();
   var check105=Score105(raw105,take105());
   if(check105.n2!=0)throw new Exception("Control changed "+check105);
   for(int j=0;j<count105;j++){
    var target105=objects105[j];
    if(!GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(cam),target105.bounds))continue;
    try{
     target105.forceRenderingOff=true;
     var q=Score105(raw105,take105());
     peak105[j]=Math.Max(peak105[j],q.peak);
     n2105[j]=Math.Max(n2105[j],q.n2);
     n8105[j]=Math.Max(n8105[j],q.n8);
     n32105[j]=Math.Max(n32105[j],q.n32);
     single105.Add(string.Join("\t",site62,angle105,j,q.peak,q.n2,q.n8,q.n32));
    }finally{target105.forceRenderingOff=false;}
    if(j%75==0)System.IO.File.WriteAllLines(outdir+"Individual.tsv",single105);
   }
   var restored105=Score105(raw105,take105());
   checks105.Add(string.Join("\t",site62,angle105,"Restored",restored105.peak,restored105.n2,restored105.n8,restored105.n32));
   if(restored105.n2!=0)throw new Exception("Scene changed "+restored105);
  }
  Rotate105(0);
  System.IO.File.WriteAllLines(outdir+"Individual.tsv",single105);
  for(int j=0;j<count105;j++){
   var r=objects105[j];
   scores105.Add(string.Join("\t",site62,j,r.name,r.sharedMaterial.shader.name,r.sharedMaterial.name,Faces105(r),tier62.TryGetValue(r,out int level105)?level105:-1,r.isPartOfStaticBatch,distant.Contains(r),Vector3.Distance(eye62,r.bounds.center),Mathf.Sqrt(r.bounds.SqrDistance(eye62)),r.bounds.center.ToString("F2"),r.bounds.size.ToString("F2"),peak105[j],n2105[j],n8105[j],n32105[j]));
  }
  System.IO.File.WriteAllLines(outdir+"Parts.tsv",scores105);
  var groups105=new Dictionary<string,MeshRenderer[]>();
  void Select105(string name,Func<int,bool> accept){
   groups105.Add(name,Enumerable.Range(0,count105).Where(accept).Select(j=>objects105[j]).ToArray());
  }
  Select105("Control",j=>false);
  Select105("Zero",j=>n2105[j]==0);
  Select105("Speck",j=>n8105[j]<=8);
  Select105("Patch",j=>n8105[j]<=128);
  Select105("Light",j=>n8105[j]<=1024);
  Select105("Repeat",j=>false);
  counts105.Add(string.Join("\t",site62,"Frustum",frustum105.Length,frustum105.Sum(Faces105)));
  counts105.Add(string.Join("\t",site62,"Tested",count105,objects105.Sum(Faces105)));
  foreach(var p in groups105)counts105.Add(string.Join("\t",site62,p.Key,p.Value.Length,p.Value.Sum(Faces105)));
  System.IO.File.WriteAllLines(outdir+"Counts.tsv",counts105);
  foreach(float angle105 in new[]{0f,-11f,11f,-9.25f,-5.5f,-2.75f,1.5f,4.75f,8.25f}){
   Rotate105(angle105);cam.Render();sync();
   var raw105=take105();
   foreach(var p in groups105){
    try{
     foreach(var r in p.Value)r.forceRenderingOff=true;
     var q=Score105(raw105,take105());
     if(angle105==0 || p.Key=="Zero"&&q.n2>0)System.IO.File.WriteAllBytes(outdir+site62+p.Key+angle105+".jpg",pic.EncodeToJPG(94));
     checks105.Add(string.Join("\t",site62,angle105,p.Key,q.peak,q.n2,q.n8,q.n32));
    }finally{foreach(var r in p.Value)r.forceRenderingOff=false;}
   }
  }
  Rotate105(0);
  System.IO.File.WriteAllLines(outdir+"Frames.tsv",checks105);
  var modes105=groups105.Keys.ToArray();
  for(int round105=0;round105<8;round105++)for(int step105=0;step105<modes105.Length;step105++){
   string label=modes105[(round105/2+(round105%2==0?step105:modes105.Length-step105-1))%modes105.Length];
   try{
    foreach(var r in groups105[label])r.forceRenderingOff=true;
    Measure(site62,label,round105,48);
   }finally{foreach(var r in groups105[label])r.forceRenderingOff=false;}
  }
  if(active62.Any(r=>r.forceRenderingOff))throw new Exception("State left behind");
  System.IO.File.WriteAllLines(outdir+"Times.tsv",results);
 }
'''.replace('$SCAN',scan)
code=(head+test+tail).replace('Tools/Visit/Output/bench/Output/AisleWalkD','Tools/ThirdVisit/Output/'+tag)
(o/(tag+'.cs.txt')).write_text(code,encoding='utf8')

