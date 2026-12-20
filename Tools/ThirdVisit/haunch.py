from pathlib import Path
import sys
t=Path(__file__).resolve().parent
o=t/'Output'
key=sys.argv[1]
assert key in ('HaunchTrial','HaunchSaved')
raw=(o/'PerchD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' views=views.Concat(')
b=raw.index(' }finally{scope?.Dispose();',a)
part='\n'.join((t/p).read_text(encoding='utf-8-sig') for p in ['HaunchBuild.cs.txt','HaunchPass.cs.txt'])
left=part.index(' var proofs=')
right=part.index(' var site=')
index=raw.index(' var arrivalType=')
head=raw[:index]+part[:part.index(' var cw=')]+part[left:right]+raw[index:a]
part=part[part.index(' var cw='):left]+'System.IO.File.WriteAllText(outdir+"Active.txt",proxy160.sharedMesh.name+" "+proxy160.sharedMesh.vertexCount+" "+proxy160.sharedMesh.triangles.Length/3);'+part[right:]
(o/(key+'.cs.txt')).write_text(head.replace("Tools/Visit/Output/bench/Output/PerchD/","Tools/ThirdVisit/Output/"+key+"/").replace('1920','960').replace('1080','540')+part+'\n'+raw[b:],encoding='utf8')
