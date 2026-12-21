"""Build checks on the same export and 1920 x 1080 camera used by the corrected timing rig."""
from pathlib import Path
import sys
T=Path(__file__).resolve().parent
O=T/'Output'
def prepare(name):
 s=(O/'SextantWalkD.cs.txt').read_text(encoding='utf-8-sig')
 head=s[:s.index(' {\n  results.Clear();')]
 tail=s[s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'):]
 if name in ('CapeTrial','CapeFamilySample','CapeInventory','CapeTrialWalkD'):
  rule=(T/'CapeRule.cs.txt').read_text(encoding='utf8').replace('KeelDistance controller','Nightjar.KeelDistance controller')
  head+=rule+'\n'
 if name in ('CapeTrialWalkD','CapeFamilySample'):
  lead=(T/'CapeTrial.cs.txt').read_text(encoding='utf8').split('  float presetR=')[0]
  lead=lead[:lead.index('  var rosterR=')]+'  var rosterR=renderers;\n'+lead[lead.index('  var targetR='):]
  if name=='CapeTrialWalkD':
   start=s.index(' {\n  results.Clear();')
   body=lead+'  try{changeModeR(true);\n'+s[start:s.index('  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"')]+'  }finally{changeModeR(false);}'
  else:body=lead+(T/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
 else:body=(T/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
 output=(head+body+'\n'+tail)
 if name=='CapeTrialWalkD':output=output.replace('SextantWalkD',name)
 else:output=output.replace('Tools/Visit/Output/bench/Output/SextantWalkD','Tools/ThirdVisit/Output/'+name)
 assert 'SextantWalkD' not in output and output.count('undoShore?.Invoke()')==1
 (O/(name+'.cs.txt')).write_text(output,encoding='utf8')
if __name__=='__main__':prepare(sys.argv[1])
