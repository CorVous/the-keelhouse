"""Check district identities without assuming the positions of the added profiles."""
def crossings(s):
 old='if(previewSky.skylineFilters.Length!=18)throw new Exception("Unexpected original slots");'
 assert s.count(old)==1
 s=s.replace(old,'''var skylineIds99=previewSky.skylineDistricts;
  int beforeBanks99=skylineIds99.Length;
  if(!skylineIds99.Where(x=>x!=11&&x!=324).SequenceEqual(new[]{9,237,238,239,295,314,316,317,318,319,320,325,450,451,497,499,500,504})||
     skylineIds99.Distinct().Count()!=beforeBanks99||beforeBanks99!=20)
     throw new Exception("Unexpected district list "+string.Join(" ",skylineIds99));''')
 return s.replace('nSky!=32','nSky!=beforeBanks99+14||previewSky.skylineDistricts.Skip(beforeBanks99).Any(x=>x!=242)').replace('j<18&&','j<beforeBanks99&&').replace('if(j>=18){','if(previewSky.skylineDistricts[j]==242){')

