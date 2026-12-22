"""Audit the normal 124-view route in an isolated report directory."""
from pathlib import Path
from shutil import copyfile
import csv, sys, subprocess
here=Path(__file__).resolve().parent
visit=here.parent/'Visit'
out=here/'Output'
evidence=here/'Evidence'
prefix=sys.argv[2] if len(sys.argv)==3 else 'Gust'
assert prefix.isalpha() and prefix.isascii()
if prefix!='Gust':
    evidence=evidence/prefix
    evidence.mkdir(exist_ok=True)
single=('Quiet','Lark','LarkRepeat','Pale','Wash','Draft','Coast','Stay','Grove','Tine','Reef','Yarn','Shunt','Plank','Cordage','Shelter','Canopy','Chord','Grade','Fiddler','Sail','Pitch','PitchReturn','Cooper','Tiller','Cantilever','Foothold','Cantrail','Crossing','CrossingRepeat','Lamplight','LamplightRepeat','Mooring','Bowline','Fairlead','Crosshead','Baluster','Perch','Verdigris','Wick','Lantern','Spindle','Bracework','BraceRepeat','Trestle','TrestleRepeat','Lacquer','Keystone','Abutment','AbutmentRepeat','Cistern','CisternRepeat','Understory','Louvre','Tarn','Slipway','Swivel','Skein','Calcite','Facet','Reach','ReachFinal','Inland','Crestline','Gutter','Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop','JointBay','Shoal','Sounder','Rib','Weir','Net','Stillwater','StillwaterRepeat','Warp','Selvage','Lattice','Fluted','Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk','SailRepeat')
if prefix in ('ShoreWalk','VeilWalk','SamphireWalk','OperculumWalk','BendWalk','SextantWalk','CapeTrialWalk','SoundingsWalk','SpanReachWalk','QuayWalk','QuayRepeat'):
    single=(*single,prefix)
    if sys.argv[1:2]==['prepare']:
        if prefix in ('QuayWalk','QuayRepeat'):
            subprocess.run([sys.executable,'-B',str(here/'shore_install.py'),'timing','SpanReachWalk'],check=True)
            from quay_verify import extend
            base=(out/'SpanReachWalkD.cs.txt').read_text(encoding='utf-8-sig')
            (out/(prefix+'D.cs.txt')).write_text(extend(base).replace('SpanReachWalkD',prefix+'D'),encoding='utf8')
        elif prefix=='SoundingsWalk':
            subprocess.run([sys.executable,'-B',str(here/'span_reach.py'),prefix+'D'],check=True)
        elif prefix=='CapeTrialWalk':
            subprocess.run([sys.executable,'-B',str(here/'cape.py'),prefix+'D'],check=True)
        else:
            subprocess.run([sys.executable,'-B',str(here/'shore_install.py'),'timing',prefix],check=True)
        sys.exit(0)
tags=[prefix+t for t in ('D' if prefix in single else 'ABC')]
base=visit/'Output/bench'
if sys.argv[1:2]==['prepare']:
    test=(visit/'Course/East.cs.txt').read_text(encoding='utf-8-sig')
    if prefix in ('Spar','Bell','Boot',*single):
        assert test.count('sources.Count!=41||splits.Count!=199')==1
        test=test.replace('sources.Count!=41||splits.Count!=199',
            'sources.Count!=42||splits.Count!=203||sources.Sum(s=>s.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3)!=983588||splits.Sum(s=>s.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3)!=983588')
    if prefix in ('Boot','Lark','LarkRepeat','Pale','Wash','Draft','Coast','Stay','Grove','Tine','Reef','Yarn','Shunt','Plank','Cordage','Shelter','Canopy','Chord','Grade','Fiddler','Sail','Pitch','PitchReturn','Cooper','Tiller','Cantilever','Foothold','Cantrail','Crossing','CrossingRepeat','Lamplight','LamplightRepeat','Mooring','Bowline','Fairlead','Crosshead','Baluster','Perch','Verdigris','Wick','Lantern','Spindle','Bracework','BraceRepeat','Trestle','TrestleRepeat','Lacquer','Keystone','Abutment','AbutmentRepeat','Cistern','CisternRepeat','Understory','Louvre','Tarn','Slipway','Swivel','Skein','Calcite','Facet','Reach','ReachFinal','Inland','Crestline','Gutter','Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop','JointBay','Shoal','Sounder','Rib','Weir','Net','Stillwater','StillwaterRepeat','Warp','Selvage','Lattice','Fluted','Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk','SailRepeat'):
        assert test.count('!=983588')==2
        test=test.replace('!=983588','!=996917' if prefix in ('Draft','Coast','Stay','Grove','Tine','Reef','Yarn','Shunt','Plank','Cordage','Shelter','Canopy','Chord','Grade','Fiddler','Sail','Pitch','PitchReturn','Cooper','Tiller','Cantilever','Foothold','Cantrail','Crossing','CrossingRepeat','Lamplight','LamplightRepeat','Mooring','Bowline','Fairlead','Crosshead','Baluster','Perch','Verdigris','Wick','Lantern','Spindle','Bracework','BraceRepeat','Trestle','TrestleRepeat','Lacquer','Keystone','Abutment','AbutmentRepeat','Cistern','CisternRepeat','Understory','Louvre','Tarn','Slipway','Swivel','Skein','Calcite','Facet','Reach','ReachFinal','Inland','Crestline','Gutter','Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop','JointBay','Shoal','Sounder','Rib','Weir','Net','Stillwater','StillwaterRepeat','Warp','Selvage','Lattice','Fluted','Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk','SailRepeat') else '!=996133')
    if prefix in ('Calcite','Facet','Reach','ReachFinal','Inland','Crestline','Gutter','Selvedge','Tackle','TackleRepeat','Bolt','Heelspan','HeelStop','JointBay','Shoal','Sounder','Rib','Weir','Net','Stillwater','StillwaterRepeat','Warp','Selvage','Lattice','Fluted','Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk'):
        assert test.count('splits.Count!=203')==1 and test.count('!=996917')==2
        test=test.replace('splits.Count!=203','splits.Count!=199').replace('!=996917','!=985177')
    if prefix=='Shunt':
        # Diagnostic only, preserve every location and move Rain to the first slot.
        anchor='var renderers=scene.GetRootGameObjects()'
        assert test.count(anchor)==1
        test=test.replace(' var trial=repeatTurns?', ' if (views.Length!=124)return "Full course changed"; var trial=repeatTurns?')
        test=test.replace(anchor,'''if(views[0][0]!="Lark"||views.Length!=111)return "Route changed";
int alternate=Array.FindIndex(views,x=>x[0]=="Rain");
if(alternate<=0)return "Rain missing";
var firstPose=views[0];views[0]=views[alternate];views[alternate]=firstPose;
'''+anchor)

    for t in tags:
        (out/(t+'.cs.txt')).write_text(test.replace('East',t),encoding='utf8')
    if prefix=='Facet':
        subprocess.run([sys.executable,'-B',str(here/'facet.py')],check=True)
    if prefix=='Skein':
        subprocess.run([sys.executable,'-B',str(here/'skein.py')],check=True)
    if prefix in ('Mirror','MirrorAgain','Yard','Sill','Loom','Clothwork','Lintel','Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk'):
        subprocess.run([sys.executable,'-B',str(here/'mirror_prepare.py'),prefix+'D'],check=True)
    if prefix in ('Offing','Basin','Prism','Cove','PileDive','BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk'):
        subprocess.run([sys.executable,'-B',str(here/'offing_prepare.py'),'Course',prefix],check=True)
    if prefix in ('BelowDeck','Vela','VelaRepeat','Steam','Stern','Swell','FarSide','OakSides','OakRepeat','EdgeWalk','LaceWalk','CanalWalk','PetalWalk','PlatformWalk','TrussWalk','AbutWalk','AbutRepeat','AisleWalk'):
        subprocess.run([sys.executable,'-B',str(here/'below_deck.py'),prefix],check=True)
    sys.exit(0)
audit=(visit/'Course/audit.py').read_text(encoding='utf-8-sig')
# Match the two swapped positions without changing the scoring or any other route.
if prefix=='Shunt':
    line='assert len(course)==len(set(course))==124'
    assert audit.count(line)==1
    audit=audit.replace(line,line+"""
assert course[0]=='Lark'
other=course.index('Rain')
course[0],course[other]=course[other],course[0]""")
assert audit.count('save(base/')==2
(out/'audit.py').write_text(audit.replace('save(base/', f'save(Path("{evidence.as_posix()}")/'),encoding='utf8')
report=subprocess.check_output([sys.executable,'-B',str(out/'audit.py'),*tags],text=True)
(evidence/(prefix+'Timing.txt')).write_text(report,encoding='utf8')
for tag in tags:copyfile(base/'Output'/(tag+'.txt'),evidence/(tag+'.txt'))
def read(f):
    with f.open(encoding='utf-8-sig') as s:return {r['View']:float(r['MeanMs']) for r in csv.DictReader(s,delimiter='\t')}
before=read(visit/'Evidence/RoundAreas.tsv')
after=read(evidence/((tags[0] if len(tags)==1 else '')+'Areas.tsv'))
assert len(before)==124 and before.keys()==after.keys()
diff=sorted(((after[k]-before[k],k) for k in after),reverse=True)
(evidence/'Change.tsv').write_text('View\tv6\tcurrent\tdifference_ms\n'+''.join(f'{k}\t{before[k]:.5f}\t{after[k]:.5f}\t{v:+.5f}\n' for v,k in diff),encoding='utf8')
print(report[report.index('Areas '):])
print('Largest increases',diff[:4])
starts=['run\troute\tview\tfirst_wait_ms\tsecond_ms\tthird_ms\tlast_ms']
for tag in tags:
    for route in ('Sweep','Back','Turns','Stress','Revisit'):
        table=base/'Output'/tag/('Normal'+route+'.tsv')
        groups={}
        for line in table.read_text(encoding='utf-8-sig').splitlines():
            fields=line.split('\t')
            groups.setdefault(fields[0],[]).append(float(fields[-1]))
        for k,v in groups.items():
            starts.append(f'{tag}\t{route}\t{k}\t{v[0]:.5f}\t{v[1]:.5f}\t{v[2]:.5f}\t{v[-1]:.5f}')
assert len(starts)==1+362*len(tags)
(evidence/'FirstWaits.tsv').write_text('\n'.join(starts)+'\n',encoding='utf8')
