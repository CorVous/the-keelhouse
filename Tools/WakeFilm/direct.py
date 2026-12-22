from find import *
def glide(ref,dist=0,across=0,dy=0,pan=0,tilt=0,lens=0):
 x,y,z,a,b,c,f=ref
 yaw=math.atan2(a-x,c-z)
 pitch=math.atan2(b-y,math.hypot(a-x,c-z))
 x+=math.sin(yaw)*dist+math.cos(yaw)*across
 z+=math.cos(yaw)*dist-math.sin(yaw)*across
 y+=dy
 yaw+=math.radians(pan)
 pitch+=math.radians(tilt)
 return [x,y,z,x+math.sin(yaw)*20,y+20*math.tan(pitch),z+math.cos(yaw)*20,lens or f]
def shot(key,end,ref,entry=(),exit=(),light=0,**opts):
 if isinstance(ref,str):ref=views[ref]
 n=round(end*24)
 duration=n-sum(t['frames'] for t in takes)
 assert duration>0
 t=take(f'c{len(takes)+1:02d}'+key,glide(ref,*entry),glide(ref,*exit),frames=duration,light=light,phase=end,**opts)
 takes.append(t)
takes=[]
def roll(job):
 if job=='draft':
  items=[]
  for t in takes:items.append(dict(t,name='d'+t['name'][1:],width=512,frames=5))
 elif job.startswith('patch'):
  items=[t for i,t in enumerate(takes) if i+1 in list(map(int,sys.argv[2:]))]
 else:items=takes
 (out/(job+'.txt')).write_text('\n'.join(t['name'] for t in items))
 if job!='draft':
  (out/'edit.jsonl').write_text(''.join(json.dumps(t)+'\n' for t in takes))
  (out/'edit.txt').write_text('\n'.join(t['name'] for t in takes))
 enqueue(job,items)
