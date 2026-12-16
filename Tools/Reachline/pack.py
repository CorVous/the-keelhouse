from selections import *
import zipfile,shutil,json
root=folder.parent
package=Path("Concepts/Keelhouse/The long view")
package.mkdir(exist_ok=True)
names={'Harp':'Salt Harp','Homes':'Lockwater · Canal household','Bank':'Bank · White Forest approach','Slings':'Slings · Menders Loft','Pearl':'The first pearl'}
order=list(names)+[k for k in v0 if k not in names]
items=[]
files=['Counts.tsv','Views.tsv','Profiles.tsv','Index.html']
shutil.copyfile(root/'Views.tsv',package/'Views.tsv')
coords={r[0]:r[1:]for r in rows('../Views')}
with (package/'Counts.tsv').open('w')as f:
 print('View','Before','After','Fewer','Profiles','Renderers',sep='\t',file=f)
 for key in order:
  k,b,a,delta,num=next(r for r in changes if r[0]==key)
  note='Camera at '+', '.join(f'{float(p):.1f}'for p in coords[k][:3])+' m  ·  '+format(c0[k][0],',')+' mesh renderers selected in both views'
  items.append([k,names.get(k,k),note,b,a,num])
  print(k,b,a,delta,num,c0[k][0],sep='\t',file=f)
  for stage in ['Before','After']:
   (package/stage).mkdir(exist_ok=True)
   file=stage+'/'+k+'.jpg'
   assert (folder/file).stat().st_size>8000
   shutil.copyfile(folder/file,package/file);files.append(file)
with (package/'Profiles.tsv').open('w')as f:
 print('Structure','Full triangles','Distant triangles','Views at distance',sep='\t',file=f)
 for i,q in choices.items():print(q[-1],q[3],q[4],counts[i],sep='\t',file=f)
(package/'Index.html').write_text((root/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(items)),encoding='utf-8')
arc=package/'The long view.zip'
with zipfile.ZipFile(arc,'w',zipfile.ZIP_DEFLATED)as z:
 for file in files:z.write(package/file,file)
with zipfile.ZipFile(arc)as z:assert len(z.namelist())==84 and z.testzip()==None
print(arc,arc.stat().st_size)
