from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def read(f):return f.read_text(encoding='utf-8-sig')
base=read(o/'AbutmentD.cs.txt')
head=base[:base.index(' {\n  results.Clear();')]
turn=read(t/'Costs'/'Turn.cs.txt')
tail=base[base.index(' }finally{scope?.Dispose()'):]
(o/'Ripple.cs.txt').write_text((head+turn+read(t/'Ripple.cs.txt')+'\n'+tail).replace('Tools/Visit/Output/bench/Output/AbutmentD','Tools/ThirdVisit/Output/Ripple'),encoding='utf-8')
