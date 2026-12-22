from pathlib import Path
p=Path(__file__).parent
read=lambda n:(p/(n+'.cs.txt')).read_text(encoding='utf-8-sig')
shot=read('Decks')
shot=shot[shot.index('var points='):shot.index('System.IO.File.WriteAllLines(output+"floors')].replace('output+"camera.tsv"','"Tools/ThirdVisit/WatchViews.tsv"').replace('output+="Decks/"','output+=tag+"/"')
shot=shot.replace('||System.IO.File.Exists(output+a[0]+".jpg")','')
scan=read('Joints')
scan=scan[scan.index('var d=root'):scan.index('return new{scene')].replace('var all=root','var visible=root').replace('all.Where','visible.Where').replace('all.Count','visible.Count').replace('var output="Tools/ThirdVisit/Output/";','')
scan=scan.replace('System.IO.File.ReadAllLines(output+"joints.tsv")','new[]{tag+"\\t224\\t13\\t-3216\\t30\\t34\\t177",tag+"Far\\t224\\t13\\t-3216\\t30\\t34\\t177"}').replace('lod==0','lod==(a[0].EndsWith("Far")?1:0)')
for mode in ['Before','Test','Install','Live']:
 code=read('WatchFit').replace('var tag="LarkTest"',f'var tag="Lark{mode}"')
 if mode!='Install':code=code.replace('// SURVEY','{'+scan+'}').replace('// CAMERA',shot)
 (p/'Output'/('Lark'+mode+'.cs.txt')).write_text(code,encoding='utf8')
