"""Repeat the installed course and compare each bank at prior and revised thresholds."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'CoveWalk.cs.txt').read_text(encoding='utf-8-sig')
(o/'PileDiveWalk.cs.txt').write_text(s.replace('Output/CoveWalk','Output/PileDiveWalk'),encoding='utf8')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var logs46=new List<string>{"site\tidx\tk\tpass\tfov\tbias\tdistance\tactual\tvisible\tchange\treset\teye"};
 var previous46=System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/Cove/Walk/Pool.tsv");
 try{
 foreach(int idx in new[]{2929,2930,2931,2932,2933}){
  var lev=members[idx];var record46=previous46[idx].Split('\t');
  if(record46[1]!=pool[idx].name||lev.Length!=3||!lev[0].renderers[0].name.StartsWith("Holdfast - bank"))throw new Exception("Roster "+idx);
  var prev=record46[4].Split(' ');
  var center=centersLocal[idx];
  for(int k=0;k<2;k++)
  for(int j=0;j<9;j++)
  for(int step=0;step<2;step++){
    string name46=new[]{"Deep","Floor","Pier","OnDeck","Cross","Chute","Well","Beam","BiasOne"}[j];
    float fov=new[]{84f,86f,80f,84f,92f,98f,105f,110f,112f}[j];
    float bias=j==8?1f:QualitySettings.lodBias;
    float base46=step==0?float.Parse(prev[k],System.Globalization.CultureInfo.InvariantCulture):sizes[idx]/lev[k].screenRelativeTransitionHeight;
    float d=base46*bias/(2*Mathf.Tan(fov*.5f*Mathf.Deg2Rad));
    float y=Mathf.Clamp(new[]{-3.6f,-21,-.22f,3f,-7f,-11f,-18f,-2.5f,-6.2f}[j]-center.y,-.9f*d,.9f*d);
    float yaw=j==0?127+idx%7:new[]{0,285,60,155,302,239,171,344,189}[j]+idx%11;
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov;
    host.transform.position=center+Vector3.up*y+(Quaternion.Euler(0,yaw,0)*Vector3.forward)*Mathf.Sqrt(d*d-y*y);
    host.transform.LookAt((j==2||j==3)?new Vector3(center.x,-.8f,center.z):center);
    var eye=host.transform.position;
    ready=false;set(eye,name46);
    Color32[] See46(int tier){ResetLevels();OverrideLevel(idx,tier);return Snap();}
    cam.Render();var a=See46(k);var b=See46((step==0&&k==1)?1:k+1);var blank=See46(-1);
    int score=Diff(a,b);
    logs46.Add(string.Join("\t",name46,idx,k,step,fov,bias,d,Compute(eye)[idx],Diff(a,blank),score,Diff(a,See46(k)),eye));
    if(score>60||j==0||j==1){
      string stem=name46+idx+"L"+k+"P"+step;
      Save(a,stem+"a");Save(b,stem+"b");
    }
  }
 }
 }finally{ResetLevels();}
 System.IO.File.WriteAllLines(outdir+"Dives.tsv",logs46);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'PileDiveAngles.cs.txt').write_text(s.replace('Output/CoveWalk','Output/PileDiveAngles'),encoding='utf8')
