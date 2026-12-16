"""Build the offline station and shelter field guide."""
import csv,json,math
from pathlib import Path
from zipfile import ZipFile,ZIP_DEFLATED
here=Path(__file__).resolve().parent
folder=here.parents[1]/'Concepts/Keelhouse/Mile'
def read(file):return list(csv.reader(file.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
track=read(here/'Track.tsv')
d=[0.]
for a,b in zip(track,track[1:]):d.append(d[-1]+math.hypot(float(a[1])-float(b[1]),float(a[3])-float(b[3])))
notes=[
 'Follow the curve around the open end of Harbour Arm. The lantern above the incline carries the same mark as the brass disc in the road.',
 'The inspection bridge leads back towards Harbour Arm. To find the archive, follow the road towards Draft. Pass the first shelter and look over the sea rail for a red barrel roof.',
 'Take the passage to East Lock or head towards Reef to find the archive. The red mark points to the crossing, with a sheltered bench opposite the recorder.',
 'Take the spiral down to the baths. On the way back, three circles identify the station at the top.',
 'Here the long walk meets the north side of East Lock. The matching orange mark appears on the panels of the two neighbouring shelters.',
 'The Rain Comb wash court lies through the wall. Look for the comb on the lantern as you return to the railway.',
 'The upper passage leads to the Moth House orchard. Comb is the next station to the south, Bell the next one north.',
 'Leave the railway for Spring Arcade or continue towards North along the curve of the hull.',
 'The last station stands near Head Reach. On the return trip, the pointed compass marks the way back here from the wind shelters.']
marks=[r.split()for r in (here/'Marks.txt').read_text().splitlines()]
tiles=json.loads((here/'Enamel.json').read_text())
icons={}
for name,word,*_ in marks[:9]:
    art=['<svg viewBox="-56 -56 112 112" aria-hidden="true"><circle r="54" fill="#202440" stroke="#e9ab51" stroke-width="3"/>']
    for color,*tri in tiles[name.upper()]:
        path=' '.join(f'{x*100:.2f},{-y*100:.2f}' for x,y,z in tri)
        art.append(f'<polygon fill="#{color}" stroke="#{color}" stroke-width=".45" points="{path}"/>')
    icons[name]=''.join(art)+'</svg>'
icons['Archive']='<svg viewBox="0 0 100 100" aria-hidden="true"><circle cx="50" cy="50" r="47" fill="#89352A" stroke="#efbd71" stroke-width="4"/><path d="M18 32L27 22H70L80 32L70 41H27ZM27 41V70L33 78H66L73 71V41M27 56H39L45 48L56 65L65 54L73 56" fill="none" stroke="#ffedba" stroke-width="5"/></svg>'
points=[];images=[]
for name,q,kind,i,j,x,y,z,_ in read(here/'Output/Sites.tsv'):
    i=int(i);j=int(j);word=''
    if kind=='seal':
        word=marks[i][1];story=notes[i]
        shots=[[name,'Lantern and turn'],[name+' return','From the other direction'],[name+' south','Approaching from the south'],[name+' north','Approaching from the north']]
    elif kind=='mast':
        word='teku'
        story='The red drum marks the turn to the archive. Follow the rise over the railings to the tide well, then find the same storm trace on the long table inside.'
        shots=[['Archive turn','The bridge entrance'],['Sill south','From Reef'],['Sill north','From Draft']]
    else:
        story=f'Between {marks[i][0]} and {marks[i+1][0]}. Read the enamel panels from either side. The arrows point along the road to the next station in each direction.'
        shots=[['Rest '+str(j+1),'Shelter from the road'],['Directions '+str(j+1),'Read the two ends']]
        if j in [1,3,7]:shots.append(['Sea '+str(j+1),'Behind the bench'])
    points.append(dict(name=name,word=word,s=d[int(q)],story=story,photos=shots,pos=f'X {round(float(x))}   ·   Z {round(float(z))}'))
    images.extend(k for k,v in shots)
assert len(images)==len(set(images))==62
assert set(images)==set(r[1]for r in read(here/'Output/Cameras.tsv'))
points.sort(key=lambda p:p['s'])
index=(here/'guide.html').read_text(encoding='utf8').replace('@POINTS@',json.dumps(points)).replace('@ICONS@',json.dumps(icons))
(folder/'Index.html').write_text(index,encoding='utf8')
(folder/'Checks.txt').write_text('''Gale · Leeward promenade

Open Index.html after extracting this folder. Pick a lantern on the left.
The links below a view follow the road in order, including the ten shelters.
Coordinates and distance estimates refer to the road beside each site.
The gold forecourt markings repeat the original station lantern art.

Saved Unity scene
'''+(here/'Output/SavedLanes.txt').read_text(encoding='utf-8-sig')+'''
The long routes are sampled from the first to last trolley stop on two lines
4.13 m to either side of the estimated centreline. Each uses a 72 cm wide
capsule with support tests at intervals up to 24 cm. The shorter walks
sample the local approaches and the space beside and behind the seats.
These are editor probes. They do not model player motion, multiplayer or
headset comfort. Check readability at speed and in stereo in VRChat.
The current local revision adds eight individually selectable cushions per
shelter. All 480 editor rays hit the intended seat. At each of the 80
standing points a downward ray found the deck and a 72 cm capsule was clear.
The Trials shelter is on the music pier. Test with a friend in the client.
These views and checks do not include an upload or a VRChat world bundle.
''',encoding='utf8')
pack=folder/'Walking Gale.zip'
with ZipFile(pack,'w',ZIP_DEFLATED)as z:
    for file in ['Index.html','Checks.txt','Pier.jpg','Rail.jpg','Sit.jpg']+[phase+'/'+img+'.jpg'for phase in ('Before','Saved')for img in images]:
        z.write(folder/file,file)
with ZipFile(pack)as z:
    assert z.testzip() is None and len(z.namelist())==129
print(len(images),'pairs',len(points),'sites',round(d[-1]),'centreline metres',pack.stat().st_size,'bytes')

