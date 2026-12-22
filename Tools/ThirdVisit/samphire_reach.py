"""Compare expanded approach distances against replacing the mesh."""
from pathlib import Path
o=Path(__file__).resolve().parent/'Output'
s=(o/'SamphireQuarter.cs.txt').read_text()
a=s.index('  foreach(var p116 in new[]')
b=s.index('  Bias112(1);',a)
end=s.index('   System.IO.File.WriteAllLines(outdir+"Angles.tsv",scores112);',b)
start=r'''
  var baseEnter=enterSquared[q116];var baseLeave=leaveSquared[q116];
  try{
  foreach(int span118 in new[]{320,360,400,445,500,560}){
   enter116=span118;leave116=span118+64;
   enterSquared[q116]=enter116*enter116;leaveSquared[q116]=leave116*leave116;
'''
finish=r'''
  }
  }finally{enterSquared[q116]=baseEnter;leaveSquared[q116]=baseLeave;}
'''
s=(s[:a]+start+s[a:b].replace('string name="Gate"','string name="R"+span118+"Gate"').replace('if(score>120||angle==0)','if(angle==180&&p116.bias==2&&!leaving)')+finish+s[end:]).replace('SamphireQuarter','SamphireReach')
(o/'SamphireReach.cs.txt').write_text(s,encoding='utf8')
