"""Check the final rail controls and same-eye regressions after changing district 14."""
from samphire_collect import *
p=session('Return')
copy(p/'Rail.tsv',e/'Return/Rail.tsv')
g=read(p/'Rail.tsv')
assert len(g)==72 and len({(x['angle'],x['scale']) for x in g})==72
assert all(int(x['choice'])==(1 if float(x['scale'])<1 else -1) and x['district']=='False' and
           int(x['autoMatch'])==int(x['redraw'])==0 for x in g)
for scale in sorted({x['scale'] for x in g}):
 h=[x for x in g if x['scale']==scale]
 print('Rail',scale,len(h),'seen',sum(int(x['above60'])>0 for x in h),'peak',max(int(x['above60']) for x in h))
 assert any(int(x['above60'])>0 for x in h)
for key in ['WQuay8Auto','RQuay58Auto','WCrane12Auto']:
 copy(p/'High'/(key+'.jpg'),e/'Return/High'/(key+'.jpg'))
for name in ['Saved','Return','High']:
 a={x[0]:int(x[1]) for x in read(e/'Route'/name/'Moves.tsv',False)}
 b={x[0]:int(x[1]) for x in read(p/name/'Moves.tsv',False)}
 assert a.keys()==b.keys()
 changed=sorted([(k,a[k],b[k]) for k in b if a[k]!=b[k]],key=lambda x:x[2]-x[1],reverse=True)
 print('After district change',name,len(changed),changed[:5])
 print('Cuts',sum(x[1]=='Q14' for x in read(p/name/'Cuts.tsv',False)))
with (e/'Return'/'VersusPlatform.tsv').open('w',encoding='utf8') as f:
 f.write('profile\tcount\told_sum\tnew_sum\tpeak\tkey\tover120\tregressions\tlargest_increase\tat\n')
 for name in ['Saved','Return','High']:
  a,b=[{x[0]:int(x[1]) for x in read(q/name/'Moves.tsv',False)} for q in [e.parent/'Platform/PlatformFinal',p]]
  delta={k:b[k]-a[k] for k in a}
  f.write('\t'.join(map(str,[name,len(a),sum(a.values()),sum(b.values()),max(b.values()),max(b,key=b.get),
    sum(v>120 for v in b.values()),sum(v>0 for v in delta.values()),max(delta.values()),max(delta,key=delta.get)]))+'\n')
