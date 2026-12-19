from pathlib import Path
p = Path(__file__).parent
def read(name):
    return (p / (name+'.cs.txt')).read_text(encoding='utf-8-sig')
source=read('Corners').replace('// TURN',read('Tube'))
camera=read('Decks').split('var output=',1)[1].split('return new{scene.isDirty')[0]
for name in ['Preview','Fit']:
    if name=='Fit':
        script=source.replace('var fit=false;', 'var fit=true;')
    else:
        script=source.replace('// CAMERAS', 'var output='+camera.replace('Decks/', 'Fitted/').replace('if(a.Length!=8', 'if(!a[0].StartsWith("Corner0")||a.Length!=8'))
    (p/'Output'/(name+'.cs.txt')).write_text(script,encoding='utf8')
