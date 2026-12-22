"""Pair the six reimported meshes with their original streams, alternating order at the same eye."""
from pathlib import Path
import re,subprocess,sys
t=Path(__file__).resolve().parent
o=t/'Output'
for p in sorted((o/'VeilSave').glob('Root air *.asset')):
 y=p.read_text(encoding='utf8')
 for key,ext in (('_typelessdata','vb'),('m_IndexBuffer','ib')):
  data=bytes.fromhex(re.search(r'\b'+key+r': ([a-f0-9]+)',y).group(1))
  p.with_suffix('.'+ext).write_bytes(data)
s=(o/'VeilCheck.cs.txt').read_text(encoding='utf8')
a=s.index('   var ms=new[]{VeilMesh')
b=s.index('  if(fog108.Length==0)',a)
s=s[:a]+r'''
   string path110="Tools/ThirdVisit/Output/VeilSave/"+m.m.name;
   byte[] v110=System.IO.File.ReadAllBytes(path110+".vb"),i110=System.IO.File.ReadAllBytes(path110+".ib");
   var before110=new Mesh();
   tmp108[m.m]=new[]{before110};
   before110.SetVertexBufferParams(v110.Length/48,m.m.GetVertexAttributes());
   before110.SetVertexBufferData(v110,0,0,v110.Length);
   var idx110=new ushort[i110.Length/2];Buffer.BlockCopy(i110,0,idx110,0,i110.Length);
   before110.SetTriangles(idx110.Select(x=>(int)x).ToArray(),0);
   before110.bounds=m.m.bounds;
   var trial110=VeilMesh(before110,12,3);tmp108[m.m]=new[]{before110,trial110};
   using(var v1=Mesh.AcquireReadOnlyMeshData(trial110))
   using(var v2=Mesh.AcquireReadOnlyMeshData(m.m)){
      if(!v1[0].GetVertexData<byte>(0).ToArray().SequenceEqual(v2[0].GetVertexData<byte>(0).ToArray())||
       !m.m.triangles.SequenceEqual(trial110.triangles))throw new Exception("Probe differs from installed mesh "+m.m.name);
   }
   info108.Add(string.Join("\t",m.r.name,before110.vertexCount,before110.triangles.Length/3,trial110.triangles.Length/3,m.m.triangles.Length/3,m.b,m.r.isPartOfStaticBatch));
  }
 '''+s[b:]
s=s.replace('fog108.Length==0','fog108.Length!=6')
s=s.replace('mode108=="Short"?tmp108[m.m][0]:mode108=="Round"?tmp108[m.m][1]:m.m','mode108=="Short"?tmp108[m.m][1]:mode108=="Round"?m.m:tmp108[m.m][0]')
s=s.replace('  foreach(var site108 in new[]{"Right","ReverseHomes","Orchard","Arc","Bank","ReverseCrest","Water_Backwash"}){','''  views=views.Concat(new[]{new[]{"AirWall","-183","2.4","-76","-47","5","78","76"},new[]{"AirSill","-295","1.15","-224","-228","1.9","-138","78"}}).ToArray();
  foreach(var site108 in new[]{"AirSill","West","AirWall","Right","Pier"}){''')
s=s.replace('angle==0||mode108','angle==0||site108=="West"&&angle==-11||mode108')
s=s.replace('   Ready(site108);','   Apply108("Control");Ready(site108);')
s=s.replace('i/2+(i%2==0?k:modes108.Length-1-k)','(2+i/2)+(i%2!=0?k:modes108.Length-1-k)')
assert 'site108 in new[]{"AirSill"' in s and 'mode108=="Round"?m.m' in s
(o/'VeilSaved.cs.txt').write_text(s.replace('VeilCheck','VeilSaved'),encoding='utf8')

