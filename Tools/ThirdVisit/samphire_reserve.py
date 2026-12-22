"""Build the second gantry experiment from the first, preserving the failed run."""
from pathlib import Path
root = Path(__file__).resolve().parent
o = root / 'Output'
code = (o/'SamphireHold.cs.txt').read_text().replace("SamphireHold/","SamphireCheck/").replace("SamphireHold.txt","SamphireCheck.txt")
menu = (root/'Costs/FirstWalkReach.cs.txt').read_text()
measure = menu[menu.index('public static List<string> Measure'):menu.rindex('\n}')].replace('public static ','').replace('IEnumerable<LODGroup>', 'System.Collections.Generic.IEnumerable<LODGroup>')
code = code[:code.index('   foreach(var p114 in new[]{(bias:1f,fov:115f)')]+(root/'Costs/SamphireCheck.cs.txt').read_text()+code[code.index('  }finally{\n   mid114'):]
assert code.count('margin = 217f; step = 148f') == 1
code = code.replace('margin = 217f; step = 148f','margin = 470f; step = 148f').replace('  var held114=',measure+'\n  System.IO.File.WriteAllLines(outdir+"Original.tsv",Measure(family112.Select(i=>pool[i]),115f,1f,2f));\n  var held114=')
(o/'SamphireCheck.cs.txt').write_text(code)
