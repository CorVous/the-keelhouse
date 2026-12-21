"""Keep diagnostic costs with raw intervals, control images, count checks and editor restore records."""
import shutil,sys
from interval_cost import t,rows,audit
def collect(tag,cases,extra):
    output=t/'Output'/tag
    record=t/'Evidence/Impulse'
    if tag!='Impulse':record=record/tag
    message=output.with_suffix('.txt').read_text(encoding='utf-8-sig')
    assert all(f in message for f in ('same = True','isDirty = False','activeUndo = 3, afterUndo = 3','restored = True','Count = 1370',f'results = {cases*216} ')),message
    audit(output)
    record.mkdir(parents=True,exist_ok=True)
    data=rows(output/'Costs.tsv')[1:]
    view=rows(output/'Images.tsv')[1:]
    assert len(data)==len(view)==cases
    assert {(r[0],r[1]) for r in data}=={(r[0],r[1]) for r in view}
    assert all(int(r[3])==0 for r in view if r[1] in ('Copy','Full','Compile'))
    assert sum(int(r[4])>0 and r[1] in ('Back','All','BackAll') for r in view)==len({r[0] for r in view})
    if tag.endswith('Hull'):
        shapes=rows(output/'Packed.tsv')[1:]
        assert {r[0] for r in shapes}=={'Thin','Trim','Broad','Max'}
        assert all(int(r[2])==int(r[3])+int(r[4]) and int(r[5])==3*(int(r[3])+2*int(r[4])) for r in shapes)
        for r in view:
            if r[1] in ('Thin','Trim','Broad','Max') and int(r[4])>0:
                print('Flagged difference, keep out of production',tag,*r[:5])
    for file in ['Costs.tsv','Images.tsv','Probe.tsv']+extra.split():
        shutil.copyfile(output/file,record/file)
    shutil.copyfile(output.with_suffix('.txt'),record/'Result.txt')
    print(tag,len(data),cases*216)
if __name__=='__main__':
    collect('Impulse',24,'Visible.tsv FarNormal.jpg FarBack.jpg FarOmit.jpg')
    collect('Split',26,'PierBackClay.jpg PierBackRivet.jpg PierZAll.jpg PierNormal.jpg')
    collect('VaultFaces',18,'Forms.tsv Closed.tsv')
    collect('PackHull',16,'Packed.tsv')
    collect('PairHull',16,'Packed.tsv Inputs.tsv PierNormal.jpg PierTrim.jpg StartNormal.jpg StartTrim.jpg')
    tag='HeldHull'
    output=t/'Output'/tag
    record=t/'Evidence/Impulse'/tag
    message=output.with_suffix('.txt').read_text(encoding='utf-8-sig')
    assert all(f in message for f in ('same = True','isDirty = False','activeUndo = 3, afterUndo = 3','restored = True','Count = 1370','results = 3888 ')),message
    audit(output)
    record.mkdir(parents=True,exist_ok=True)
    data=rows(output/'Costs.tsv')[1:]
    view=rows(output/'Images.tsv')[1:]
    covered=rows(output/'Coverage.tsv')[1:]
    listed=rows(output/'Packed.tsv')[1:]
    assert listed==[x for x in rows(t/'Output/PairHull/Packed.tsv')[1:] if x[0]=='Thin']
    assert len(covered)==78 and len(listed)==26
    assert {r[1] for r in covered}=={r[1] for r in listed}
    poses=[r[1] for r in rows(t/'Evidence/LaceWalk/LaceWalkDAreas.tsv')[1:]]+[r[0] for r in covered]
    assert len(poses)==len(set(poses))==202
    assert len(view)==606 and {(v[0],v[1]) for v in view}=={(p,m) for p in poses for m in ['Normal','Thin','Full']}
    assert len(data)==18 and {v[0] for v in data}==set('Right Arc Orchard ReverseHomes WatchOuter Low'.split())
    flags={r[0] for r in view if int(r[4])>0}
    for file in ['Costs.tsv','Images.tsv','Probe.tsv','Packed.tsv','Coverage.tsv','Inputs.tsv']:
        shutil.copyfile(output/file,record/file)
    shutil.copyfile(output.with_suffix('.txt'),record/'Result.txt')
    for site in set('Right WatchOuter Below3 Outer4 Dim5'.split())|flags:
        for mode in ['Normal','Thin']:
            path=output/(site+mode+'.jpg')
            if path.is_file():shutil.copyfile(path,record/path.name)
    for name in ['Thin','Full']:
        subset=[r for r in view if r[1]==name]
        print(tag,name,len(subset),'peak',max(int(r[2]) for r in subset),'over 8',sum(int(r[4]) for r in subset),'flags',len(flags))

