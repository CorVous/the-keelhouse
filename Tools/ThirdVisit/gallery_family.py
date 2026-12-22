from gallery_fit import *
import traceback
out=o/'JointRules'
out.mkdir(exist_ok=True)
def assess(key):
    v=read(key);delta,count,edits=fit(v)
    p=v['pos'];u=v['uv']
    run=p[:,:,1]-u[:,:,2]
    slope=np.ptp(run)
    if np.any(delta[:,:,0]) and np.max(abs(run[(delta!=0).any(2)]))>.0001:
        raise ValueError(('sloped shaft',slope))
    # The individual skins sit on a second deck, confirmed with FinDeck.
    # Keep all their original heights and the hidden contacts.
    assert count['soffit']==2
    delta[np.isin(v['id'],[ix for ix,row in edits.items() if row[0]==1])]=0
    edits={i:r for i,r in edits.items() if r[0]!=1}
    count['soffit']=0
    if not edits:return (key,0,0,0,0,0,0,0,0,0,float(slope))
    old,new=verify(v,delta)
    assert not new-old,(key,len(new-old))
    # Require every modified vertex to belong to a joint that has the fault
    # at least once per kind of change within this mesh.
    touched=np.unique(np.array(list(old)).reshape(-1))
    active=set(v['id'][touched].flatten().tolist())
    assert {val[0] for val in edits.values()}=={val[0] for ix,val in edits.items() if ix in active},key
    def differing(pairs):
        return sum(not np.array_equal(v['rgba'][a,0],v['rgba'][b,0]) for a,b in pairs)
    with (out/(key+'.tsv')).open('w',encoding='utf8') as f:
        for i,t in sorted(edits.items()):
            f.write('\t'.join(map(str,[i,*t]))+'\n')
    return [key,len(edits),len(old),len(new),differing(old),differing(new),count['soffit'],count['stem'],count['rib'],count['hinge'],float(slope)]
if __name__=='__main__':
    todo=[r.split('\t')[0] for r in (o/'Roster.tsv').read_text(encoding='utf-8-sig').splitlines()]
    assert len(set(todo))==len(todo)==160
    result=[];bad=[]
    for key in sorted(todo):
        try:result.append(assess(key))
        except Exception as ex:
            bad.append((key,repr(ex)));traceback.print_exc(limit=1)
    (out/'Test.tsv').write_text(''.join('\t'.join(map(str,r))+'\n' for r in result),encoding='utf8')
    (out/'Reject.tsv').write_text(''.join('\t'.join(map(str,r))+'\n' for r in bad),encoding='utf8')
    print('reviewed',len(result),'rejected',len(bad),'unmodified',sum(not row[1] for row in result))
    print('by duty',collections.Counter(key.split()[1] for key,_ in bad))
    print('totals',np.array([r[1:10] for r in result if r[1]]).sum(0))

