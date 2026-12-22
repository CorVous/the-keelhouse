"""Replay all installed tests including the actual district switch and the fresh bearings."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
base=(o/'SamphireSaved.cs.txt').read_text()
quarter=(t/'Costs/SamphireQuarter.cs.txt').read_text()
quarter=quarter.replace('new[]{(bias:1f,fov:115f),(bias:2f,fov:84f)}','new[]{(bias:1f,fov:115f),(bias:2f,fov:84f),(bias:1.5f,fov:100f)}')
quarter=quarter.replace('foreach(int angle in Enumerable.Range(0,12).Select(i=>30*i))','foreach(int angle in (p116.bias==1.5f?new[]{21,103,197,307}:Enumerable.Range(0,12).Select(i=>30*i).ToArray()))')
quarter=quarter.replace('if(score>120||angle==0)','if(score>120||angle==180||angle==197)')
src=base.replace('   System.IO.File.WriteAllLines(outdir+"Angles.tsv",scores112);\n }finally{',r'''
  System.IO.File.WriteAllLines(outdir+"Angles.tsv",scores112);
  scores112.RemoveRange(1,scores112.Count-1);
'''+quarter+r'''
  System.IO.File.WriteAllLines(outdir+"Corner.tsv",scores112);
 }finally{''')
assert src.count('Corner.tsv')==1
(o/'SamphireFinal.cs.txt').write_text(src.replace('SamphireSaved','SamphireFinal'),encoding='utf8')
route=(o/'SamphireRoute.cs.txt').read_text()
route=route.replace(' var roster=new List<string>();var cuts=',(t/'Costs/SamphireRail.cs.txt').read_text()+'\n var roster=new List<string>();var cuts=')
(o/'SamphireReturn.cs.txt').write_text(route.replace('SamphireRoute','SamphireReturn'),encoding='utf8')
