"""Use bank 22 as a calibration site. Other banks and the new dive directions stay reserved."""
from pathlib import Path
o=Path(__file__).resolve().parent/'Output'
s=(o/'CoveWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s.replace(' IDisposable scope=null;',r'''
 var auth45=gs.Single(g=>g.name=="Long view 1003").GetLODs()[1].renderers.Single().GetComponent<MeshFilter>().sharedMesh;
 IDisposable scope=null;''')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 var logs45=new List<string>{"angle\ty\tdistance\tvisible\tcove\tauthored\treset"};
 int ix45=2933;var lev45=members[ix45];var mid45=lev45[1].renderers.Single();
 if(Shown(mid45)!=mid45)throw new Exception("Static batch");
 var mf45=mid45.GetComponent<MeshFilter>();var cove45=mf45.sharedMesh;
 try{
 foreach(int yaw in new[]{127+ix45%7,223,52})
 foreach(int h in new[]{-4,-19,1})
 foreach(int d in new[]{50,65,80,95,110,125,140,155,170}){
  cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=84;
  var center=centersLocal[ix45];float y=h-center.y;
  host.transform.position=center+Vector3.up*y+(Quaternion.Euler(0,yaw,0)*Vector3.forward)*Mathf.Sqrt(d*d-y*y);
  host.transform.LookAt(h==1?new Vector3(center.x,-.8f,center.z):center);
  ready=false;set(host.transform.position,"sound");
  Color32[] See45(int n){ResetLevels();OverrideLevel(ix45,n);return Snap();}
  cam.Render();var a=See45(0);var b=See45(1);var hidden=See45(-1);
  mf45.sharedMesh=auth45;var c=See45(1);mf45.sharedMesh=cove45;
  logs45.Add(string.Join("\t",yaw,h,d,Diff(a,hidden),Diff(a,b),Diff(a,c),Diff(a,See45(0))));
  if(h==-4&&yaw<180&&(d==50||d==110)){Save(a,"Dive"+d+"Near"); Save(c,"Dive"+d+"Auth");}
 }
 }finally{ResetLevels();mf45.sharedMesh=cove45;}
 System.IO.File.WriteAllLines(outdir+"Pilot.tsv",logs45);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'SoundingPilot.cs.txt').write_text(s.replace('Output/CoveWalk','Output/SoundingPilot'),encoding='utf8')
