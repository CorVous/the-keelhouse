from pathlib import Path
t=Path('Tools/ThirdVisit/Costs')
def read(name):return (t/(name+'.cs.txt')).read_text(encoding='utf-8-sig')
s=read('Materials').replace('new[]{"Works","Keelhouse","KeelPools","KeelRunoff","KeelSea"}','new[]{"KeelPools","KeelRunoff"}')
s+=read('LensProbe')
s+=read('Compare').replace('SHORT_ORDER','new[]{"Backwash","Pier","ReverseCrest"}').replace('N_FRAMES','48').replace('SaveFrame(key+item);','SaveFrame(key+item);System.IO.File.WriteAllBytes(outdir+key+item+".rgb",pic.GetRawTextureData());')
(t/'LensCost.cs.txt').write_text(s,encoding='utf-8')
