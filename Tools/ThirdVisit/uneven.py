"""Exercise lift arrival with uneven frames. Generate after lift_ride.py from project root.
Use pilot first. The other cars and all other phases stay outside that first look.
"""
from pathlib import Path
import sys
import lift_ride
out=lift_ride.T/'Output'
mode=sys.argv[1]
assert mode in ('Pilot','Reserve')
base=(out/'LiftRide.cs.txt').read_text()
base=base[:base.index(' int frames=')]
base=base[:base.index('var logs=')]+r'''var logs=new List<string>{"Tower\tCar\tLeg\tRate\tVR\tHitch\tPause\tFrames\tMiss\tHeightError\tPeakStep\tMaxYaw\tHorizontalWrite\tChimes\tPeerShutDiff\tFirstShared\tLastShared\tWrongGate\tJoinSnap\tCruise\tBoundExcess\tLongestClear\tFail"};
string dir="Tools/ThirdVisit/Output/Uneven/";System.IO.Directory.CreateDirectory(dir);
'''+base[base.index('foreach(var drive in drives)'):]
base=base.replace('foreach(int hz in new[]{30,72,90})foreach(bool vr in new[]{true,false}){',r'''
 foreach(int legId in new[]{0,1,2,3})foreach(int hz in new[]{37,81})foreach(int hitch in new[]{0,1,2}){
 bool pilot=drive.name=="Lift 06"&&legId==0&&passenger==0&&hz==37;
 if(pilot!=$PILOT)continue;
 bool vr=hz==81;
 float pause=hz==37?.52f:.67f;
 float hinge=hitch==0?-.12f:hitch==1?-travel*.5f:drive.dwell-1.20f;
 float from=Mathf.Min(hinge-1f,-2f);
 double epoch=4*(travel+drive.dwell)*1032+(legId+1)*(travel+drive.dwell)-phase;
 int which=(legId+1)%4;
 int floorId=which==3?1:which;if(passenger==1)floorId=2-floorId;
 int slot=2*floorId+passenger;
 float target=height*.5f*floorId;
 var times=new List<float>{from};
 for(int n=1;times.Last()<drive.dwell+1.3f;n++){
  var at=times.Last();
  times.Add(at+(at==hinge?pause:Mathf.Min(at<hinge?hinge-at:1f,(n%3==0?1.4f:.8f)/hz)));
 }
 var peer=new List<bool>();
 float cruise=height*.5f/(travel-Mathf.Min(9f,.45f*travel)),excess=0,runStart=-99,shared=0;
 int diff=0,wrong=0;
 float first=99f,end=-99f,worst=0,maxStep=0,joinSnap=0;
 foreach(int client in new[]{0,1,2}){''')
base=base.replace(' int sends=',' int sends=')
base+=r'''
 var seat=cars[passenger];var foot=Vector3.zero;
 // A landing observer, then a fresh observer joining while the doors rise,
 // then the rider. Each gets its own production fields and clock history.
 for(int k=0;k<times.Count;k++){
  var when=times[k];if(client==1&&when<.9f)continue;
  bool init=last<0;
  interval=k==0?1f/hz:times[k]-times[k-1];
  now=when-from+10;server=epoch+when;
  grounded=true;head=Quaternion.Euler(0,120*Mathf.Sin(now*1.5f),0);
  var step=new Vector3(.86f*Mathf.Cos(now*.7f),0,.75f*Mathf.Sin(now*.42f));
  if(client!=2||k==0)pos=transform.TransformPoint(6f,0,0);
  else if(k==1)pos=seat.TransformPoint(step);
  else pos+=seat.TransformDirection(step-foot);
  foot=step;room=(pos+new Vector3(.48f,.07f,-.29f),originYaw);
  float before=seat.position.y;
  Update();
  bool inside=carDoors[passenger].GetComponent<BoxCollider>().enabled;
  bool outside=shutters[slot].GetComponent<BoxCollider>().enabled;
  bool clear=!inside&&!outside;
  if(inside!=outside||(!outside&&Mathf.Abs(seat.localPosition.y-target)>.001f))wrong++;
  for(int j=0;j<3;j++)if(j!=floorId&&!shutters[2*j+passenger].GetComponent<BoxCollider>().enabled)wrong++;
  if(client==0){peer.Add(clear);continue;}
  if(client==1){
   if(init)joinSnap=Mathf.Abs(seat.localPosition.y-target);
   if(alarms!=0||sends!=0||peer[k]!=clear)wrong++;
   continue;
  }
  if(k>0){
   excess=Mathf.Max(excess,Mathf.Abs(before-seat.position.y)-cruise*1.1f*Mathf.Min(interval,.08f));
   maxStep=Mathf.Max(maxStep,Mathf.Abs(before-seat.position.y));
   if(aboard!=passenger)miss++;
   worst=Mathf.Max(worst,Mathf.Abs(pos.y-seat.position.y));
  }
  if(peer[k]!=clear)diff++;
  if(peer[k]&&clear){if(runStart==-99)runStart=when;shared=Mathf.Max(shared,when-runStart);first=Mathf.Min(first,when);end=when;}else runStart=-99;
 }
 if(client!=2)continue;
 bool ok=wrong==0&&miss==0&&maxYaw<.001f&&horizontalWrite==0&&worst<.003f&&joinSnap<.001f&&alarms==(floorId==1?1:2)&&shared>=10f&&excess<.003f;
 logs.Add(string.Join("\t",drive.name,passenger,legId,hz,vr,hitch,pause,times.Count,miss,worst,maxStep,maxYaw,horizontalWrite,alarms,diff,first,end,wrong,joinSnap,cruise,excess,shared,ok?0:1));
 }
 }
 }finally{UnityEngine.Object.DestroyImmediate(host);}
}
if(logs.Count<2)return "No matched cars";
System.IO.File.WriteAllLines(dir+"$MODE.tsv",logs);
return new{scene.isDirty,trips=logs.Count-1,bad=logs.Count(l=>l.EndsWith("\t1")),one=logs[1]};
'''
assert base.count('$PILOT')==base.count('$MODE')==1
(out/'Uneven.cs.txt').write_text(base.replace('$PILOT',str(mode=='Pilot').lower()).replace('$MODE',mode))

