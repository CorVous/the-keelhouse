from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
assert key in ('RiggingPilot','RiggingBefore','RiggingTrial','RiggingSaved','RiggingOuter','RiggingOuterBefore','RiggingOuterTrial','RiggingTrialTwo','RiggingOuterSaved','RiggingTrialThree','RiggingOuterTrialThree')
raw=(o/'PerchD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
def read(name):return (t/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
pre=raw[:a].replace("Tools/Visit/Output/bench/Output/PerchD/","Tools/ThirdVisit/Output/"+key+"/").replace('1920','960').replace('1080','540')
pre=pre.replace('var origBuffers=', 'var rigOld=new Dictionary<MeshFilter,Mesh>();var origBuffers=')
pre=pre.replace(' var arrivalType=',read('RiggingBuild')+'\n'+read('RiggingTrial')+'\n var arrivalType=')
end=raw[b:].replace('foreach(var r in originalBeds)', 'foreach(var x in rigOld)x.Key.sharedMesh=x.Value;foreach(var r in originalBeds)').replace('Tools/Visit/Output/bench/Output/PerchD.txt','Tools/ThirdVisit/Output/'+key+'.txt')
(o/(key+'.cs.txt')).write_text(pre+read('RiggingPass')+'\n'+end,encoding='utf8')
