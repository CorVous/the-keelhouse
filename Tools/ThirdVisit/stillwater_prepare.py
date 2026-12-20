from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(f):return f.read_text(encoding='utf-8-sig')
tag=sys.argv[1]
which={'StillwaterPilot':'pilotSites','StillwaterHold':'holdSites','StillwaterSaved':'saved'}[tag]
base=read(o/'NetD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]
tail=base[base.index(' }finally{scope?.Dispose()'):]
if which=='saved':
 head=head.replace('var root=EditorUtility.', 'var wholeScene=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MeshFilter>(true)).ToDictionary(f=>f,f=>f.sharedMesh);var beforeWet=renderers.Where(r=>r.sharedMaterials.Any(m=>m&&m.shader.name.StartsWith("Mochie/Water (Keelhouse"))).ToDictionary(r=>r,r=>r.sharedMaterials);var root=EditorUtility.')
 tail=tail.replace('return new{vertices,','if(wholeScene.Any(e=>!e.Key||e.Key.sharedMesh!=e.Value))throw new Exception("Mesh restore");if(beforeWet.Any(pair=>!pair.Key.sharedMaterials.SequenceEqual(pair.Value)))throw new Exception("Water restore");return new{sceneMeshCount=wholeScene.Count,sourceWater=beforeWet.Count,vertices,')
s=head+read(t/'Costs'/'Turn.cs.txt')+(read(t/'StillwaterCheck.cs.txt') if which=='saved' else read(t/'Stillwater.cs.txt').replace('@sites@',which))+'\n'+tail
(o/(tag+'.cs.txt')).write_text(s.replace('Tools/Visit/Output/bench/Output/NetD','Tools/ThirdVisit/Output/'+tag),encoding='utf-8')
