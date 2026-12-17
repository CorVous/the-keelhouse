"""Salt Harp diagnostics with the KeelBays export geometry active."""
from collections import defaultdict
from statistics import median
import sys
from cargo import assemble, root, movement, rows, save

out = root/'Output'
names = ['Sounder','Latch','Delta','Dikes','DryBed']

def prepare():
    for tag in names:
        assemble(tag,names)
    common = (root/'HarpBase.cs.txt').read_text()
    fold = (root/'Dowel.cs.txt').read_text()
    fold = fold[fold.index('int fold('):fold.index('var folds=new')]
    dikes = (out/'Dikes.cs.txt').read_text()
    cams = dikes[dikes.index(' var close=new'):dikes.index(' views=views.Concat(new[]{new[]{"Right"')]
    source = (root.parents[1]/'Assets/Editor/Nightjar/KeelBeds.cs').read_text()
    code = source[source.index('        internal static'):source.rindex('    }\n}')].replace('internal static ','')
    code = code.replace('FindBeds(Scene scene)','FindBeds(UnityEngine.SceneManagement.Scene surveyScene)')
    code = code.replace('scene.GetRootGameObjects','surveyScene.GetRootGameObjects')
    code = code.replace('KeelDistance','Nightjar.KeelDistance').replace('VertexAttribute.','UnityEngine.Rendering.VertexAttribute.')
    code = code.replace('IndexFormat.UInt32','UnityEngine.Rendering.IndexFormat.UInt32')
    for tag in names:
        path = out/(tag+'.cs.txt')
        s = path.read_text().replace('// EXPORTED_HULL',common)
        s = s.replace('// CONNECTED_FOLD',fold).replace('// BED_METHODS',code).replace('// BED_VIEWS',cams)
        path.write_text(s,newline='\n')
    assemble('BayCheck',['BayCheck'])
    route = (out/'BayCheck.cs.txt').read_text()
    route = route[route.index(' var lines=scene.'):route.rindex('}finally{\n foreach(var r in sources')]
    test = (out/'DryBed.cs.txt').read_text()
    move = test[:test.index(' var close=new')]+route.replace('BayCheck','BedMove')+test[test.rindex('}finally{\n foreach(var g in root.'):]
    (out/'BedMove.cs.txt').write_text(move,newline='\n')

    audit = (root/'BedVerify.cs.txt').read_text()
    redo = move[:move.index('        MeshRenderer[] FindBeds(')]+audit+move[move.index(' var lines=scene.'):]
    redo = redo.replace('BedMove.tsv','BedVerify.tsv').replace('run==0?paths','run==1?paths')
    redo = redo.replace('(run+part+Array.IndexOf(paths,key))','(1+run+part+Array.IndexOf(paths,key))')
    redo = redo.replace('}finally{\n foreach(var g in root','}finally{\n foreach(var r in originalBeds)r.forceRenderingOff=false;\n foreach(var g in root')
    (out/'BedVerify.cs.txt').write_text(redo,newline='\n')

    frames=(root/'BeamFrames.cs.txt').read_text()
    test=frames[frames.index(' views=views.Concat(new[]{new[]{"Pier"'):frames.index(' }finally{sun.shadowResolution')]
    test=test.replace('(reorder?"BeamReorder.tsv":"BeamFrames.tsv")','"BedFrames.tsv"')
    final=redo[:redo.index(" var records=new List<string>();")]+' mode("Variant");\n'+test+redo[redo.rindex('}finally{\n foreach(var r in originalBeds'):]
    (out/'BedFrames.cs.txt').write_text(final,newline='\n')

def score(tag,table,views,blocks,options):
    data=defaultdict(dict)
    base=options[0]
    for k,m,r,n,s,e in rows(tag):
        if m=='Warm':
            continue
        assert m in options and m not in data[k,int(r)] and n=='10'
        data[k,int(r)][m]=float(e)
    keys=sorted({k for k,i in data})
    assert len(keys)==views and len(data)==views*blocks
    for arm in options[1:]:
        for view in keys+(['All'] if views>1 else []):
            pairs=[(data[k,i][base],data[k,i][arm]) for k in keys for i in range(blocks) if view in ('All',k)]
            a,b=zip(*pairs)
            d=[x-y for x,y in pairs]
            table.append([tag,view,arm,len(pairs),sum(x<=10 for x in a),sum(x<=10 for x in b),
                          sum(x>0 for x in d),median(a),median(b),median(d),max(a),max(b)])

def main():
    if sys.argv[1:]==['--prepare']:
        prepare()
        return
    table=[['Trial','View','Change','Pairs','BeforePass','AfterPass','Faster','Before','After','Saving','BeforeMax','AfterMax']]
    score('Sounder',table,1,12,['All','Small','Quarter','Rail','Bays','Cars','Harp','Soil','Gates'])
    score('Latch',table,5,10,['Authored','Hull','Soil','Range','All'])
    score('Delta',table,5,14,['Authored','Joined','Folded'])
    score('Dikes',table,12,8,['Authored','Joined'])
    score('DryBed',table,12,8,['Authored','Variant'])
    save('HarpCosts',table)
    assert rows('DikesEyes')==rows('DryBedEyes')
    for tag,count in [('Latch',20),('Delta',10),('Dikes',201),('DryBed',201)]:
        images=rows(tag+'Pixels')
        assert len(images)==count==len({tuple(x[:2]) for x in images})
        assert all(x[6]=='0' for x in images)
        print(tag,len(images),max(int(x[2]) for x in images),*[sum(int(x[i]) for x in images) for i in (3,4)])
    movement('BedMove')
    movement('BedVerify')
    groups=rows('BedVerifyList')
    assert len(groups)==9
    totals=[sum(int(x[i])for x in groups)for i in range(1,5)]
    assert totals[:3]==[117,400330,202740]
    print('Originals, vertices, triangles and bytes',totals)
    counts={(int(h),int(n)):int(p)for h,n,p,*_ in rows('BedSwitch')}
    assert counts[120,117]>0 and counts[120,9]==0
    assert counts[2300,117]==0 and counts[2300,9]>0
    print('Changed pixels with each level suppressed',counts)

if __name__=='__main__':
    main()
