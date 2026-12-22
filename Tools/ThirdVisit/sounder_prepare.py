"""Use the complete Shoal course setup for local, reversible attribution tests."""
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
raw=(o/'ShoalD.cs.txt').read_text(encoding='utf-8-sig')
a=raw.index(' var names=',raw.index(' views=views.Concat('))
b=raw.index(' }finally{scope?.Dispose();',a)
def build(name,code):
 s=(raw[:a]+code+'\n }\n'+raw[b:]).replace('Tools/Visit/Output/bench/Output/ShoalD','Tools/ThirdVisit/Output/'+name)
 (o/(name+'.cs.txt')).write_text(s,encoding='utf8')
if __name__=='__main__':
 build('Sounder',(t/'Sounder.cs.txt').read_text(encoding='utf-8-sig'))
