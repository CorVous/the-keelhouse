from pathlib import Path
p=Path(__file__).parent
def read(name):
    return (p/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
source=read('Girder').replace('// TURN',read('Tube'))
camera=read('Decks').replace('output+"camera.tsv"','"Tools/ThirdVisit/GirderViews.tsv"')
cam=camera.split('var output=',1)[1].split('return new{scene.isDirty')[0]
for name in ['Pilot','Assembly','Install']:
    script=source
    if name!='Pilot':
        script=script.replace('int limit=1;', 'int limit=4;')
    if name=='Install':
        script=script.replace('bool save=false;', 'bool save=true;')
    else:
        check=cam.replace('Decks/',name+'/')
        if name=='Pilot':check=check.replace('if(a.Length!=8','if(!a[0].StartsWith("G0")||a.Length!=8')
        script=script.replace('// CAMERAS', 'var output='+check)
    (p/'Output'/('G'+name+'.cs.txt')).write_text(script,encoding='utf8')
(p/'Output/GCheck.cs.txt').write_text(camera.replace('Decks/','Live/'),encoding='utf8')
audit=source.replace('int limit=1;', 'int limit=4;').replace('// CAMERAS',read('CheckPlate'))
(p/'Output/GTest.cs.txt').write_text(audit,encoding='utf8')
prefix=source[:source.index('var original=f.sharedMesh')]
(p/'Output/GLive.cs.txt').write_text(prefix+"""
var mesh=f.sharedMesh;
var mc=f.GetComponent<MeshCollider>();
if(mesh.vertexCount!=37408||!mc||!mc.enabled||mc.sharedMesh!=mesh||!f.GetComponent<Renderer>().enabled)throw new Exception("Invalid bindings");
"""+read('CheckPlate')+'\nreturn new{sc.isDirty,n=mesh.vertexCount,first=notes.First(),last=notes.Last()};',encoding='utf8')
