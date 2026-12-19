from pathlib import Path
p=Path(__file__).parent
read=lambda n:(p/(n+'.cs.txt')).read_text(encoding='utf-8-sig')
for label in ['Trial','Install','Live']:
    text=read('ElmProfile').replace('label="Before"',f'label="{label}"')
    if label!='Live':
        text=text.replace('// BUILD',read('Spars')).replace('patches.Count!=7','patches.Count!=15')
    if label=='Install':
        text=text.replace('bool install=false','bool install=true')
    (p/'Output'/('Elm'+label+'.cs.txt')).write_text(text,encoding='utf8')
for label in ['Before','Trial','Live']:
    text=read('ElmProfile') if label=='Before' else read('Output/Elm'+label)
    (p/'Output'/('Views'+label+'.cs.txt')).write_text(text.replace('// RENDER',read('BankViews')),encoding='utf8')
