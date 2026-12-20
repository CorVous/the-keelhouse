from flute_check import proof,table,write,e
proof('Reach',['Trace.tsv','Steps.tsv','Trips.tsv'])
data=table(e/'Reach/Steps.tsv')
assert len(data)==48 and all(int(r['control'])==0 for r in data)
rows=[['group','level','exposed','with_signal','sum_pixel_change','largest_change','max_auto_error','largest_eye']]
for i in ('2732','2733'):
 for j in ('0','1'):
  a=[r for r in data if r['id']==i and r['level']==j and r['proxy']=='False']
  high=max(a,key=lambda r:int(r['changed']))
  rows.append([i,j,len(a),sum(int(r['before'])>0 for r in a),sum(int(r['changed']) for r in a),high['changed'],max(min(int(r['auto_vs_near']),int(r['auto_vs_far'])) for r in a),high['eye']])
  print(*rows[-1])
write('ReachViews',rows)
for r in table(e/'Reach/Trace.tsv'):
 if r['name']=='all' or int(r['local_difference'])>=10:print(*r.values())

