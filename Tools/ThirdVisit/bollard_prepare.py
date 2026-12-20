"""Build temporary comparisons on top of the unchanged StillwaterRepeat course."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
def read(p):return p.read_text(encoding='utf-8-sig')
tag=sys.argv[1]
base=read(o/'StillwaterRepeatD.cs.txt')
h=base[:base.index(' {\n  results.Clear();')]
tail=base[base.index(' }finally{scope?.Dispose()'):]
m=read(t/'Costs'/'Materials.cs.txt').replace('"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"','"Works"')
runner=read(t/'BollardRun.cs.txt')
if tag.startswith('BollardWater'):
 m=m.replace('new[]{"Works"}','new[]{"KeelPools","KeelRunoff"}')
 work=read(t/'BollardWater.cs.txt').replace('@rounds@','8' if tag=='BollardWater' else '4').replace('@sites@','new[]{"Pier"}' if tag=='BollardWater' else 'new[]{"Arc","Right","Orchard","Lark","Water_Down","Backwash","ReverseCrest","Rain"}')
 runner=runner.replace('   var facing72=',read(t/'BollardChoice.cs.txt')+'\n   var facing72=')
else:work=read(t/(tag+'.cs.txt'))
if tag=='BollardWaterSurvey':
 work=work[work.index('  var vs72='):]
 work='  var sites72=views.Select(x=>x[0]).ToArray(); int rounds72=0,frames72=48;var capture72=new[]{0};\n'+work
 runner=read(t/'BollardOwners.cs.txt')+runner.replace('foreach(var label72 in names72)','foreach(var label72 in new[]{"Standard","Middle","Long","Repeat"})')
frags=[h,read(t/'Costs'/'Turn.cs.txt'),m,work,runner,tail]
s='\n'.join(frags).replace('Tools/Visit/Output/bench/Output/StillwaterRepeatD','Tools/ThirdVisit/Output/'+tag)
assert 'var report="Tools/ThirdVisit/Output/'+tag+'.txt";' in s
(o/(tag+'.cs.txt')).write_text(s,encoding='utf8')

