"""Distinguish live cutoffs from forced, occluded and overridden switches."""
from samphire_collect import *
root=o/'SamphireFinal'
dest=e/'Final'
copy(root/'Corner.tsv',dest/'Corner.tsv')
r=read(root/'Range.tsv')
assert len(r)==31 and all(abs(float(x['enter'])-360)<.001 and abs(float(x['leave'])-424)<.001 for x in r)
upper={x['group']:float(x['farthest']) for x in r}
limits={(x['id'],x['level']):float(x['threshold']) for x in read(root/'Inventory.tsv')}
views=read(root/'Angles.tsv')+read(root/'Corner.tsv')
assert len(views)==821
assert all(int(x['redraw'])==0 and int(x['auto_a' if x['choice']==x['a'] else 'auto_b'])==0 and x['choice'] in [x['a'],x['b']] for x in views)
table=['id\ttier\tcameras\tvisible\tquarter_active\tlow_switch_m\toutside_max_m\tpeak']
for k,dist in sorted(limits.items()):
 if math.isinf(dist):continue
 g=[x for x in views if (x['id'],x['a'])==k]
 count=sum(int(x['visible_a'])+int(x['visible_b'])>0 for x in g)
 hidden=sum(bool(x['swapped']) for x in g)
 cut=dist/(2*math.tan(math.radians(57.5)))
 far=upper.get(k[0])
 row=[*k,len(g),count,hidden,round(cut,2),round(far,2) if far is not None else '',max(int(x['between']) for x in g)]
 table.append('\t'.join(map(str,row)))
 if not count:print('no signal',*row)
assert len(table)==40
(dest/'Observed.tsv').write_text('\n'.join(table)+'\n')
print('Seen, total, peak',sum(int(x['visible_a'])+int(x['visible_b'])>0 for x in views),len(views),max(int(x['between']) for x in views))
handoffs=read(root/'Gate.tsv')
assert len(handoffs)==56 and len([x for x in handoffs if x['bias']=='1.5'])==8
for name in ['Gate84A180InNear','Gate84A180InFar','Gate100A197InNear','Gate100A197InFar','LWQuay8Auto']:
 copy(root/(name+'.png'),dest/(name+'.png'))
print('Gate',len(handoffs),'visible',sum(int(x['near'])+int(x['far'])>0 for x in handoffs))
print('Above review',[(x['name'],x['changes']) for x in handoffs if int(x['changes'])>120])
for sub in [x for x in handoffs if x['bias']=='1.5']:print(sub['name'],sub['changes'],sub['near'],sub['far'])
