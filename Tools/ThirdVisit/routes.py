"""Prepare movement checks. Run after returns.py. No generated file is part of the game."""
from pathlib import Path
base=Path(__file__).resolve().parent
out=base/'Output'
def read(name):return (base/name).read_text(encoding='utf-8-sig')
def save(name,s): (out/(name+'.cs.txt')).write_text(s,encoding='utf8')
header=read('LeeWalk.cs.txt').split('var player=')[0]+'string outdir="Tools/ThirdVisit/Output/";\n'
save('Spat',header+read('../Spatway/Motion.cs.txt').replace('@phase@','Spat')+'\nreturn new{sc.isDirty,n=log.Count,bad=failures.Count};')
save('Reader',read('../Visit/Mechanisms.cs.txt').replace('Tools/Visit/Output/','Tools/ThirdVisit/Output/'))
save('Shells',read('../SurfaceReview/WalkShells.cs.txt').replace('Tools/SurfaceReview/Output/','Tools/ThirdVisit/Output/'))
save('Inside',read('Terrace.cs.txt').replace('2.47f,2.83f','2.73f,2.86f').replace('V(-3.71f,','V(-2.86f,').replace('V(5.3f,','V(4.9f,').replace('Terrace.tsv','TerraceInside.tsv'))
save('Sweep',read('Output/Returns.cs.txt').replace('-.76f,-.48f,0f,.48f,.76f','-.62f,.62f').replace('stage="V7"','stage="Sweep"'))
for phase in ('Still','Lifted','Released'):
    save(phase,read('Decks.cs.txt').replace('Decks/',phase+'/'))
save('WeatherImport',read('SkyImport.cs.txt').replace('Keelhouse/Landfall/Weather.shader','Weather.shader').replace('Nightjar/Landfall','Nightjar/Weather'))
