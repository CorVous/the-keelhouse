"""Freeze whole stations before looking at the approaches. Both platforms at Crown share a decision area."""
from pathlib import Path
from cases import split
import re
base=Path(__file__).resolve().parent
source=base.parents[1]/'Assets/Editor/Nightjar'
rail=(source/'RailSurvey.cs').read_text()
shore=(source/'GaleTrack.cs').read_text()
calls={}
for name in ['Sound','Salt']:
 track=rail.split('static Track '+name+'Line()')[1].split('t.Generate')[0]
 calls[name]=re.findall(r'new Stop\("([A-Z]+)"',track)
calls['Gale']=re.findall(r'"([A-Z]+)"',shore.split('seaCalls={')[1].split('}')[0])
assert [len(x) for x in calls.values()]==[7,4,9]
assign=split('platforms',[s for line in calls.values() for s in line])
assert len(assign)==19
lines=['line\tstation\trole']
for name,stops in calls.items():
 for stop in stops:lines.append(f'{name}\t{stop}\t{assign[stop]}')
dest=base/'StationCases.tsv'
data=('\n'.join(lines)+'\n').encode()
if dest.exists():assert dest.read_bytes()==data
else:dest.write_bytes(data)
print([s for s in lines if s.endswith('work')])
