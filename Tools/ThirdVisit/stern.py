"""Anatomy of the six remaining walk flags. Keep alternate groups and oblique views for validation."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(t/'SteamTemplate.cs.txt').read_text(encoding='utf8').replace('Output/VelaWalk','Output/SteamWalk').replace('||score>120','||key=="RShore31"||score>120')
head=s[:s.index(' var roster=new List<string>')]
end=s[s.index(' }finally{foreach(var entry7 in restoredLevels)'):]
body=r'''
 var input68 = "Tools/ThirdVisit/Evidence/Steam/Walk/";
 var eyes68=System.IO.File.ReadAllLines(input68+"Eyes.tsv").Select(x=>x.Split('\t')).ToDictionary(x=>x[0]);
 var cuts68=System.IO.File.ReadAllLines(input68+"Cuts.tsv").Select(x=>x.Split('\t')).ToArray();
 var pilots68=new HashSet<int>{250,1066,2269,2628,2703};
 var list68=new List<string>{"flag\tgroup\tlevel\tname\tmaterial\tmesh\tfaces\tclosest\tvisible\tmin\tmax\tbatch\tcopy"};
 var steps68=new List<string>{"flag\tgroup\tprior\tcurrent\tchanged\tclose_mid\tmid_end\tend_away"};
 var family68=new List<string>{"id\tname\tpartition\tlevels\ttriangles\tmaterials"};
 for(int i=0;i<pool.Length;i++){
  var render=members[i][0].renderers;
  if(!render.Any(r=>r&&(r.name.StartsWith("Cabin ")||r.name.StartsWith("Gauge walk meridian ")||r.name.StartsWith("Inlay Landing ")||r.name.StartsWith("Hearth Roof and frame ")||r.name.EndsWith(" chart"))))continue;
  family68.Add(string.Join("\t",i,string.Join("+",render.Select(r=>r.name)),pilots68.Contains(i)?"pilot":"reserve",members[i].Length,string.Join(" ",members[i].Select(l=>l.renderers.Sum(r=>(long)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)/3))),string.Join("+",render.Select(r=>r.sharedMaterial.name))));
 }
 System.IO.File.WriteAllLines(outdir+"Family.tsv",family68);
 foreach(var key68 in new[]{"RRoad66","WCloth59","RCloth71","RUpper4","WYera13","RQuay27"}){
  var row68=cuts68.Single(c=>c[0]==key68&&int.Parse(c[4])>90);
  int index68=int.Parse(row68[1]),start68=int.Parse(row68[2]),finish68=int.Parse(row68[3]);
  if(!pilots68.Contains(index68))throw new Exception(key68);
  aim(eyes68[key68],shot);var eye68=host.transform.position;
  ready=false;set(eye68,key68);
  var frames68=new List<Color32[]>();
  for(int k=0;k<=members[index68].Length;k++){
   bool away=k==members[index68].Length;
   OverrideLevel(index68,away?-1:k);cam.Render();var frame=Snap();frames68.Add(frame);Save(frame,key68+"L"+k);
   if(!away)foreach(var raw in members[index68][k].renderers){
    var r=Shown(raw);var m=raw.GetComponent<MeshFilter>().sharedMesh;
    oldOff.Add(r,r.forceRenderingOff);r.forceRenderingOff=true;
    var hidden=Snap();r.forceRenderingOff=oldOff[r];oldOff.Remove(r);
    var world=raw.localToWorldMatrix;var v=m.vertices;
    var dist=m.triangles.Min(j=>Vector3.Distance(eye68,world.MultiplyPoint3x4(v[j])));
    list68.Add(string.Join("\t",key68,index68,k,raw.name,r.sharedMaterial.name,m.name,m.GetIndexCount(0)/3,dist,Diff(frame,hidden),raw.bounds.min.ToString("F3"),raw.bounds.max.ToString("F3"),r.isPartOfStaticBatch,raw!=r));
   }
   ResetLevels();
  }
  steps68.Add(string.Join("\t",key68,index68,start68,finish68,Diff(frames68[start68],frames68[finish68]),Diff(frames68[0],frames68[1]),Diff(frames68[1],frames68[2]),frames68.Count>3?Diff(frames68[2],frames68[3]):-1));
 }
 System.IO.File.WriteAllLines(outdir+"Parts.tsv",list68);
 System.IO.File.WriteAllLines(outdir+"Steps.tsv",steps68);
'''
for label in ['SternStock','SternTest']:
 (o/(label+'.cs.txt')).write_text((head+body+end).replace('Output/SteamWalk','Output/'+label),encoding='utf8')

mask=s[s.index(' var roster=new List<string>'):s.index(' foreach(string walk8 in new[]{"Saved","SavedReturn"}')]
i=mask.index('var test9=')
mask=mask[:i]+'''var all9=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternStock/Family.tsv").Skip(1).Select(z=>int.Parse(z.Split('\\t')[0])).ToArray();
    if(all9.Length!=58||all9.Distinct().Count()!=58)throw new Exception("Group count");
    foreach(int idx9 in all9){
     '''+mask[mask.index('var origin9='):]
mask=mask[:mask.index('dir9<((')]+'dir9<7;'+mask[mask.index('dir9++)for(int k='):]
mask=mask.replace('if((dir9==0||dir9==2||dir9==6||dir9==10)','if(new[]{250,244,1066,1087,2269,2266,2628,2629,2703,2713}.Contains(idx9)&&(dir9==0||dir9==2)')
for label in ['SternBaseline','SternFinal']:
 (o/(label+'.cs.txt')).write_text((head+mask+end).replace('Output/SteamWalk','Output/'+label),encoding='utf8')

trial=body[:body.index(' var pilots68=')]+r'''
 var sweep68=new List<string>{"id\tview\tspan\tfaces\tnear_diff\tmid_diff\tfar_diff\twithout"};
 var get68=skyType.GetMethod("LongMembers",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
 foreach(var key68 in new[]{"RRoad66","WCloth59","WYera13","RUpper4"}){
  var row=cuts68.Single(c=>c[0]==key68&&int.Parse(c[4])>90);
  int id68=int.Parse(row[1]);
  var levels68=members[id68];bool hearth68=id68==1066;
  int from68=hearth68?1:0;
  var source68=levels68[from68].renderers.Single();
  if(Shown(source68)!=source68||source68.isPartOfStaticBatch)throw new Exception("copy "+key68);
  var filter68=source68.GetComponent<MeshFilter>();
  var full68=filter68.sharedMesh;
  var spans68=id68==2269?new[]{.5f,1f,1.5f,2f,3f,4f,6f,8f}:new[]{.08f,.12f,.16f,.18f,.22f,.25f,.28f,.32f,.35f,.40f,.48f,.68f,.90f,1.12f};
  var temps68=new Dictionary<float,Mesh>();
  try{
   temps68[0f]=full68;
   foreach(float span in spans68){
    var ix=(int[])get68.Invoke(null,new object[]{full68,id68==250?Matrix4x4.identity:source68.localToWorldMatrix,span});
    var candidate=UnityEngine.Object.Instantiate(full68);temps68.Add(span,candidate);
    candidate.triangles=ix;
   }
   for(int dir=0;dir<4;dir++){
    if(dir==0)aim(eyes68[key68],shot);
    else{
     cam.fieldOfView=new[]{0f,104,80,112}[dir];cam.targetTexture=shot;cam.aspect=16f/9;
     var angle=Quaternion.Euler(new[]{0,3,-5,8}[dir],new[]{0,42,-40,117}[dir],0)*Vector3.forward;
     float radius=sizes[id68]/levels68[from68].screenRelativeTransitionHeight*(dir==3?1f:2f)/(2*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f));
     host.transform.position=centersLocal[id68]+angle*radius;host.transform.LookAt(centersLocal[id68]);
    }
    ready=false;set(host.transform.position,key68);
    Color32[] Capture68(int tier){
     OverrideLevel(id68,tier);cam.Render();var x=Snap();ResetLevels();return x;
    }
    var a=Capture68(0);var b=Capture68(1);var c=Capture68(levels68.Length>2?2:-1);
    var off=Capture68(-1);
    OverrideLevel(id68,from68);
    foreach(var pair in temps68){
     filter68.sharedMesh=pair.Value;
     var pic68=Snap();
     sweep68.Add(string.Join("\t",id68,dir,pair.Key,pair.Value.GetIndexCount(0)/3,Diff(a,pic68),Diff(b,pic68),Diff(c,pic68),Diff(off,pic68)));
    }
    filter68.sharedMesh=full68;ResetLevels();
   }
  }finally{
   ResetLevels();filter68.sharedMesh=full68;
   foreach(var item in temps68)if(item.Key!=0f)UnityEngine.Object.DestroyImmediate(item.Value);
  }
  System.IO.File.WriteAllLines(outdir+"Spans.tsv",sweep68);
 }
'''
(o/'SternTrial.cs.txt').write_text((head+trial+end).replace('Output/SteamWalk','Output/SternTrial'),encoding='utf8')

roof=trial.replace('new[]{"RRoad66","WCloth59","WYera13","RUpper4"}','new[]{"WYera13"}').replace('new[]{.08f,.12f,.16f,.18f,.22f,.25f,.28f,.32f,.35f,.40f,.48f,.68f,.90f,1.12f}','new[]{1.25f,1.5f,2f,2.5f,3f,3.5f,4f,4.5f,5f,6f,7f,8f,9f}')
(o/'SternRoof.cs.txt').write_text((head+roof+end).replace('Output/SteamWalk','Output/SternRoof'),encoding='utf8')

walk=s.replace('Output/SteamWalk','Output/SternWalk').replace('||score>120','||new[]{"RRoad66","RCloth71","RQuay27","WYera13","WCloth59","RUpper4"}.Contains(key)||score>120')
assert walk.count('"RRoad66"')>=1
(o/'SternWalk.cs.txt').write_text(walk,encoding='utf8')

held=body[:body.index(' var list68=')]+r'''
 var observations68=new List<string>{"group\tstep\tdir\tfov\tbias\tmeters\tvisible_near\tvisible_far\tdifference\tfraction\teye\ttarget"};
 foreach(var item in System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternStock/Family.tsv").Skip(1)){
  int id68=int.Parse(item.Split('\t')[0]);
  var lev68=members[id68];
  var center68=centersLocal[id68];
  for(int dir=0;dir<2;dir++)for(int k=0;k<lev68.Length-1;k++){
   if(lev68[k].screenRelativeTransitionHeight<=0)throw new Exception("missing boundary");
   var bias68=dir==0?2f:1f;float fov68=dir==0?86f:108f;
   float dist=sizes[id68]/lev68[k].screenRelativeTransitionHeight*bias68/(2*Mathf.Tan(fov68*Mathf.Deg2Rad*.5f));
   var eye68=center68+Quaternion.Euler(dir==0?-6f:-11f,dir==0?25f:235f,0)*Vector3.forward*dist;
   cam.fieldOfView=fov68;cam.targetTexture=shot;cam.aspect=16f/9;
   host.transform.position=eye68;host.transform.LookAt(center68);
   ready=false;set(eye68,"test"+id68);
   Color32[] Get68(int l){
    OverrideLevel(id68,l);cam.Render();var x=Snap();ResetLevels();return x;
   }
   var a=Get68(k);var b=Get68(k+1);var c=Get68(-1);
   var first68=Diff(a,c);var last68=Diff(b,c);var diff68=Diff(a,b);
   observations68.Add(string.Join("\t",id68,k,dir,fov68,bias68,dist,first68,last68,diff68,(double)diff68/Math.Max(1,Math.Max(first68,last68)),eye68.ToString("F4"),center68.ToString("F4")));
   if(diff68>120||(dir==0&&new[]{244,1087,2266,2629,2713}.Contains(id68))){
    string key68=id68+"L"+k+"D"+dir;
    Save(a,key68+"a");Save(b,key68+"b");
   }
  }
  System.IO.File.WriteAllLines(outdir+"Color.tsv",observations68);
 }
'''
(o/'SternColor.cs.txt').write_text((head+held+end).replace('Output/SteamWalk','Output/SternColor'),encoding='utf8')

# Repeat the six changed ranges at their original distances. Use paired masks
# and keep the unmodified automatic-threshold samples as a separate measure.
lock=mask.replace('foreach(int idx9 in all9){','''var fixed69=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternBaseline/Mask.tsv").Select(z=>z.Split('\\t')).ToDictionary(z=>(int.Parse(z[0]),int.Parse(z[1]),int.Parse(z[2])),z=>float.Parse(z[5]));
    foreach(int idx9 in new[]{2266,2267,2268,2269,2628,2629}){''').replace('cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov9;', 'distance9=fixed69[(idx9,k,dir9)];cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov9;')
assert 'distance9=fixed69' in lock
(o/'SternLocked.cs.txt').write_text((head+lock+end).replace('Output/SteamWalk','Output/SternLocked'),encoding='utf8')

proof=held.replace('for(int dir=0;dir<2;dir++)','for(int dir=0;dir<4;dir++)').replace('dir==0?2f:1f;float fov68=dir==0?86f:108f;', 'new[]{2f,1f,1f,2f}[dir];float fov68=new[]{86f,108f,112f,91f}[dir];').replace('dir==0?-6f:-11f,dir==0?25f:235f','new[]{-6f,-11f,-3f,4f}[dir],new[]{25f,235f,128f,301f}[dir]').replace('var observations68=',r'''var replays69=new List<string>{"group\tview\toriginal_step\toriginal_distance\tnew_first\tnew_second\tlevel_left\tlevel_right\tjump\toriginal_jump"};
 var original69=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternColor/Color.tsv").Skip(1).Select(x=>x.Split('\t')).ToArray();
 var observations68=''').replace('var a=Get68(k);',r'''if(dir<2&&(id68>=2266&&id68<=2269||id68>=2627&&id68<=2629)){
    var before=original69.Single(x=>int.Parse(x[0])==id68&&int.Parse(x[1])==k&&int.Parse(x[2])==dir);
    float oldDist=float.Parse(before[5]);
    float Distance69(int l)=>sizes[id68]/lev68[l].screenRelativeTransitionHeight*bias68/(2*Mathf.Tan(fov68*Mathf.Deg2Rad*.5f));
    int Level69(float q)=>Enumerable.Range(0,lev68.Length).FirstOrDefault(l=>Distance69(l)>q);
    int left=Level69(oldDist-.1f),right=Level69(oldDist+.1f);
    var place69=center68+(eye68-center68).normalized*oldDist;
    host.transform.position=place69;host.transform.LookAt(center68);ready=false;set(place69,"original");
    var sideA=Get68(left);var sideB=Get68(right);
    if(id68==2629&&k==0&&dir==1){Save(sideA,"ShelfA");Save(sideB,"ShelfB");}
    replays69.Add(string.Join("\t",id68,dir,k,oldDist,Distance69(0),Distance69(1),left,right,Diff(sideA,sideB),before[8]));
    host.transform.position=eye68;host.transform.LookAt(center68);ready=false;set(eye68,"repeat");
   }
   var a=Get68(k);''')+'\n System.IO.File.WriteAllLines(outdir+"Replay.tsv",replays69);\n'
for name,part in [('SternProof',proof),('SternSteps',body),('SternMasks',mask),('SternAligned',lock.replace('2269,2628','2269,2627,2628'))]:
 (o/(name+'.cs.txt')).write_text((head+part+end).replace('Output/SteamWalk','Output/'+name),encoding='utf8')

# Keep the paths, independent screen tests and pose-locked checks on one build copy.
panel=mask.replace('var vals9=new List<string>();',r'''var vals9=new List<string>();
    var locked69=new List<string>();
    var fixed69=System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/SternBaseline/Mask.tsv").Select(z=>z.Split('\t')).ToDictionary(z=>(int.Parse(z[0]),int.Parse(z[1]),int.Parse(z[2])),z=>float.Parse(z[5]));''')
panel=panel.replace('float fov9=', '''for(int phase69=0;phase69<2;phase69++){
      if(phase69==1&&!new[]{2266,2267,2268,2269,2627,2628,2629}.Contains(idx9))continue;
      float fov9=''').replace('cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov9;', 'if(phase69==1)distance9=fixed69[(idx9,k,dir9)];cam.targetTexture=shot;cam.aspect=16f/9;cam.fieldOfView=fov9;').replace('vals9.Add(string.Join','(phase69==0?vals9:locked69).Add(string.Join')
panel=panel.replace('Save(x9,file9+"a");Save(y9,file9+"b");','if(phase69==0){Save(x9,file9+"a");Save(y9,file9+"b");}\n      }')
panel=panel.replace('System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);','System.IO.File.WriteAllLines(outdir+"Mask.tsv",vals9);System.IO.File.WriteAllLines(outdir+"Fixed.tsv",locked69);')
assert panel.count('for(int phase69=')==1 and panel.count('if(phase69==0)')==1 and panel.count('distance9=fixed69')==1
(o/'SternPanel.cs.txt').write_text((head+panel+body+end).replace('Output/SteamWalk','Output/SternPanel'),encoding='utf8')

