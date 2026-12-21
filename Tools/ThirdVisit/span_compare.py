"""Compare installed preview against the tested candidate, including batches."""
from pathlib import Path
import math
from span_reach_report import rows,keep_run,keep,E
from shutil import copyfile
def compare():
    d=E.parents[1]/'Output/SpanInstalled'
    assert 'restored = True' in d.with_suffix('.txt').read_text(encoding='utf-8-sig')
    keep(d.with_suffix('.txt'),'Installed.txt')
    for k in ['Changes','Trace','Feet','Results','Trial']:keep(d/(k+'.tsv'),'Installed'+k+'.tsv')
    ideal=rows(E,'ReserveChanges')
    actual=rows(d,'Changes')
    def key(row):
        return (row['group'],row['anchor'],row['levels'],row['members'],row['size'])
    def sort(r):return key(r)+(float(r['trial']),)
    assert len(ideal)==len(actual)==307
    checks=['group\tanchor\tlevels\tmembers\tsize\tbefore\ttested\tinstalled\tmatch']
    for a,b in zip(sorted(ideal,key=sort), sorted(actual,key=sort)):
        match=key(a)==key(b) and math.isclose(float(a['trial']),float(b['old']),rel_tol=2e-5)
        checks.append('\t'.join((*key(a),a['old'],a['trial'],b['old'],str(match))))
        if not match:print('range mismatch',a['binding'],key(a),a['trial'],key(b),b['old'])
    (E/'InstalledComparison.tsv').write_text('\n'.join(checks)+'\n',encoding='utf8')
    assert not any(l.endswith('False') for l in checks)
    assert not (d/'Shortfalls.tsv').read_text(encoding='utf-8-sig').strip()
    views=rows(d,'Results')
    assert len(views)==32 and not any(int(r['newMissing']) or int(r['changed']) or int(r['redraw']) for r in views)
    watch=rows(d,'Trial')
    assert len(watch)==20 and not any(int(r['redraw']) or int(r['change']) for r in watch)
    for row in watch[:2]:
        assert min(int(row[k]) for k in ['deck','posts','tube','pressure'])>0
        assert all(int(row[k])==0 for k in ['missingDeck','missingPosts','missingTube','missingPressure'])
    for name in ['WatchNew.jpg','BroadNew.jpg','B0V9New.png','B13V9New.png','B50V9New.png']:
        if (d/name).is_file():copyfile(d/name,E/('Installed'+name))
    print('Matched distances',len(actual),'watch',len(watch),'additional crops',len(views))
    print('Floor signals',[(v['index'],v['deckVisible']) for v in views if v['pose']=='9'])
if __name__=='__main__':compare()
