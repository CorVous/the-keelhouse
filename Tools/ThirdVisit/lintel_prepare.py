"""Repeat the same walk and measure new orbit views of all Exchange assemblies."""
from pathlib import Path
import sys,subprocess
t=Path(__file__).resolve().parent
o=t/'Output'
tag=sys.argv[1]
assert tag in ('LintelOld','LintelNew','LintelWalk','LintelEdges','LintelTest')
base='ArchWalk' if tag.endswith('Walk') else 'ArchEdges' if tag.endswith('Edges') else 'ArchNew'
subprocess.run([sys.executable,'-B',str(t/'spindle_prepare.py'),base],check=True)
s=(o/(base+'.cs.txt')).read_text(encoding='utf-8-sig').replace('Output/'+base,'Output/'+tag)
if base=='ArchNew':
 s=s.replace('var test9=new[]{2744,2745};','var test9=new[]{2363,2745};')
 s=s.replace('"Hearth Roof and frame ","Hearth Stall ","Hearth Workshop ","Hearth Living room ","Wash Lace ","Wash Molt ","Wash Needle causeway rails "','"Wash Lace ","Wash Molt ","Lace Dawn wing ","Lace Dusk wing "')
 s=s.replace('all9.Length!=74','all9.Length!=46')
 s=s.replace('1.2f,2f,3f,4f,6f,8f,12f','.36f,.6f,1.01f,1.6f,2.2f,4f,7f').replace(r'1.2\t2\t3\t4\t6\t8\t12',r'0.36\t0.6\t1.01\t1.6\t2.2\t4\t7')
 s=s.replace('9,-51,141,160,-134,56,97,129,189,233,289','9,-33,141,172,-116,78,118,103,161,233,289').replace('-1f,-6f,-3f,-4f,-5f,1f,-23f,-40f,-15f,-22f,-1f','-1f,1f,-3f,-1f,4f,-2f,-28f,-34f,-31f,-22f,-1f')
 s=s.replace('dir9==3||dir9==5||dir9==7||dir9==9','dir9==3||dir9==5||dir9==6||dir9==7||dir9==9')
 s=s.replace('((idx9==2751||idx9==2749||idx9==3205)&&(dir9==3||dir9==9))','(new[]{2363,2364,2745,2751}.Contains(idx9))')
 s=s.replace('    foreach(int idx9 in all9){','''    foreach(int idx9 in all9){''')
 if tag=='LintelOld':
  s=s.replace('var mesh9=r.GetComponent<MeshFilter>().sharedMesh;',r'''var mesh9=r.GetComponent<MeshFilter>().sharedMesh;
       if(new[]{2363,2364,2745,2751}.Contains(idx9)){
        using(var w=new System.IO.BinaryWriter(System.IO.File.Create(outdir+idx9+"-"+k+"-"+Array.IndexOf(lev9[k].renderers,r)+".raw"))){
          w.Write(mesh9.vertexCount);w.Write((int)mesh9.GetIndexCount(0));
          foreach(var v in mesh9.vertices){var pos=r.localToWorldMatrix.MultiplyPoint3x4(v);w.Write(pos.x);w.Write(pos.y);w.Write(pos.z);}
          foreach(var v in mesh9.triangles)w.Write(v);
        }
       }''')
 if tag=='LintelTest':
  s=s.replace('foreach(int idx9 in all9){','foreach(int idx9 in test9){')
  s=s.replace('if(lev9[k].screenRelativeTransitionHeight==0)continue;','if(dir9!=2 && dir9!=0)continue;if(lev9[k].screenRelativeTransitionHeight==0)continue;')
(o/(tag+'.cs.txt')).write_text(s,encoding='utf-8')

