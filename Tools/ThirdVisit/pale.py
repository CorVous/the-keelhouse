from pathlib import Path
p=Path(__file__).parent
read=lambda f:(p/(f+'.cs.txt')).read_text(encoding='utf-8-sig')
cam=read('Decks')
cam=cam[cam.index('var points='):cam.index('System.IO.File.WriteAllLines(output+"floors')].replace('output+"camera.tsv"','"Tools/ThirdVisit/PaleViews.tsv"').replace('output+="Decks/"','output+=tag+"/"')
cam=cam.replace('||System.IO.File.Exists(output+a[0]+".jpg")','').replace('var points=','var output=directory;var points=').replace('var host=', 'var tripod=').replace('host.', 'tripod.').replace('Immediate(host)','Immediate(tripod)').replace('if(a.Length!=8','if((pilot&&!a[0].StartsWith("Reef"))||a.Length!=8')
for mode in ['Before','Pilot','Test','Fit','Live']:
 code=read("Pale").replace('var tag="PaleTest"','var tag="Pale'+mode+'"').replace('// WALL',read('PaleCut')).replace('// CHECK',read('PaleTests'))
 if mode!='Fit':code=code.replace('// VIEWS',cam)
 (p/'Output'/('Pale'+mode+'.cs.txt')).write_text(code,encoding='utf8')
