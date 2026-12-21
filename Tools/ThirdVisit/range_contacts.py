"""Probe the actual distance version and inspect both sides of the remaining horizontal contacts."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
tag=sys.argv[1]
assert tag in ['Contacts','Finish']
s=(O/'FarSideWalk.cs.txt').read_text(encoding='utf-8-sig')
i=s.index(' var roster=new List<string>();var cuts=')
j=s.index(' }finally{foreach(var entry7 in restoredLevels)',i)
body=r'''

 var table7=new List<string>{"Mesh\tDistrict\tShader\tFirst\tOther\tSide\tSourceCount\tPacked\tCull\tUp\tDown\tSamples\tFront\tBuried\tPixels\tDelta047\tDelta083\tRepeat\tNearDelta\tCentre\tEye"};
 var occupied7=scene.GetRootGameObjects().SelectMany(z=>z.GetComponentsInChildren<Renderer>(true)).Select(z=>z.gameObject.layer).ToHashSet();
 int empty7=Enumerable.Range(8,24).Reverse().First(z=>!occupied7.Contains(z));
 var clone7=EditorUtility.CreateGameObjectWithHideFlags("Contact",HideFlags.HideAndDontSave);
 try{
  clone7.layer=empty7;var mf7=clone7.AddComponent<MeshFilter>();var mr7=clone7.AddComponent<MeshRenderer>();
  cam.targetTexture=shot;cam.aspect=16f/9;cam.cullingMask=1<<empty7;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.fieldOfView=68;
  foreach(var line7 in System.IO.File.ReadAllLines("Tools/ThirdVisit/Evidence/PlankSides/Opposed.tsv").Skip(1)){
   var parts7=line7.Split('\t');if(parts7.Last()!="other")continue;
   var name7=parts7[1];int first7=int.Parse(parts7[2]),other7=int.Parse(parts7[3]);
   var id7=Array.FindIndex(driver.distant,x=>x.GetComponent<MeshFilter>().sharedMesh.name==name7);
   if(id7<0){table7.Add("missing "+name7);continue;}
   var ref7=driver.distant[id7].GetComponent<MeshFilter>().sharedMesh;
   var obj7=distant[id7];var packed7=obj7.GetComponent<MeshFilter>().sharedMesh;var mat7=obj7.sharedMaterial;
   var cul7=mat7.HasProperty("_KeelSolidCull")?mat7.GetFloat("_KeelSolidCull"):-1;
   clone7.transform.SetPositionAndRotation(obj7.transform.position,obj7.transform.rotation);clone7.transform.localScale=obj7.transform.lossyScale;
   mf7.sharedMesh=packed7;mr7.sharedMaterial=mat7;
   var raw7=ref7.triangles;var verts7=ref7.vertices;
   var quad7=new[]{0,1,2,5}.Select(k=>verts7[raw7[3*first7+k]]).ToArray();
   var centre7=quad7.Aggregate(Vector3.zero,(a,b)=>a+b)*.25f;
   var av7=quad7[1]-quad7[0];var bv7=quad7[3]-quad7[0];if(av7.magnitude>bv7.magnitude){var tmp7=av7;av7=bv7;bv7=tmp7;}
   float height7=Mathf.Clamp(av7.magnitude*1.45f,.4f,1.33f);
   var vs7=packed7.vertices;var t7=packed7.triangles;var up7=0;var down7=0;
   var is7=new bool[t7.Length/3];
   for(int k=0;k<t7.Length;k+=3){
    var a=vs7[t7[k]];var b=vs7[t7[k+1]];var c=vs7[t7[k+2]];
    if(quad7.Contains(a)&&quad7.Contains(b)&&quad7.Contains(c)){
     is7[k/3]=true;if(Vector3.Cross(b-a,c-a).y>0)up7++;else down7++;
    }
   }
   foreach(int side7 in new[]{1,-1}){
    var aim7=obj7.transform.TransformPoint(centre7);
    var eye7=obj7.transform.TransformPoint(centre7+(Vector3.up*side7+bv7.normalized*.45f+av7.normalized*.09f)*height7);
    host.transform.position=eye7;host.transform.LookAt(aim7);
    int front7=0,covered7=0;
    for(int u=1;u<=5;u++)for(int v=1;v<=5;v++){
     var pt=centre7+av7*((u-3)*.1643f)+bv7*((v-3)*.1787f);
     float best=float.PositiveInfinity;int hit=-1;
     for(int k=0;k<t7.Length;k+=3){
      var a=vs7[t7[k]];var b=vs7[t7[k+1]];var c=vs7[t7[k+2]];
      var ab=b-a;var ac=c-a;var ap=pt-a;
      var n=Vector3.Cross(ab,ac);if(Mathf.Abs(n.y)<1e-7f||cul7==2&&n.y*side7<0)continue;
      float how=Vector3.Cross(ap,ac).y/n.y,far7=Vector3.Cross(ab,ap).y/n.y;
      if(how<0||far7<0||how+far7>1)continue;
      float d=height7-(a.y+ab.y*how+ac.y*far7-pt.y)*side7;
      if(d>0&&d<best){hit=k/3;best=d;}
     }
     if(hit>=0){if(is7[hit])front7++;else covered7++;}
    }
    Color32[] read7(float p7){cam.nearClipPlane=p7;return Snap();}
    cam.Render();var a7=read7(.055f);var b7=read7(.047f);var c7=read7(.083f);var d7=read7(.055f);
    var key7="D"+id7+"_"+first7+(side7==1?"A":"B");
    Save(a7,key7);if(Diff(a7,b7)>200)Save(b7,key7+"Other");
    int middle7=0;
    for(int y=245;y<295;y++)for(int x=455;x<505;x++){
     int k=y*960+x;int delta7(Color32 q,Color32 p)=>Math.Abs(q.r-p.r)+Math.Abs(q.g-p.g)+Math.Abs(q.b-p.b);
     if(Math.Max(delta7(a7[k],b7[k]),delta7(a7[k],c7[k]))>60)middle7++;
    }
    table7.Add(string.Join("\t",name7,id7,mat7.shader.name,first7,other7,side7,raw7.Length/3,t7.Length/3,cul7,up7,down7,25,front7,covered7,a7.Count(q=>q.r+q.g+q.b>0),Diff(a7,b7),Diff(a7,c7),Diff(a7,d7),middle7,aim7.ToString("F4"),eye7.ToString("F4")));
   }
  }
  System.IO.File.WriteAllLines(outdir+"Contacts.tsv",table7);
 }finally{UnityEngine.Object.DestroyImmediate(clone7);}
'''
s=(s[:i]+body+s[j:]).replace('FarSideWalk','Range'+tag)
(O/('Range'+tag+'.cs.txt')).write_text(s,encoding='utf-8')
