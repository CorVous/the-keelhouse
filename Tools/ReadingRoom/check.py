from pathlib import Path
import math,struct,re,sys
root=Path('Concepts/Keelhouse/Lettersea')
sys.path.insert(0,str(root))
import lettersea
src=Path('Tools/ReadingRoom/FitReader.cs.txt').read_text(encoding='utf-8-sig')
words=re.search(r'readWords=\{([^}]+)',src)[1].replace('"','').split(',')
dic=dict(re.findall(r"\{'([a-z])',\"([^\"]+)\"\}",src))
for k,v in dic.items():assert (lettersea.rib|lettersea.mark)[k]==v
assert set(''.join(words).replace(' ',''))<=dic.keys()
lex={row.split('\t')[1]:row.split('\t')[2] for row in (root/'Signs.tsv').read_text(encoding='utf-8-sig').splitlines()}
assert words==[lex['RING FOR NEXT'],lex['TO RIDE'],lex['LANTERN'],lex['HOT TEA'].split()[-1],lex['SPINDLE'],lex['SEED CASE']]
market=Path('Tools/Emblems/Trades.tsv').read_text(encoding='utf-8-sig')
for j in range(2,6):
 w=words[j].split()[0]
 pict,foil=next(r.split('\t')[2:] for r in market.splitlines() if r.split('\t')[1]==w)
 assert '"'+pict+'"' in src and '"'+foil+'"' in src
print('Lettersea',words,len(dic),'paths verified')
data=Path('Assets/Nightjar/Keelhouse/Spool/Ridge Stone drawers.asset').read_text()
def stream(tag):return bytes.fromhex(re.search(tag+r': (\w+)',data)[1])
v=list(struct.iter_unpack('<fff16x',stream('_typelessdata')))
caps=[]
for ids in struct.iter_unpack('<HHH',stream('m_IndexBuffer')):
 a,b,c=[v[i] for i in ids]
 if all(abs(p[1]-799.69)<.002 for p in (a,b,c)):caps.append((a,b,c))
for x in [488.25,488.44,487.93]:
 for z in [2339.567+dx for dx in (-1.14,-.98,.98,1.14)]:
  def tri(a,b,c):
   def side(p,q):return (q[2]-p[2])*(x-p[0])-(q[0]-p[0])*(z-p[2])
   return min(side(a,b),side(b,c),side(c,a))>=-.0001
  assert any(tri(*t) for t in caps),(x,z)
print('All twelve support samples pass')
for word in words:
 cap=.161 if len(word)>5 else .263
 width=cap*(len(word.replace(' ',''))*.585+.37*word.count(' '))
 assert width<.94
print('Six inscription widths fit')
