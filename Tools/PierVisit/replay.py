from pathlib import Path
import os,subprocess
here=Path(__file__).resolve().parent
below=here.parent/'BelowWorks'
source=(below/'replay.py').read_text(encoding='utf-8-sig')
exec(source.split("(out/'Smoke.cs')")[0].replace("here=Path(__file__).resolve().parent","here=below").replace("out=here/'Output'","out=Path(__file__).resolve().parent/'Output'"))
pier=read(out.parent/'PierVisit.cs.txt')
code=code[:code.rindex('}')]+between(pier,'static readonly (string title','internal static void FitPierVisit')+pier[pier.index('void PierFitting'):].rstrip()[:-1]
code=code.replace('for(int i=0;i<belowSites.Length;i++)s.BelowStation(i);','for(int i=0;i<pierBearings.Length;i++)s.PierFitting(i);').replace('static Color srCloth,','static Color gilt,srCloth,')
exec(source[source.index("(out/'Smoke.cs')"):])
