from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
assert key in ('PierSweep','PierReserve','PierOuter','PierOuterRetry','PierPortal','PierPortalReserve','PierTrial','PierReserveTrial','PierRetry','PierReserveRetry')
raw=(o/'PerchD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
def read(name):return (t/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
pre=raw[:a].replace("Tools/Visit/Output/bench/Output/PerchD/","Tools/ThirdVisit/Output/"+key+"/").replace('1920','960').replace('1080','540')
end=raw[b:].replace('Tools/Visit/Output/bench/Output/PerchD.txt','Tools/ThirdVisit/Output/'+key+'.txt')
(o/(key+'.cs.txt')).write_text(pre+read('PierScan')+'\n'+end,encoding='utf8')
