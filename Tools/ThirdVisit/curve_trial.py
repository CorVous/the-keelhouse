from caliper import *
base=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
base=' var log124=new List<string>{"site\\tid\\tname\\tshader\\tvertices\\tlocked\\tfaces\\tFine\\tSoft\\tHalf\\tOne\\tTwo"};\n'+base
bodies=read(t/'Costs/Caliper.cs.txt')
bodies=bodies[bodies.index('  var focal122='):bodies.index('    if(!m.isReadable')]
wrapper=r'''
  string[] modes123={"Control","Copy","Fine","Soft","Half","One","Two","Repeat"};
  var slots123=new List<(MeshRenderer r,MeshFilter f,Mesh m,Mesh trial,int[][] ix)>();
  try{
'''
end=read(t/'Costs/CaliperLimits.cs.txt')
end=end[end.index('    var copy='):].replace('slots123.Count<100','slots123.Count<10').replace('||j==5','||j==5||j==6').replace('   void Change123','   System.IO.File.WriteAllLines(outdir+"Detail.tsv",log124);\n   void Change123')
emit('CurveTrial',base+wrapper+bodies+read(t/'Costs/CurveTrial.cs.txt')+end)
