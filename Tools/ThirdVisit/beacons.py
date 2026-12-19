from pathlib import Path
p=Path(__file__).parent
def read(name):
    return (p / (name+'.cs.txt')).read_text(encoding='utf-8-sig')
source=read('Beacons').replace('// TURN',read('Tube'))
camera=read('Decks').replace('camera.tsv','MarkerViews.tsv')
(p/'Output/Markers.cs.txt').write_text(camera,encoding='utf8')
cam=camera.split('var output=',1)[1].split('return new{scene.isDirty')[0]
for name in ['Trial','Save']:
    if name=='Save':
        script=source.replace('bool save=false;', 'bool save=true;')
    else:
        script=source.replace('// CAMERAS', 'var output='+cam.replace('Decks/', 'Trials/').replace('if(a.Length!=8', 'if(!a[0].StartsWith("Marker0")||a.Length!=8'))
    (p/'Output'/(name+'.cs.txt')).write_text(script,encoding='utf8')
import orbit
import re
dusk=re.sub(r'    foreach\(var line in System.IO.File.ReadAllLines\("Tools/GlassDive/Views.tsv".*', '    foreach(var line in System.IO.File.ReadAllLines("Tools/ThirdVisit/Output/MarkerViews.tsv")){',orbit.dive)
dusk=dusk.replace('Clock.tsv','MarkerDusk.tsv').replace('new[]{-3600,0}','new[]{-1800}').replace('"Night":"Day"','"Night":"Dusk"')
(p/'Output/Dusk.cs.txt').write_text(dusk,encoding='utf8')
