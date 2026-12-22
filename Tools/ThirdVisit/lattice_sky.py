"""Recheck the two distance controllers together after the wide FOV correction."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
s=(o/'LatticeFinal.cs.txt').read_text(encoding='utf-8-sig')
i=s.index('   foreach(var g9 in rafts9)')
j=s.index('  }finally{QualitySettings.lodBias=',i)
loop=s[i:j]
loop=loop.replace('var zone9=live[owner9];','''var zone9=live[owner9];
      var screen9=root.GetComponentsInChildren<LODGroup>(true).Single(g=>g.GetLODs().Any(l=>l.renderers.Contains(zone9.r)));
      if(screen9.GetLODs().Last().screenRelativeTransitionHeight!=0)throw new Exception("Unexpected screen cutoff "+code9);''')
before=s[:i].replace('bool held9=false,pilot9=false;','bool pilot9=false;')
s=before+'''   foreach(var held9 in new[]{false,true}){
   string path9=outdir+(held9?"Hold/":"First/");
   System.IO.Directory.CreateDirectory(path9);
   if(held9)transitions9.RemoveRange(1,transitions9.Count-1);
'''+loop.replace('outdir+', 'path9+')+'   }\n'+s[j:]
(o/'LatticeSky.cs.txt').write_text(s.replace('LatticeFinal','LatticeSky'),encoding='utf-8')
s=(o/'SparFinal.cs.txt').read_text(encoding='utf-8-sig')
(o/'SparSky.cs.txt').write_text(s.replace('SparFinal','SparSky'),encoding='utf-8')

