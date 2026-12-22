"""Test a two-piece intertidal shelf and four-section forest arcade as intact geometry."""
from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
stage=sys.argv[1]
assert stage in ('ShelterPair','ShelterHeld')
exec(compile((t/'shelter_section.py').read_text(encoding='utf-8-sig').rsplit('(o/(tag+',1)[0],'shelter_section.py','exec'))
code=code.replace('Output/ShelterSection','Output/'+stage)
code=code.replace('if (ids.Length <= limit106 || span[axis] < bound106)', 'if (ids.Length <= limit106 || span[axis] < bound106 || (limit106==1 && ids.Length<count))')
code=code.replace('float cut = cuts[cuts.Length / 2];','float cut = limit106==1?box.min[axis]+Mathf.Max(span.z,span.y):cuts[cuts.Length / 2];')
code=code.replace('if(sh=="Nightjar/White Forest"||sh=="Nightjar/Red Fen")return "Trees";','if(sh=="Nightjar/White Forest")return "Arcade";if(sh=="Nightjar/Red Fen")return "Shelf";')
code=code.replace('return !r.isPartOfStaticBatch&&m.isReadable', 'return (r.name=="10 Pearl arcade"||r.name=="Fen Intertidal shelf")&&!r.isPartOfStaticBatch&&m.isReadable')
code=code.replace('var coarse=Section106(m,18000,95f);','var coarse=r.name=="Fen Intertidal shelf"?Section106(m,1,0f):Section106(m,18000,95f);')
code=code.replace('var fine=Section106(m,4600,28f);','var fine=r.name=="Fen Intertidal shelf"?Section106(m,61000,0f):Section106(m,4600,28f);')
code=code.replace('if(items106.Count==0)throw new Exception("No eligible parts");','if(site62=="Pier"&&items106.Count!=2)throw new Exception("Missing expected candidates "+items106.Count);')
code=code.replace('"Control","Copy","Coarse","Fine","Trees","Hull","Other","Repeat"', '"Control","Copy","Coarse","Fine","Arcade","Shelf","Pair","Repeat"')
code=code.replace('if(mode=="Fine"||mode==Type106(r))return row.fine;', '''if(mode=="Fine")return row.fine;
   if(mode==Type106(r))return row.parts;
   if(mode=="Pair")return Type106(r)=="Shelf"?row.parts:row.fine;''')
if stage=='ShelterHeld':
 code=code.replace('foreach(var site62 in new[]{"Pier"})',r'''views=views.Concat(new[]{new[]{"FenWalk","-143.5","1.73","-3.4","-115","0.8","12","74"}}).ToArray();
 foreach(var site62 in new[]{"Right","West","ReverseHomes","ReverseOrchard","FenWalk"})''')
 code=code.replace('  foreach(var entry105 in views){',r'''  foreach(var x in live){x.r.enabled=false;foreach(var item in x.p)item.forceRenderingOff=false;}
  cursor=remaining=inbound=0;ready=false;lastSurvey=Vector3.zero;
  foreach(var entry105 in views){''')
 code=code.replace('  var modes105=new[]{"Control","Copy","Coarse","Fine","Arcade","Shelf","Pair","Repeat"};', '  var modes105=new[]{"Control","Copy","Coarse","Repeat"};')
(o/(stage+'.cs.txt')).write_text(code,encoding='utf8')
