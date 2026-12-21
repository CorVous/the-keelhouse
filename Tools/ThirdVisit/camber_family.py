from smelter import *
e=t/'Evidence/Camber'
for j in range(8):
 p=o/({2:'HeelData',3:'BowData'}.get(j,'PliesData'))/f'{j}.tsv'
 if p.exists():
  (e/f'Stations{j}.tsv').write_text(read(p),encoding='utf8')
 assert (e/f'Stations{j}.tsv').is_file()
current('CamberAfter' if 'after' in sys.argv else 'CamberFamily',read(t/'Costs/CamberFamily.cs.txt'))
