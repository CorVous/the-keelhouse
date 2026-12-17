"""Derive a forward-only specialization from the installed desktop Mochie 2.0.2."""
from pathlib import Path
import re,hashlib
pkg=Path('Packages/com.mochie.shaders')
path=pkg/'Water Shader/Water.shader'
src=path.read_text(encoding='utf-8-sig')
license=(pkg/'LICENSE.md').read_text(encoding='utf-8-sig')
assert 'Copyright (c) 2020 MochiesCode' in license
def tag(name):
 return src.rindex('        Pass {',0,src.index('Name "'+name+'"'))
def build():
 hdr='/*\n'+license.strip()+'\n*/\n'
 hdr+='// Keelhouse level pools only. Common refraction behind the pool surfaces.\n// Retain desktop forward lighting and depth. No underwater or caustic passes.\n'
 # Keep all authored properties, depth prepass, forward lighting, shadow and bake support.
 text=src[:tag('WATERLINE CLEAR')]+src[tag('DEPTH PREPASS'):tag('UNDERWATER')]
 text+=src[src.index('        Pass {',src.index('Name "UNDERWATER"')):src.index('        // After the surface')]
 text+=src[tag('FORWARD ADD'):tag('UNDERWATER ADD')]+src[tag('SHADOW CASTER'):]
 assert text.count('GrabPass {')==1 and text.count('WaterFrag.cginc')==3
 text=text.replace('Shader "Mochie/Water"', 'Shader "Mochie/Water (Keelhouse pools)"')
 text=text.replace('Tags {"LightMode"="GrabPass"}','Tags {"LightMode"="GrabPass"}\n            "_NightjarPoolScene"')
 text=text.replace('            #include "WaterDefines.cginc"', '            #define _GrabTexture _NightjarPoolScene\n            #define _GrabTexture_TexelSize _NightjarPoolScene_TexelSize\n            #include "WaterDefines.cginc"')
 text=text.replace('#include "Water','#include "Packages/com.mochie.shaders/Water Shader/Water')
 return hdr+'\n'.join(l.rstrip() for l in text.splitlines())+'\n'
if __name__=='__main__':
 out=Path('Assets/Nightjar/KeelPools.shader')
 code=build()
 assert not out.exists() or out.read_text(encoding='utf8')==code
 out.write_text(code,encoding='utf8',newline='\n')
 print(len(code))
