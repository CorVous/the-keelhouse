"""Refresh the local to-do board from the feedback ledger. Run from Nightjar."""
from pathlib import Path
import csv, re, json, datetime, sys
T=Path(__file__).resolve().parent
notes=dict(re.findall(r'^\| \[([A-E]\d\d)\].*?\| [^|]+ \| (.+?) \|$',(T/'Progress.md').read_text(encoding='utf-8-sig'),re.M))
tasks=list(csv.DictReader((T/'Tasks.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
assert len(notes)==len(tasks)==43
modes=json.loads((T/'Stages.json').read_text(encoding='utf-8-sig'))
assert len({key for stage in modes for key in stage['ids']})==sum(len(stage['ids']) for stage in modes)==43
byid={r['id']:r for r in tasks}
assert set(notes)==set(byid)=={k for group in modes for k in group['ids']}
out=['# The Keelhouse · Work board','',f"Updated {datetime.datetime.now().astimezone().strftime('%d %b %Y · %H:%M %Z')} · Local changes only",'', '[Detailed checks](README.md) · [Feedback ledger](Progress.md) · [Full acceptance criteria](Tasks.tsv)','']
out.extend([' · '.join(f"**{len(stage['ids'])}** {stage['name'].lower()}" for stage in modes),'','Ready for playtesting means the local checks are recorded. Visitor, headset and multiplayer checks can still be open.',''])
data=[]
for stage in modes:
 ids=stage['ids']
 out.extend([f"## {stage['name']} · {len(ids)}", '', '| VOD | Work | Evidence and next check |','| --- | --- | --- |'])
 for key in ids:
  r=byid[key]
  links=[]
  for cue in r['vod'].split(', '):
   h,m,s=map(int,cue.split(':'))
   links.append([cue,f'https://www.twitch.tv/videos/2962663559?t={h}h{m}m{s}s'])
  out.append(f"| [{key}]({links[0][1]}) | {r['task']} | {notes[key]} |")
  data.append(dict(id=key,t=r['task'],s=r['site'],note=notes[key],p=r['acceptance'],stage=stage['name'],c=links))
 out.append('')
if '--json-only' not in sys.argv:
 (T/'Board.md').write_text('\n'.join(out)+'\n',encoding='utf-8')
if '--json' in sys.argv or '--json-only' in sys.argv:
 print(json.dumps(data,ensure_ascii=True))
