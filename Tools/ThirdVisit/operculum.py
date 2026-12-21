from caliper import *
body=read(t/'Costs/Operculum.cs.txt')
name='Operculum'
emit(name,body)
path=o/(name+'.cs.txt')
s=read(path)
s=s.replace('RenderTexture.GetTemporary(1920,1080','RenderTexture.GetTemporary(960,540').replace('new Texture2D(1920,1080','new Texture2D(960,540')
path.write_text(s,encoding='utf8')
