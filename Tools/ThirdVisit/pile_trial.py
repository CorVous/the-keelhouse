"""One-bank trial of the existing local distance controller. Never bind to the saved scene."""
from pathlib import Path
o=Path(__file__).resolve().parent/'Output'
s=(o/'PileDiveWalk.cs.txt').read_text(encoding='utf-8-sig')
s=s[:s.index(' var roster=new List<string>();var cuts=')]+r'''
 int test47=2932;
 var levels47=members[test47];
 var anchor47=centers[242];
 var marks47=centersLocal[test47];
 var fine47=levels47[0].renderers.Single();
 var fi47=fine47.GetComponent<MeshFilter>().sharedMesh;
 var slots47=levels47.Skip(1).Select(l=>l.renderers.Single()).ToArray();
 var targets47=slots47.Select(r=>r.GetComponent<MeshFilter>()).ToArray();
 var saved47=targets47.Select(f=>f.sharedMesh).ToArray();
 var detailed47=slots47.Select(r=>{
  if(Shown(r)!=r||r.GetComponent<Collider>()||r.sharedMaterial!=fine47.sharedMaterial)throw new Exception("Filter");
  if(r.localToWorldMatrix==fine47.localToWorldMatrix)return fi47;
  var m=new Mesh();meshes.Add(m);m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
  m.CombineMeshes(new[]{new CombineInstance{mesh=fi47,transform=r.worldToLocalMatrix*fine47.localToWorldMatrix}},true,true);
  return m;
 }).ToArray();
 var oldF47=previewSky.skylineFilters;var oldD47=previewSky.skylineDetailed;var oldR47=previewSky.skylineReduced;
 var oldID47=previewSky.skylineDistricts;var oldE47=previewSky.skylineEntry;var oldX47=previewSky.skylineExit;
 float rad47=Mathf.Sqrt(fi47.vertices.Max(v=>(fine47.transform.TransformPoint(v)-anchor47).sqrMagnitude));
 float inner47=Mathf.Ceil(rad47+52);float outer47=inner47+18;
 var logs47=new List<string>{"site\tangle\tbias\tfov\tdistance\tanchor\ttier\tvisible\tchange\treset\tactive\teye"};
 try{
  previewSky.skylineFilters=oldF47.Concat(targets47).ToArray();
  previewSky.skylineDetailed=oldD47.Concat(detailed47).ToArray();
  previewSky.skylineReduced=oldR47.Concat(saved47).ToArray();
  previewSky.skylineDistricts=oldID47.Concat(new[]{242,242}).ToArray();
  previewSky.skylineEntry=oldE47.Concat(Enumerable.Repeat(inner47*inner47,2)).ToArray();
  previewSky.skylineExit=oldX47.Concat(Enumerable.Repeat(outer47*outer47,2)).ToArray();
  for(int j=0;j<5;j++)
  for(int k=0;k<4;k++){
    float fov=j==0?112f:j==1?92f:j==2?101f:j==3?85f:79f;
    float bias=j<2?1f:j==2?1.5f:2f;
    float yaw=new[]{195,176,123,262,29}[j];
    bool entry=k==2;
    var origin=k<2?marks47:anchor47;
    float d=k<2?sizes[test47]*bias/(2*Mathf.Tan(fov*.5f*Mathf.Deg2Rad)*levels47[k].screenRelativeTransitionHeight):(entry?inner47-.5f:outer47+.5f);
    float y=Mathf.Clamp(new[]{-6.2f,-14f,-4f,-29f,-9f}[j]-origin.y,-.9f*d,.9f*d);
    var toward=(Quaternion.Euler(0,yaw,0)*Vector3.forward);
    if(k>1)toward=Quaternion.Euler(0,(j-2)*11f,0)*Vector3.ProjectOnPlane(marks47-anchor47,Vector3.up).normalized;
    cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov;
    host.transform.position=origin+Vector3.up*y+toward*Mathf.Sqrt(d*d-y*y);host.transform.LookAt(marks47);
    var eye=host.transform.position;
    ready=false;set(eye,"anchor");
    for(int tick=0;tick<previewSky.skylineFilters.Length;tick++)driveSky(eye);
    int tier=k;
    if(k>=2){
      float dist=Vector3.Distance(eye,marks47);
      tier=Array.FindIndex(levels47,l=>sizes[test47]*bias>=dist*2*Mathf.Tan(fov*.5f*Mathf.Deg2Rad)*l.screenRelativeTransitionHeight);
    }
    int on47=Enumerable.Range(0,2).Count(i=>targets47[i].sharedMesh==detailed47[i]);
    if(on47!=0&&on47!=2)throw new Exception("Partial");
    Color32[] See47(int i){ResetLevels();OverrideLevel(test47,i);return Snap();}
    cam.Render();var a=See47(tier);var blank=See47(-1);
    if(k>=2)for(int z=0;z<2;z++)targets47[z].sharedMesh=on47==0?detailed47[z]:saved47[z];
    var b=See47(k<2?k+1:tier);
    for(int z=0;z<2;z++)targets47[z].sharedMesh=on47==0?saved47[z]:detailed47[z];
    logs47.Add(string.Join("\t",k<2?"Cut"+k:entry?"Enter":"Leave",j,bias,fov,d,Vector3.Distance(eye,anchor47),tier,Diff(a,blank),Diff(a,b),Diff(a,See47(tier)),on47,eye));
    ResetLevels();
    if(j==0||Diff(a,b)>120){Save(a,"Probe"+j+"K"+k+"a");Save(b,"Probe"+j+"K"+k+"b");}
  }
 }finally{
  ResetLevels();
  previewSky.skylineFilters=oldF47;previewSky.skylineDetailed=oldD47;previewSky.skylineReduced=oldR47;
  previewSky.skylineDistricts=oldID47;previewSky.skylineEntry=oldE47;previewSky.skylineExit=oldX47;
  for(int z=0;z<2;z++)targets47[z].sharedMesh=saved47[z];
 }
 System.IO.File.WriteAllLines(outdir+"Trial.tsv",logs47);
''' +s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
(o/'PileTrial.cs.txt').write_text(s.replace('Output/PileDiveWalk','Output/PileTrial'),encoding='utf8')
