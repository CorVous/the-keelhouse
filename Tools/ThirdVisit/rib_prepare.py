from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
raw=(o/'ShoalSavedMaskSounderFinal.cs.txt').read_text(encoding='utf-8-sig')
name=sys.argv[1]
assert name in ('RibPilot','RibTest','RibSaved','RibBase')
def part(start,end):
 a=raw.index(start)
 return raw[a:raw.index(end,a)]
def get(k):return (t/(k+'.cs.txt')).read_text(encoding='utf-8-sig')
pre=raw[:raw.index('        // Distance is measured to the group')]
pre+=''' var savedLayers=new Dictionary<LODGroup,LOD[]>();
 var restoredLevels=new Dictionary<LODGroup,LOD[]>();
 try{try{
'''
if name=='RibTest':
 pre=pre.replace(' IDisposable scope=null;',get('RibPatch')+' IDisposable scope=null;')
 pre+=get('RibFit')+'\n'
pre+=part(' var members=pool.Select',' void Leg(')
mask=part('   var async7=ShaderUtil.allowAsyncCompilation;', '    for(int h8=0;h8<pool.Length;h8++){')
mask=''' bool hdr7=cam.allowHDR;cam.allowHDR=false;var oldBG=cam.backgroundColor;var oldMask=cam.cullingMask;var oldClear=cam.clearFlags;
'''+mask+get('RibMask')+'\n'+part('   }finally{cam.RemoveCommandBuffer(UnityEngine.Rendering.CameraEvent.AfterEverything,cb7);cb7.Release();UnityEngine.Object.DestroyImmediate(ink7);','\n  }\n  foreach(int idx8')
tail=raw[raw.index(' foreach(string walk8 in new[]'):].replace('if(score>120||','if(score>120||')
if name=='RibPilot':tail=tail[tail.index(' }finally{foreach(var entry7 in restoredLevels)'):]
if name=='RibTest':tail=tail.replace('new[]{"Saved","SavedReturn"}','new[]{"SavedReturn"}')
s=(pre+mask+'\n'+tail).replace('ShoalSavedMaskSounderFinal',name)
(o/(name+'.cs.txt')).write_text(s,encoding='utf8')

