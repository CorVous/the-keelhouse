"""Run the renderer census before and after static batching. Retain all cameras."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('MirrorStock','MirrorAligned','MirrorWalk','MirrorControl','MirrorD','MirrorAgainD','YardD','SillD','LoomD','ClothworkD','LintelD','OffingD','BasinD','PrismD','CoveD','PileDiveD','BelowDeckD','VelaD','VelaRepeatD','SteamD','SternD','SwellD','FarSideD','OakSidesD','OakRepeatD','EdgeWalkD','LaceWalkD','CanalWalkD','PetalWalkD','PlatformWalkD','TrussWalkD','AbutWalkD','AbutRepeatD','AisleWalkD','YardBase')
walk=tag in ('MirrorWalk','MirrorControl','YardBase')
clock=tag.endswith('D')
s=(o/('FluteWalk.cs.txt' if walk else 'FlutedD.cs.txt')).read_text(encoding='utf-8-sig')
if clock:s=s.replace('FlutedD',tag)
else:s=s.replace('Tools/ThirdVisit/Output/FluteWalk' if walk else 'Tools/Visit/Output/bench/Output/FlutedD','Tools/ThirdVisit/Output/'+tag)
if not (walk or clock):
 s=s[:s.index('  results.Clear();')]+(t/'Mirror.cs.txt').read_text(encoding='utf-8-sig')+'\n'+s[s.index(' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'):]
if tag not in ('MirrorStock','MirrorControl'):
 a=s.index(' var objects=pairs.Values')
 b=s.index(' var rng=new System.Random(728)',a)
 batch=s[a:b].replace('if(mesh&&!EditorUtility.IsPersistent(mesh))','if(mesh&&p.Value.isPartOfStaticBatch&&mesh!=p.Key.GetComponent<MeshFilter>().sharedMesh&&!EditorUtility.IsPersistent(mesh))')
 if tag in ('YardBase','YardD','SillD','LoomD','ClothworkD','LintelD','OffingD','BasinD','PrismD','CoveD','PileDiveD','BelowDeckD','VelaD','VelaRepeatD','SteamD','SternD','SwellD','FarSideD','OakSidesD','OakRepeatD','EdgeWalkD','LaceWalkD','CanalWalkD','PetalWalkD','PlatformWalkD','TrussWalkD','AbutWalkD','AbutRepeatD','AisleWalkD'):
  # A new profile may acquire a checked-face variant or exceed a batch.
  # Check exact author IDs and names. Record and audit every exception.
  batch=batch[:batch.index(' if(!log.OrderBy')]+r'''
 System.IO.File.WriteAllLines(outdir+"Roster.tsv",log);
 string Authored19(string record){
    var fields19=record.Split('\t');
    return fields19[0]+"\t"+fields19[1].Replace(" (checked faces)","")+"\t"+fields19[3];
 }
 if(!log.Select(Authored19).OrderBy(x=>x).SequenceEqual(System.IO.File.ReadAllLines("Tools/Tenth/JoinedList.tsv").Select(Authored19).OrderBy(x=>x)))
    throw new Exception("Grouping changed");
 foreach(var pair19 in pairs)
    if(pair19.Key.sharedMaterial!=pair19.Value.sharedMaterial||
       (!pair19.Value.isPartOfStaticBatch&&pair19.Key.GetComponent<MeshFilter>().sharedMesh!=pair19.Value.GetComponent<MeshFilter>().sharedMesh))
       throw new Exception("Unmatched copy");
 '''
 s=s[:a]+s[b:]
 hook=s.index('  int silhouettes=')
 body=(t/'MirrorAlign.cs.txt').read_text(encoding='utf-8-sig')
 assert body.count('// COMBINE')==1
 s=s[:hook]+body.replace('// COMBINE',batch)+'\n'+s[hook:]
if walk:
 begin=s.index(' void OverrideLevel(')
 end=s.index('  foreach(var pair in oldOff)',begin)
 s=s[:begin]+'''
 var forcedMirrors=new HashSet<LODGroup>();
 Renderer Shown(Renderer r)=>r is MeshRenderer mr&&pairs.TryGetValue(mr,out var a)?a:r;
 var copyGroups=members.Select(ll=>ll.SelectMany(l=>l.renderers).Where(r=>r).Select(Shown)
   .Where(mirrors.ContainsKey).Select(r=>mirrors[r]).Distinct().ToArray()).ToArray();
 if(copyGroups.Sum(aa=>aa.Length)!=pairs.Count)throw new Exception("Mirror owner mismatch");
 void OverrideLevel(int idx,int k){
  if(k>=0){
   pool[idx].ForceLOD(k);forced.Add(idx);
   foreach(var q in copyGroups[idx]){q.ForceLOD(k);forcedMirrors.Add(q);}
   return;
  }
  foreach(var l in members[idx])foreach(var raw17 in l.renderers)if(raw17){
    var r=Shown(raw17);
    if(oldOff.ContainsKey(r))continue;
    oldOff.Add(r,r.forceRenderingOff);r.forceRenderingOff=true;
  }
 }
 void ResetLevels(){
  foreach(int idx in forced)pool[idx].ForceLOD(-1);
  foreach(var q in forcedMirrors)q.ForceLOD(-1);
  forcedMirrors.Clear();
''' +s[end:]
 s=s.replace('l.renderers.Any(r=>r&&r.enabled&&!r.forceRenderingOff','l.renderers.Select(Shown).Any(r=>r&&r.enabled&&!r.forceRenderingOff')
 s=s.replace('if(new[]{"WCloth58","RQuay10"','if(new[]{"RShore22","RCloth9","WQuay62","RCloth24","RRoad47","RStair36","RShore32","WCloth58","RQuay10"')
if walk:
 # Also record exactly which copy was present before the camera run.
 anchor=' // Compare the same image with distance choices'
 assert anchor in s
 s=s.replace(anchor,' {\n'+(t/'Mirror.cs.txt').read_text(encoding='utf-8-sig')+'\n'+anchor)
if tag=='MirrorControl':
 # Independent reference with only the visible renderer replaced.
 s=s.replace(' var forcedMirrors=', ''' var controlMapping=pairs.ToDictionary(kv=>kv.Value,kv=>kv.Key);
 foreach(var vis in pairs){vis.Value.forceRenderingOff=true;vis.Key.forceRenderingOff=false;}
 foreach(var quarter in live)for(int j=0;j<quarter.p.Length;j++){
    if(quarter.p[j] is MeshRenderer mr17&&controlMapping.TryGetValue(mr17,out var original17))quarter.p[j]=original17;
 }
 details=live.SelectMany(x=>x.p).ToArray();
 var forcedMirrors=''').replace('r is MeshRenderer mr&&pairs.TryGetValue(mr,out var a)?a:r;', 'r;').replace('aa.Length)!=pairs.Count','aa.Length)!=0')
(o/(tag+'.cs.txt')).write_text(s,encoding='utf-8')

