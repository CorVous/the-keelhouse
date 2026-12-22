"""Recount recorded joint, attachment and wayfinding checks for B05–B13."""
from check_views import tab,distinct,total,maxv,cover
def raw(name,n):
    r=tab(name,False)
    assert len(r)==n,(name,len(r))
    return r
def lanes(name,n):
    r=raw(name,n)
    assert len({tuple(x[:3]) for x in r})==n
    assert all(all(x[j]=='0' for j in [4,5,6,9,10]) and not x[11] for x in r)
def timber():
    yaw=raw('BoardYaw',15)+raw('OffsetYaw',18)
    assert len({v[0] for v in yaw})==33 and all(v[1:]==['0','42000'] for v in yaw)
    a=tab('Plies/PliesSaved/Audit')
    assert len(a)==8 and len(distinct(a,'site'))==8
    assert total(a,'resets_before')==1148 and [r['site'] for r in a if r['resets_before']=='0']==['6']
    assert all(float(r['resets_after'])==0 and float(r['end_min_m'])>0 for r in a)
    c=raw('Heel/HeelSaved/Cuts',6)
    assert len({r[0] for r in c})==6 and all(r[2]=='0' for r in c)
    assert .033<max(float(v[3]) for v in c)<.034
    lanes('Heel/HeelFamily/Mesh',112)
    print('B05–06: 33 yaw records, eight walks, six end sections, 112 routes. Check up to 34 mm tier change.')
def rigging():
    r=tab('ThroatLiveTests',False)
    assert [x[1] for x in r if x[0]=='motion']==['Port lift','Starboard lift']
    assert r[-2:]==[['lift broad phase','0','0'],['summary','129248','0','12672','0']]
    assert {tuple(v[2:4]) for v in r if v[0]=='shaft'}=={(a,b) for a in ('1','-1') for b in ('1','-1')}
    a=tab('Stay/StayAngles')
    cover(a,'far','side','index')
    assert len(a)==132 and maxv(a,'chord_deviation_deg')<1.21
    r=tab('Stay/Reeds')
    cover(r,'far','x','laid')
    assert len(r)==172 and maxv(r,'side_gap_m')<.015 and maxv(r,'sill_gap_m')<.015
    g=tab('Stay/RollerGap')
    cover(g,'far','x')
    assert len(g)==8 and all(abs(float(v[k]))<.0001 for v in g for k in ('first_m','middle_m','last_m'))
    print('B07–08: four shaft positions, two lift envelopes, 132 angles, 172 guides, 24 strand checks.')
def fittings():
    w=tab('WickPost/Production')
    cover(w,'mesh','walk','side','station')
    assert len(w)==226 and maxv(w,'offset_mm')<.2 and all(int(r['sampled_faces'])>0 for r in w)
    assert len({r[0] for r in raw('WickPost/Views',27)})==27
    for f,n in [('ArchAfter',6),('DraftBores',3),('RailAfter',4),('DraftWalk',40)]:
        r=raw('Draft/'+f,n)
        assert all(x[-1]=='OK' for x in r)
        if f=='RailAfter':assert sum(int(x[1]) for x in r)==51
    s=tab('Signs/Saved/Check')
    cover(s,'tube','x')
    assert len(s)==33 and total(s,'old_intersections')==174 and all(int(x['fitted_brackets'])==4 and x['new_board_intersections']==x['near_pairs']=='0' for x in s)
    c=tab('Cord/Saved/Check')
    cover(c,'id')
    n={int(v['id']):int(v['spans']) for v in c}
    assert set(n)==set(range(16))-{11} and sum(n[k] for k in range(8))==180
    assert all(n[i]==n[i-8] for i in n if i>=8)
    assert all(int(v['contacts'])==2*int(v['spans']) and all(v[k]=='0' for k in ('unattached','degenerate','close_pairs','missing_plank_faces')) for v in c)
    for f in ['OakCheck','OakEdges']:
        rows=raw('Cord/Saved/'+f,20)
        assert sum(int(r[1]) for r in rows)==2591 and all(r[2]=='0' and r[4:7]==['0']*3 for r in rows)
    print('B09–11: 226 lamp records, 27 poses, 51 joints, 40 walks, 33 signs, 180 near and 178 far rope spans, 2,591 boards.')
def landings():
    turns=raw('Coast/CoastTurns',96)
    assert len({tuple(v[:4]) for v in turns})==96 and all(v[4:6]==['0','0'] for v in turns)
    walks=raw('Coast/CoastWalk',100)
    assert sum(int(v[3]) for v in walks)==184030 and all(v[3]==v[4] and v[-1]=='OK' and v[7]=='0' for v in walks)
    for name in ('CoastBefore','Coast'):
        o=raw(name+'/CoastOverlaps',36)
        assert sum(int(v[-1]) for v in o)==92
        assert {v[0]:int(v[-1]) for v in o if int(v[-1])}=={'near Long sands':46,'far Long sands':46}
    t=tab('Tinplate/TinplateSaved/Verified')
    cover(t,'Level')
    assert len(t)==3 and total(t,'FootChecks')==28 and 0<maxv(t,'MaxAbsGapM')<.00025 and maxv(t,'InkConflicts')==0
    lanes('Tinplate/TinplateWalks/Mesh',112)
    lanes('Tinplate/TinplateEdges/Mesh',160)
    print('B12–13: 96 turns and 100 walks, same two Long sands post contacts. 28 sockets, 112 walks, 160 edges.')
if __name__=='__main__':
    if not __debug__:raise RuntimeError('Run without -O')
    timber()
    rigging()
    fittings()
    landings()
