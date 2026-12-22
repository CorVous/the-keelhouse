from smelter import *
import sys
tag=sys.argv[1] if len(sys.argv)>1 else 'Camber'
assert tag in ['Camber','CamberPilot','CamberCheck','CamberFamily']
roster=read(o/'HeelFresh/Mesh.tsv').splitlines()
ids=[1,5,6,7,12,13]
e=t/'Evidence/Camber'
if tag=='Camber':
 (e/'Roster.tsv').write_text('\n'.join(roster[i] for i in ids)+'\n',encoding='utf8')
 (e/'Deck.tsv').write_text(read(o/'HeelData/2.tsv'),encoding='utf8')
body=read(t/'Costs/Camber.cs.txt')
if tag!='Camber':body+=read(t/'Costs/CamberProbe.cs.txt').replace('$TEST',tag)
current(tag,body)

