"""Lettersea — tide-house syllabary. Distances are in cap heights."""
from pathlib import Path
import math
ROOT=Path(__file__).resolve().parent
# An open shell or rib for the onset, one floating tide mark above for the vowel.
rib=dict(
 m='06 03 40 83 86/40 45',
 k='04 46 83 40 43/04 01',
 l='06 23 63 86/43 40 70',
 p='06 43 86 83 40 03',
 s='03 46 83/46 40 11',
 t='06 02 40 62 24/62 86',
 n='06 43 86/43 20/43 60',
 r='06 03 40 83 46 24',
 h='02 46 82/24 40 64',
 v='06 20 43 60 86/43 46',
 w='06 03 42 83 86/42 20',
 y='03 46 83 80/46 40 11',
 b='04 40 84 46 04/40 44',
 d='06 23 63 86 80 51',
 f='06 40 86/23 63/46 44',
 g='06 40 83 46 24/40 70',
)
mark=dict(a='28 68',e='18 48 69',i='39 58',o='18 39 68',u='29 48 69')
def paths(line):
 for path in line.split('/'):
  pairs=[tuple(map(int,p)) for p in path.split()]
  for a,b in zip(pairs,pairs[1:]):yield (*a,*b)
def strokes(word):
 assert len(word)%2==0,word
 result=[]
 for i,(c,v) in enumerate(zip(word[::2],word[1::2])):
  x=(i-.5*(len(word)//2-1))*1.17
  for a,b,d,e in paths(rib[c]+'/'+mark[v]):
   result.append((x+(a-4)/9,b/9-.5,x+(d-4)/9,e/9-.5))
 return result

# Syllables combine modifier first, terminal class last. Direction particles prefix the target.
terms={
 'line':'ri','next':'ti','to':'na','gale':'vaha','sound':'lomu','salt':'saka',
 'crossing':'rima','ring':'kele','stop':'ka','crown':'soro','the':'','up':'ha',
 'comb':'piki','lockwater':'domu','clay':'nobi','reef':'laki','bellows':'bofa',
 'loom':'weku','ridge':'taro','voice':'luyo','intake':'sumi','house':'ku',
 'draft':'vilo','high':'haya','turn':'kiro','pools':'moru','bell':'kelo','down':'du',
 'lemon':'yuli','end':'po','alight':'poda','lee':'nelo','lantern':'seyo',
 'pans':'bami','slings':'funi','north':'heki','ride':'nara','cape':'tavu',
 'lark':'wilo','quay':'ka','room':'kuma','port':'doka','gallery':'riku',
 'tern':'yalo','ray':'panu','loft':'haku','ropewalk':'furika','skate':'pato','gull':'hilo',
 'east':'yaki','lock':'do','lung':'bomu','rain':'yamu','walk':'ra','bone':'nasi',
 'breaker':'repu','coral':'laku','hammers':'buko','witness':'yema','flight':'haro',
 'long':'fela','fish':'nu','for':'ne','reed':'pilo','beds':'guma','sail':'vaku','hospital':'meku',
 'sounding':'luti','watch':'yera','sun':'ya','archive':'teku','undermarket':'duno',
 'yard':'maka','balance':'tami','menders':'mero','tow':'suri','gate':'da',
 'cod':'nanu','fin':'pinu','trim':'me','sight':'yeto','wind':'va','harp':'lufi',
 'freight':'gobi','west':'nuki','heel':'bado','upper':'ha','nursery':'neku',
 'seed':'nepi','case':'poku','sails':'vaku','sea':'mu','lay':'bu','post':'tuki',
 'spindle':'wepi','cup':'biku','organ':'lubo','head':'so','reach':'muli',
 'slip':'rika','core':'mitu','cope':'katu','middle':'mi','pier':'tika',
 'daylight':'yase','rim':'taso','rake':'pimu','first':'ta','return':'rota','roof':'soku',
 'mudlark':'nowilo','rook':'kalo','petrel':'vulo','cormorant':'dumilo','low':'duna',
 'water':'mu','wash':'muna','towels':'fibe','grease':'nimo','springs':'muta',
 'last':'po','pot':'boku','bath':'muku','eye':'ye','moth':'sifo','rent':'goni','baths':'muku',
 'blue':'lune','hot':'gaya','tea':'biyo','three':'tu','five':'si','four':'fo','seven':'gu',
 'base':'dubo','inside':'miku','harbour':'doka','landing':'ka','open':'ve',
 'rainbow':'yasevi','out':'pa','all':'bi','home':'naku','dry':'nima','market':'no',
 'half':'mi','six':'su','one':'wo','two':'di','eight':'ba','nine':'ko','ten':'mo',
 'tap':'supo','header':'sumiso','desk':'tuma','m':'ma',
}
def translate(sign,height):
 if sign=='RING' and abs(height-.139)<.002:return '@'
 if sign in ['TO STOP','TO RIDE']:return 'veda'
 return ' '.join(terms[w] for w in sign.lower().split() if w!='the')
def apply(d,small=False):
 """Retarget visual meshes only, preserving all gameplay and collider bindings."""
 import re
 table={(g.encode(),k.encode()):ng.encode() for g,ng,k,*_ in (row.split('\t') for row in (ROOT/'Bindings.tsv').read_text(encoding='utf8').splitlines())}
 edits=0
 for key,b in d.items():
  if b'MeshFilter:' not in b:continue
  match=re.search(rb'm_Mesh: \{fileID: (-?\d+), guid: ([0-9a-f]{32}),',b)
  if match and (match[2],match[1]) in table:
   d[key]=b[:match.start(1)]+b'4300000, guid: '+table[match[2],match[1]]+b[match.end(2):]
   edits+=1
 return edits
terms.update(spring='muta',arcade='dari',arm='feki',smith='tuko',upper='ha',wood='reki',lower='du',old='bena',light='se',door='da',board='dari',gatehouse='daku')
terms.update(white='seni',forest='rekima',russet='runi',fork='faro',records='tepi',finch='filo',wren='milo',curlew='kulo',sandpiper='salo',yarn='wefi',store='goku')
terms.update(knot='fudo',walking='rala',root='rebu')
