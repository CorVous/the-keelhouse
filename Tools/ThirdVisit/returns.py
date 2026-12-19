from pathlib import Path
from cases import split
here=Path(__file__).parent
d=here/'Output'
d.mkdir(exist_ok=True)
src=here.parent/'WaterStair'
rows=(src/'Output/Ramps.tsv').read_text(encoding='utf-8-sig').splitlines()
groups=split('A01',[r.split('\t')[0] for r in rows])
assert len(groups)==13
(d/'Ramps.tsv').write_text('\n'.join(rows),encoding='utf8')
(here/'Evidence/Returns.tsv').write_text('ramp\trole\n'+''.join(k+'\t'+r+'\n' for k,r in groups.items()),encoding='utf8')
t=(src/'Walk.cs.txt').read_text(encoding='utf-8-sig').replace('-.48f,0f,.48f','-.76f,-.48f,0f,.48f,.76f')
(d/'Returns.cs.txt').write_text("""var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(sc.path!="Assets/Scenes/Keelhouse.unity"||sc.isDirty||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isUpdating||EditorApplication.isCompiling||BuildPipeline.isBuildingPlayer)return "Editor busy";
var roots=sc.GetRootGameObjects();
string outdir="Tools/ThirdVisit/Output/",stage="V7";
"""+t+"""
return new{sc.isDirty,n=tracks.Count,issues=tracks.Count(t=>!t.EndsWith("ok")),work=tracks.Count(t=>!t.EndsWith("ok")&&t.Contains("Wash Lace 0"))};
""",encoding='utf8')

