"""Check the Gale promenade against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='3bd3c483'
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show',base+':'+scene))
    # Check the original installation on its own. Seats/verify.py checks the next revision.
    after=split(git('show','3830b1ce:'+scene))
    delta=[k for k in before if before[k]!=after.get(k)]
    fresh=after.keys()-before.keys()
    print("Old records changed",len(delta),delta[:4])
    count=collections.Counter(k[0]for k in fresh)
    print("New records",count)
    roots=(1660057539,9223372036854775807)
    assert delta==[roots] and after[roots].startswith(before[roots])
    row=re.fullmatch(rb'  - \{fileID: (\d+)\}\r?\n',after[roots][len(before[roots]):])
    assert row and (4,int(row[1])) in fresh
    root=after[(4,int(row[1]))]
    go=int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',root)[1])
    assert (1,go) in fresh and b'm_Name: Gale - leeward promenade' in after[(1,go)]
    assert count=={1:85,4:85,23:40,33:40,65:44,205:20}
    assert not git('diff','--name-only',base,'3830b1ce','--','Assets/Scenes/Keelhouse Trials.unity')
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Mile'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    assert len(lines('Solids'))==44 and len(lines('Walk'))==9288
    assert (here/'Output/Saved.txt').read_text(encoding='utf-8-sig').strip()=='9288 samples, 0 missed, 0 obstructions'
    log=(here/'Output/SavedLanes.txt').read_text(encoding='utf-8-sig')
    assert 'All 40 meshes' in log and '54962 points on two paths' in log and '0 issues' in log
    from Transit.Replay.replay import lines as services
    g=list(services('Keelhouse'))[2]
    sites=lines('Sites')
    assert g['title']=='Keelhouse Gale' and g['stopCount']==9
    assert len(sites)==20
    for row in sites:
        name,n,kind,i,j,x,y,z,yaw=row
        if kind=='seat':assert g['starts'][int(i)]<int(n)<g['starts'][int(i)+1]
        if kind=='seal':assert int(n)==g['starts'][int(i)]+int(j)*16
    assert [r[0]for r in sites[:9]]=='Cape Reef Draft Pools Clay Comb Loom Bell North'.split()
    print('All placements verified and original scene objects preserved.')
if __name__=='__main__':main()
