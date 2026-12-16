"""Check the Returning Fish against the state immediately before fitting it."""
from pathlib import Path
import sys,collections,re,csv,hashlib,struct,math
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Range.verify import git,split,project
def lines(name):
    return list(csv.reader((here/'Output'/(name+'.tsv')).read_text().splitlines(),delimiter='\t'))
def main():
    base='5a20399a'
    scene='Assets/Scenes/Keelhouse.unity'
    before=split(git('show',base+':'+scene))
    after=split((project/scene).read_bytes())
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
    assert (1,go) in fresh and b'm_Name: Salt - The Returning Fish' in after[(1,go)]
    assert count=={1:18,4:18,23:10,33:10,65:6,64:1,205:5}
    assert not git('diff','--name-only',base,'--','Assets/Scenes/Keelhouse Trials.unity')
    nearest=math.inf
    for name,_,x,y,z,v,t,digest in lines('Specs'):
        data=(here/'Output'/(name+'.bin')).read_bytes()
        for i in range(int(v)):
            a,b,c=struct.unpack_from('<fff',data,28*i)
            nearest=min(nearest,float(x)+a)
            assert abs(float(z)+c)<70
        assert int(v)*28+int(t)*6==len(data) and hashlib.sha256(data).hexdigest()==digest
        meta=(project/'Assets/Nightjar/Keelhouse/Homeflight'/(name+'.asset.meta')).read_bytes()
        guid=re.search(rb'guid: (\w+)',meta)[1]
        assert sum(guid in after[k] for k in fresh if k[0]==33)==1,name
    meta=(project/'Assets/Nightjar/Keelhouse/Homeflight/Homeflight deck and rails.asset.meta').read_bytes()
    guid=re.search(rb'guid: (\w+)',meta)[1]
    assert sum(guid in after[k] for k in fresh if k[0]==64)==1
    assert len(lines('Solids'))==6 and len(lines('Walk'))==10360
    assert (here/'Output/Saved.txt').read_text(encoding='utf-8-sig').strip()=='10360 samples, 0 missed, 0 obstructions'
    assert 'All ten meshes' in (here/'Output/Verified.txt').read_text(encoding='utf-8-sig')
    assert not (here/'Output/Clearance.txt').read_text(encoding='utf-8-sig').strip()
    from Transit.Replay.replay import lines as services
    salt=list(services('Keelhouse'))[1]
    assert salt['title']=='Keelhouse Salt'
    # Compare both track centrelines with the innermost edge of every mesh.
    # Use the horizontal cabin rectangle from the Transit sightline check.
    k=math.hypot(515,65)
    route=[((x-317.5)*515/k-(z-347.5)*65/k,(x-317.5)*65/k+(z-347.5)*515/k)
           for x,y,z in salt['route']]
    hull=[]
    for (x,z),(u,w) in zip(route,route[1:]):
        if min(z,w)>80 or max(z,w)<-80:continue
        assert abs(x-u)<.001 and abs(w-z)>1
        hull.append(max(x,u)+(1.92*abs(w-z)+3.38*abs(u-x))/math.hypot(w-z,u-x))
    assert len(hull)>95 and nearest-max(hull)>.5
    print(len(hull),'Salt segments, modeled lateral gap',round(nearest-max(hull),3),'m')
    print("Original objects and Trials preserved. Ten visible meshes plus the walking surface verified.")
if __name__=='__main__':main()
