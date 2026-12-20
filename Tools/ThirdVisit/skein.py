from pathlib import Path
t=Path(__file__).resolve().parent
p=t/'Output'/'SkeinD.cs.txt'
s=p.read_text(encoding='utf8')
mark='var host=EditorUtility.CreateGameObjectWithHideFlags'
j='  System.IO.File.WriteAllText(outdir+"Aspects.txt"'
assert s.count(mark)==s.count(j)==1 and 'beforePacking' not in s
p.write_text(s.replace(mark,'var beforePacking=Resources.FindObjectsOfTypeAll<Mesh>().ToHashSet();\n'+mark).replace(j,(t/'Costs/Skein.cs.txt').read_text()+'\n'+j),encoding='utf8')

