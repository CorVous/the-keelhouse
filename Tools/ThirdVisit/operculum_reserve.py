from caliper import *
body=read(t/'Costs/Operculum.cs.txt')
body=body[:body.index(' try{\n  foreach(string name127')]+read(t/'Costs/OperculumReserve.cs.txt')+'\n'+body[body.index(' if(group127.size!=initial127'):]
name='OperculumReserve'
emit(name,body)
path=o/(name+'.cs.txt')
s=read(path).replace('1920,1080','960,540')
path.write_text(s,encoding='utf8')
