"""Full-scene checks at real cut distances. Extra very close forced views are stress tests only."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'PrismWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var logs44=new List<string>{"site\tidx\tlevel\tdistance\tauto\tvisible\tchange\treset\teye"};
 var eyes44=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/PrismWalk/Eyes.tsv");
 try{
 foreach(int idx in new[]{793,794,795,796,797,798,800,801,802,803,2923,2924,2929,2930,2931,2932,2933}){
  var lev=members[idx];
  for(int k=0;k<lev.Length-1;k++)
  foreach(string site in new[]{"Over","Water","Deep","Other","Route","Swim","Below"}){
    if(site=="Route"||site=="Swim"||site=="Below"){
      if(idx!=2924&&idx!=2929)continue;
      if(site=="Route")aim(eyes44.First(a=>a.StartsWith("RQuay8\t")).Split('\t'),shot);
      else{
       cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=84;
       host.transform.position=site=="Swim"?new Vector3(97,-.28f,40):new Vector3(96,-3.18f,44);
       host.transform.LookAt(new Vector3(116,site=="Below"?-4f:0,41));
      }
    }else{
      var center=centersLocal[idx];
      cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=site=="Other"?108:84;
      float radius=sizes[idx]*QualitySettings.lodBias/(2*Mathf.Tan(cam.fieldOfView*.5f*Mathf.Deg2Rad)*lev[k].screenRelativeTransitionHeight);
      float y=Mathf.Clamp((site=="Water"?-.32f:site=="Deep"?-3.6f:site=="Other"?2.2f:18f)-center.y,-.9f*radius,.9f*radius);
      float yaw=(site=="Water"?268:site=="Deep"?127:site=="Other"?23:196)+idx%7;
      var dir=Quaternion.Euler(0,yaw,0)*Vector3.forward;
      host.transform.position=center+Vector3.up*y+dir*Mathf.Sqrt(radius*radius-y*y);
      host.transform.LookAt(new Vector3(center.x,idx>=2929&&site!="Deep"?-.8f:center.y,center.z));
    }
    var eye=host.transform.position;
    ready=false;set(eye,site);int natural=Compute(eye)[idx];
    OverrideLevel(idx,k);cam.Render();var a=Snap();ResetLevels();
    OverrideLevel(idx,k+1);var b=Snap();ResetLevels();
    OverrideLevel(idx,-1);var blank=Snap();ResetLevels();
    OverrideLevel(idx,k);var again=Snap();ResetLevels();
    int score=Diff(a,b);
    logs44.Add(string.Join("\t",site,idx,k,Vector3.Distance(eye,centersLocal[idx]),natural,Diff(a,blank),score,Diff(a,again),eye));
    if(score>40||idx>=2923){
      Save(a,site+idx+"L"+k+"a");Save(b,site+idx+"L"+k+"b");
    }
  }
 }
 }finally{ResetLevels();}
 System.IO.File.WriteAllLines(outdir+"Angles.tsv",logs44);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'CoveAngles.cs.txt').write_text(s.replace('Output/PrismWalk','Output/CoveAngles').replace('Output/CoveAngles/Eyes.tsv','Output/PrismWalk/Eyes.tsv'),encoding='utf8')
