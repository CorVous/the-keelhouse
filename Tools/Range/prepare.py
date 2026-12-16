"""Assemble an editor check without adding runtime scripts or triggering recompilation."""
from pathlib import Path
import sys
here=Path(__file__).resolve().parent
def read(name):
    return (here/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
def make(mode):
    if mode in ['Before','After']:
        return read('Measure').replace('@PHASE@',mode)
    if mode in ['Trial','Install']:
        return read('Models').replace('// STAGE',read(mode))
    if mode in ['Models','Check']:
        return read(mode)
    raise ValueError(mode)
if __name__=='__main__':
    (here.parents[1]/'Concepts/Keelhouse/Ripple/Film.cs.txt').write_text(make(sys.argv[1]),encoding='utf-8')
