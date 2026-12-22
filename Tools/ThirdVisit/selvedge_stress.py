from pathlib import Path
t=Path(__file__).resolve().parent
p=t/'Output'/'SelvedgeD.cs.txt'
lines=p.read_text().splitlines(True)
assert "Wrong count for Stress" in lines[510] and "finally" in lines[552]
s=''.join(lines[:350]+lines[473:512]+lines[552:])
assert 'NormalSweep' not in s and 'NormalStress' in s
(t/'Output'/'SelvedgeStress.cs.txt').write_text(s.replace('SelvedgeD','SelvedgeStress'))
