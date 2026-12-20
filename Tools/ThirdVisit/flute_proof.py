"""Run the matched, boundary, new-distance and holdout checks in one restored build copy."""
from pathlib import Path
import sys, shutil
o=Path(__file__).resolve().parent/'Output'
tags=['Saved','Edge','Reach','Chamber']
if 'collect' in sys.argv:
 result=(o/'FluteProof.txt').read_text(encoding='utf-8-sig')
 assert all(word in result for word in ('same = True','isDirty = False','restored = True','built = 4518')),result
 for k in tags:
  for f in (o/('Proof'+k)).iterdir():
   dst=o/('Flute'+k)
   dst.mkdir(exist_ok=True)
   shutil.copyfile(f,dst/f.name)
  shutil.copyfile(o/'FluteProof.txt',o/('Flute'+k+'.txt'))
 sys.exit()
s=(o/'FluteSaved.cs.txt').read_text(encoding='utf-8-sig')
start=s.index('\n {',s.index('File.ReadAllLines("Tools/Tenth/Shore.tsv"'))
cut=' }finally{scope?.Dispose();if(RenderSettings.sun.shadows'
end=s.index(cut)
proof=s[:start].replace('Output/FluteSaved','Output/FluteProof')
for tag in tags:
 p=(o/('Flute'+('Edge' if tag=='Chamber' else tag)+'.cs.txt')).read_text(encoding='utf-8-sig')
 b=p[p.index('\n {',p.index('File.ReadAllLines("Tools/Tenth/Shore.tsv"')):p.index(cut)]
 if tag=='Chamber':
  b=b[:b.index('  var rafts9=')]+'''
  var rafts9=shadowRoot.GetComponentsInChildren<LODGroup>(true)
   .Where(g=>g.GetLODs()[0].renderers.Any(r=>r&&r.name=="Bloom Sounding chamber")).ToArray();
  if(rafts9.Length!=1)throw new Exception("Missing chamber");
  if(rafts9[0].GetLODs()[0].screenRelativeTransitionHeight!=0)throw new Exception("Chamber can cull");
'''+b[b.index('  var transitions9='):]
  b=b.replace('167,215,304,57,122,247','97,136,155,281,307,351').replace('1.77f,7.89f,-1.5f,42,12.5f,1.1f','1.92f,15.5f,24,1.5f,-1.75f,8').replace('110,92,100,78,117,86','114,109,116,83,97,112')
  # Six independent bearings, both directions and both sides, two renders on each of six reads.
  b=b.replace('trial9==0','trial9==1')
 proof+='\n outdir="Tools/ThirdVisit/Output/Proof'+tag+'/";System.IO.Directory.CreateDirectory(outdir);\n'+b
proof+=s[end:].replace('Output/FluteSaved','Output/FluteProof')
(o/'FluteProof.cs.txt').write_text(proof,encoding='utf-8')

