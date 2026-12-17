from verify import *
import zipfile,shutil,json
base=D.parent
dest=Path("Concepts/Keelhouse/Railspan")
dest.mkdir(exist_ok=True)
names=["WatchDavit","Harp","WatchGate","WatchRoof","WatchStep","WatchTow","WatchSea","WatchSide","WatchOver","WatchOuter","WatchFar","LineSound","LineSalt","LineGale","LineReturn","LineCrown","LineEast","Return"]
titles=["Copperback under the davits","Salt Harp looking in","Lettersea at the gates","Oilskins and tea","The six tides stair","From the tow office","The submerged steps","The lower landing","Over the watch","From the east","Out past the reef","Sound line","Salt incline","Gale line","The return bend","Over the crown","The outer wall","Coming back to shore"]
items=[];files=[]
def save(name,text):
 (dest/name).write_text(text,encoding="utf-8");files.append(name)
for k,label in zip(names,titles):
 key=str(len(items)+1).zfill(2)
 for src,folder in [('Closer' if k.startswith(('Watch','Line'))else 'Before','Before'),('After','After')]:
  fname=folder+'/High/'+key+'.jpg'
  (dest/fname).parent.mkdir(exist_ok=True,parents=True)
  shutil.copyfile(D/src/(k+'.jpg'),dest/fname);files.append(fname)
 prev,now,diff,a,b,r,s,n,j=stats[k]
 note=f"{prev:,} → {now:,} triangles across the view. "
 if diff:note+=f"Lark saves {a-b:,} and the railway saves {r-s:,}. "
 else:note+="Geometry count unchanged. "
 note+=f"Unity used the distant version for {j} of {n} rail and watch meshes in view."
 items.append([key,key+'   '+label,note])
assert len(items)==18 and near==far==set(cost)
save("Index.html",(base/'Guide.html').read_text(encoding="utf-8").replace("@rows@",json.dumps(items)))
save("Cameras.tsv","Camera\tBefore\tAfter\tSaved\tLark before\tLark after\tRail before\tRail after\tMeshes drawn\tDistant\n"+''.join('\t'.join(map(str,[k,*r]))+'\n' for k,r in stats.items()))
save("Notes.txt",(base/'README.md').read_text(encoding="utf-8"))
archive=dest/'Railspan.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==39 and z.testzip()is None
print(archive,archive.stat().st_size)
