from caliper import *
base=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
base=' var log125=new List<string>{"site\\tid\\tname\\tshader\\tvertices\\tstride\\tfaces\\tused\\tExact\\tNormal\\tPoint"};\n'+base
bodies=read(t/'Costs/Caliper.cs.txt')
bodies=bodies[bodies.index('  for(int id='):bodies.index('    if(!m.isReadable')]
wrapper=r'''
  string[] modes123={"Control","Copy","Exact","Normal","Point","Repeat"};
  var slots123=new List<(MeshRenderer r,MeshFilter f,Mesh m,Mesh trial,int[][] ix)>();
  try{
'''
end=read(t/'Costs/CaliperLimits.cs.txt')
end=end[end.index('    var copy='):].replace('slots123.Count<100','slots123.Count<10').replace('j==4||j==5','j==2||j==3||j==4').replace('   void Change123','   System.IO.File.WriteAllLines(outdir+"Detail.tsv",log125);\n   void Change123')
end=end[:end.index('   for(int j=0;j<modes123.Length;j++){')]+end[end.index('   foreach(float angle105'):]
end=end.replace('pass<6','pass<8').replace('pass/2*3','pass/2*5')
emit('SeamCost',base+wrapper+bodies+read(t/'Costs/SeamCost.cs.txt')+end)
