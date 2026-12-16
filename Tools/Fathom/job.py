"""Print one Roslyn statement block for an idle, saved Unity session."""
from pathlib import Path
import sys

root = Path(__file__).parent
def statements(name):
    return (root/(name+'.cs.txt')).read_text(encoding='utf-8-sig')

def job(phase):
    assert phase in ('Fit','Make','Saved')
    camera = statements('Camera')
    opening = statements('Open')
    if phase == 'Saved':
        opening = opening.replace('var trial=', 'AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);\nvar trial=')
    if phase == 'Fit':
        opening += '{\n'+camera.replace('@phase@','Original')+'}\n'
    body = statements('Pool').replace('// ACTION','' if phase == 'Make' else camera)
    body = body.replace('@check@',str(phase=='Saved').lower()).replace('@save@',str(phase=='Make').lower())
    return opening+body.replace('@phase@',phase)+statements('Close')

if __name__ == '__main__':
    print(job(sys.argv[1]))
