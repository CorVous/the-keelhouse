from pathlib import Path
import re
out=Path("Tools/Daywatch/Output")
rs=[r.split('\t') for r in (out/'Shaders.tsv').read_text().splitlines()]
own={s[9:]:Path(p)for n,k,s,p,m in rs if s.startswith('Nightjar/')}

import sys,subprocess
ref='7db23138'
manifest=[]
def compile_source(name,s):
 include='#include "UnityCG.cginc"'
 assert include in s
 s=s.replace(include,include+'\n #include "Assets/Nightjar/Daywatch.cginc"')
 s=re.sub(r'(\b(?:float|half)3\s+(?:L|l|lightDir|sun|light|beam|k)\s*=\s*)(normalize\(\s*(?:float|half)3\(\s*[-.\d]+\s*,\s*[-.\d]+\s*,\s*[-.\d]+\s*\)\))',r'\1YardBeam(\2)',s)
 # After the local occlusion/texture calculations, apply a linear sky response.
 s=re.sub(r'(?m)^([ \t]*)(#if.*?UNITY_COLORSPACE_GAMMA\s+(\w+)\s*=\s*LinearToGammaSpace)',r'\1\3=YardLit(\3);\n\1\2',s)
 if name=='Station enamel':s=s.replace('return c;', 'c.rgb=YardLit(c.rgb);\n    return c;')
 if name=='Reed and wire':s=s.replace('return half4(finish,1);','return half4(YardLit(finish),1);')
 if name=='Inspection glass':s=s.replace('return half4(.21+.16*glint,.54,.52,','return half4(YardLit(float3(.21+.16*glint,.54,.52)),')
 if name=='Sheltered mist':
  s=s.replace('return float4(_Tint.rgb*(.96+.11*f)+float3(.14,.111,.061)*glint,','return float4(YardLit(_Tint.rgb*(.96+.11*f)+float3(.14,.111,.061)*glint),')
 if name in ['Condensation','Falling into a bowl']:
  s=s.replace('return half4(.56,.78,.87,i.fade);','return half4(YardLit(float3(.56,.78,.87)),i.fade);')
 # Keep additive point-light and local emission terms independent.
 s=re.sub(r'(\w+\s*\+=\s*)([^;\n]+LightVolumeAdditiveSH_L0[^;\n]+);',r'\1YardLocal(\2);',s)
 s=s.replace('float3 add=LightVolumeAdditiveSH_L0(p,n*.025,n,2);','float3 add=YardLocal(LightVolumeAdditiveSH_L0(p,n*.025,n,2));')
 s=re.sub(r'(\b(?:c|col|tint|rgb)\s*=\s*)((?:f|i)\.(?:c|color)\.rgb\s*\*\s*[3-9][\d.]*);',r'\1YardLocal(\2);',s)
 s=re.sub(r'(\b(?:rgb|c)\+=)((?:color\*float3\(2\.1|base\*float3\(2\.57|lamp\*float3\(1\.64|c\*warm\*float3\(2\.9|float3\(3\.3,1\.54)[^;\n]+);',r'\1YardLocal(\2);',s)
 s=s.replace('light+=glow*float3(1.15,.52,.21);','light+=YardLocal(glow*float3(1.15,.52,.21));')
 if name in ('White Forest','Bank nacre'):
  s=s.replace('lining*glow*.29','lining*glow*.29*lerp(1.,float3(2.4,1.98,1.31),_Udon_KeelWatch.y)')
 if name=='First Soil':
  s=s.replace('    rgb=lerp(rgb,float3(.23,.39,.48)',"    // A colony follows wet stone and the pale feeding rims in the Gills.\n    // Reuse the artist's vertex pigments and the salt texture at both LODs.\n    float cold = _Udon_KeelWatch.y * smoothstep(1410,1520,p.z) * (1-smoothstep(2570,2650,p.z));\n    float mineral = smoothstep(.092,.25,i.col.g) * saturate(n.y * 1.6) * (1-step(.1,abs(k-2)));\n    float lips = smoothstep(.39,.61,i.col.g) * (1-step(.1,abs(k-4)));\n    float fleck = smoothstep(.13,.56,wear);\n    float3 spoor = mineral*float3(.014,.042,.046)*(.52+.85*fleck);\n    spoor += lips*lerp(float3(.042,.23,.29),float3(.29,.13,.036),smoothstep(.61,.84,i.col.r))*(.56+fleck);\n    rgb+=YardLocal(spoor*cold*(1-smoothstep(60,358,d)));\n"+'    rgb=lerp(rgb,float3(.23,.39,.48)')
 if name=='First Voice':s=s.replace('return half4(lum,lum,lum,1);','return half4(YardLit(lum.xxx),1);')
 if name=='Cast silk':
  s=s.replace('c=YardLit(c);','c=lerp(YardLit(c),c,.72);')
 assert 'YardLit('in s,name
 return s
for name,path in own.items():
 file=path.as_posix()
 base=subprocess.check_output(['git','show',ref+':'+file])
 old=base.decode()
 s=compile_source(name,old)
 target=out/'Prepared'/path
 target.parent.mkdir(parents=True,exist_ok=True)
 target.write_bytes(s.encode())
 manifest.append(file)
 current=path.read_bytes().replace(b'\r\n',b'\n')
 assert current in [v.replace(b'\r\n',b'\n') for v in [base,s.encode()]],name
print('Staged in Output',len(manifest))
(out/'Sources.txt').write_text('\n'.join(manifest))
if '--apply' in sys.argv:
 for f in manifest:
  Path(f).write_bytes((out/'Prepared'/f).read_bytes())
