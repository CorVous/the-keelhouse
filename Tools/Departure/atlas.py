"""Refresh the offline atlas in the test kit. Preserve the original historic study."""
from pathlib import Path
import json,re,shutil
from collections import Counter
from urllib.parse import unquote
def atlas(root,dest):
 src=root/'Passageways'
 s=(src/'Atlas.html').read_text(encoding='utf-8-sig')
 pos=s.index('{"nodes":')
 data,size=json.JSONDecoder().raw_decode(s[pos:])
 nodes=data['nodes']
 tips={
 9:'Watch the signal above the cape.',10:'Watch the intake turn.',11:'Watch the kettle rise and settle.',12:'Look for the moving blinds.',
 34:'The shadow show runs every 18 seconds. Sit facing the screen and watch for the tug and jointed fish.',
 63:'Watch the sample wind and unwind.',64:'Follow the first pair through the loom.',65:'Watch the ladder turn.',
 66:'Use the freight car during its stop.',67:'Watch the chair descend.',68:'Watch the clockwork advance.',69:'Watch the roll press.',
 74:'Watch the flywheel gather speed.',75:'Watch the rake pass over the screen.'}
 renames={
 9:'Cape · Crew signal',10:'Draft · Intake',11:'Last Fire · Kettle',12:'Moth House · Blinds',
 34:'The Long Fish · Screen',63:'The Long Splice · Winder',64:'The Menders Loft · Loom',65:'The Return Post · Ladder',
 66:'The shell passage · Freight car',67:'The Spare Room · Chair',68:'The Tide Office · Dial',
 69:'The Undermarket · Roll press',74:'Witness Yard · Wheel',75:'Wrack Floor · Rake'}
 changed={}
 for k,node in nodes.items():
  old=node['name']
  if 'prompt' not in node:continue
  prompt=node.pop('prompt')
  if k.startswith('C') and k[1:].isdigit():
   n=int(k[1:])
   if n in renames:node['name']=renames[n]
   if n<=8:node['name']='Bell Foundry · '+prompt.split()[-1]+' · '+str(n)
   if n in tips:node['prompt']=tips[n]
   elif n<=8:node['prompt']='Listen for the bells as you pass the foundry.'
   elif 13<=n<=33:node['prompt']='Listen for the instrument when you reach the gallery.'
   elif 35<=n<=62:node['prompt']='Click the seat to watch the shadow play.'
   elif 70<=n<=73:node['prompt']='Click the seat by the glass.'
   else:raise ValueError(k)
   node['group']='Instruments and machinery' if n not in {34,66}and not 35<=n<=62 and not 70<=n<=73 else 'Shows, seats and freight'
  elif k.startswith('Lift'):
   node['prompt']='Use the cord at the open lift. Ring during the ride to request the next landing.'
  else:
   assert k.startswith(('Gale-','Salt-','Sound-')),k
   node['prompt']='Walk onto the stopped trolley. Stand or click a seat. Step off at your stop.'
  if old!=node['name']:changed[old]=node['name']
 totals=Counter()
 for k,pair in data['tours'].items():
  assert len(pair)==2
  for legs,start,end in zip(pair,['Start',k],[k,'Start']):
   assert legs[0]['from']==start and legs[-1]['to']==end and all(a['to']==b['from']for a,b in zip(legs,legs[1:]))
   for l in legs:
    mode=l['mode'];totals[mode]+=1
    assert l['from']in nodes and l['to']in nodes and l['length']>=0
    for col in ['title','hint']:
     for old,new in changed.items():l[col]=l[col].replace(old,new)
    if mode in ('Gale','Salt','Sound'):
     stop=nodes[l['to']]['name'].split(' · ')[-1].split(' (')[0]
     l['hint']=l['hint'].split('.')[0]+'. Walk aboard and step off at '+stop+'.'
    elif mode=='Lift':
     request=' Ring the cord after departure for the next landing.' if 'Ring' in l['hint'] else ''
     l['hint']=l['hint'].split('.')[0]+'. Use the cord at the open gate.'+request
    else:assert mode=='Walk'
 assert len(data['tours'])==283
 s=s[:pos]+json.dumps(data,separators=(',',':'),ensure_ascii=False)+s[pos+size:]
 s=s.replace('Match a Trials prompt','Find an activity').replace("prompt?'Look for “'+prompt+'” at the end of this walk.'","prompt?prompt")
 assert 'Look for “' not in s
 s=re.sub(r'<details><summary>What the checks cover.*?</details>',"""<details><summary>Rides and route coverage</summary>
 <p>Walk onto a stopped trolley, then stand or click a seat. Leave when the car stops. On the lifts, use the cord to board and ring while moving for the next landing. The hover label is “use”. Most machinery runs by itself.</p>
 <p>The 283 example round trips come from the earlier Lockwater survey. The activity and boarding notes have been updated. These maps omit later additions, including the ferry. Riding lines are schematic. Check the actual path and boarding gaps in the client.</p></details>""",s)
 s=re.sub(r'<footer>.*?</footer>','<footer><a href="../Index.html">Test walks</a><a href="Locations.tsv">Destination coordinates</a></footer>',s)
 s=s.replace('<nav>', '<p style="padding:10px 0"><a href="../Index.html">← Test walks</a> &nbsp; · &nbsp; Routes from the Lockwater survey. Newer paths may offer shortcuts.</p><nav>',1)
 dest.mkdir(exist_ok=True)
 for file in set(re.findall(r'(?:href|src)="([^"]+\.jpg)"',s)):
  rel=Path(unquote(file))
  assert len(rel.parts)==2 and rel.parts[0]in ('Walk','After')
  (dest/rel).parent.mkdir(exist_ok=True)
  shutil.copyfile(src/rel,dest/rel)
 (dest/'Index.html').write_text(s,encoding='utf8')
 with (dest/'Locations.tsv').open('w',encoding='utf-8')as f:
  print('key','destination','x','y','z','activity',sep='\t',file=f)
  for k,v in nodes.items():print(k,v['name'],*v['p'],v.get('prompt',''),sep='\t',file=f)
 print('Legs including repeats',totals)
 return data
