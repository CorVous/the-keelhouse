"""Repeat original Shoal VOD poses under a small change of the depth projection only."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
tag=sys.argv[1]
assert tag in ['Pilot','Reserved','SavedPilot','SavedReserved']
s=(O/'FarSideWalk.cs.txt').read_text(encoding='utf-8-sig')
i=s.index(' var roster=new List<string>();var cuts=')
j=s.index(' }finally{foreach(var entry7 in restoredLevels)',i)
body=r'''
 var depthLog=new List<string>{"Pose\tEye\tDiff047\tDiff083\tControl\tBoth\tMaxDelta\tX\tY\tMaxTile\tTileX\tTileY"};
 foreach(var row in System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Shoal/Cues/Report.tsv")){
  var fields=row.Split('\t');string code=fields[0];int offset=int.Parse(fields[8]);
  var pilot7=(code.StartsWith("A013624")||code.StartsWith("B013736"))&&offset==0;
  if(pilot7!=$FLAG)continue;
  cam.nearClipPlane=.055f;aim(fields.Take(8).ToArray(),shot);
  var spot7=host.transform.position+host.transform.right*.032f*offset;
  string label=code+(offset==0?"":offset<0?"L":"R");
  host.transform.position=spot7;ready=false;set(spot7,label);
  cam.Render();var ref7=Snap();var ctrl7=Snap();
  cam.nearClipPlane=.047f;var first7=Snap();
  cam.nearClipPlane=.083f;var next7=Snap();
  cam.nearClipPlane=.055f;var check7=Snap();
  int both=0,maxdelta=0,x7=0,y7=0;
  var bins=new int[30*17];
  int Dist(Color32 a,Color32 b)=>Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b);
  for(int k=0;k<ref7.Length;k++){
   int d1=Dist(ref7[k],first7[k]),d2=Dist(ref7[k],next7[k]);
   if(Math.Max(d1,d2)>60&&Dist(ref7[k],ctrl7[k])<=10&&Dist(ref7[k],check7[k])<=10){
    int x=k%960,y=539-k/960;
    bins[x/32+(y/32)*30]++;
    if(d1>60&&d2>60)both++;
    if(Math.Max(d1,d2)>maxdelta){maxdelta=Math.Max(d1,d2);x7=x;y7=y;}
   }
  }
  int worst=Array.IndexOf(bins,bins.Max());
  depthLog.Add(string.Join("\t",code,offset,Diff(ref7,first7),Diff(ref7,next7),Math.Max(Diff(ref7,ctrl7),Diff(ref7,check7)),both,maxdelta,x7,y7,bins.Max(),worst%30*32,worst/30*32));
  if(offset==0||bins.Max()>20)Save(ref7,label);
  if(bins.Max()>20){
   foreach(var pair in new[]{(ref7,"Source"),(first7,"Short"),(next7,"Long")}){
    pic.SetPixels32(pair.Item1);pic.Apply(false);System.IO.File.WriteAllBytes(outdir+label+pair.Item2+".png",pic.EncodeToPNG());
   }
  }
 }
 System.IO.File.WriteAllLines(outdir+"Depth.tsv",depthLog);
'''
s=(s[:i]+body.replace('$FLAG',str(tag.endswith('Pilot')).lower())+s[j:]).replace('FarSideWalk','Depth'+tag)
(O/('Depth'+tag+'.cs.txt')).write_text(s,encoding='utf-8')
