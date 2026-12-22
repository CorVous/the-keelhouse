from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
assert key in ('PierSweep','PierReserve','PierOuter','PierOuterRetry','PierPortal','PierPortalReserve','PierPortalTrial','PierPortalFit','PierPortalReserveFit','PierReserveFit','EndsBefore','EndsAfter','Boughs','FinOuter','FootView','Roots','BedStudy','BedQuarter','BedDistrict','BedFinal','BedCheck','RivetAudit','RivetLite','RivetPilot','RivetTrial','BellGrade','PierTrial','PierReserveTrial','PierRetry','PierReserveRetry')
raw=(o/'PerchD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
def read(name):return (t/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
pre=raw[:a].replace("Tools/Visit/Output/bench/Output/PerchD/","Tools/ThirdVisit/Output/"+key+"/").replace('1920','960').replace('1080','540')
end=raw[b:].replace('Tools/Visit/Output/bench/Output/PerchD.txt','Tools/ThirdVisit/Output/'+key+'.txt')
section=read('PierScan')
if key.startswith('Ends'):section=section.split(' var roster=')[0]+read('PassageEnds')
if key.startswith('Rivet') or key in ('FinOuter','FootView','Roots','BedStudy','BedQuarter','BedDistrict','BedFinal','BedCheck'):section=read("BedQuarter" if key=="BedDistrict" else key)
if key=='Boughs':section=read('Grove').split('var pics=')[0]+read('Boughs')
(o/(key+'.cs.txt')).write_text(pre+section+'\n'+end,encoding='utf8')
