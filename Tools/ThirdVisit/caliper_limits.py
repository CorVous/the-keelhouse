from caliper import *
base=common.replace('new[]{"Pier"}','new[]{"Pier","Bank"}')
bodies=read(t/'Costs/Caliper.cs.txt')
bodies=bodies[bodies.index('  var focal122='):bodies.index('    int small=0')].replace('if(!m.isReadable','if(r.isPartOfStaticBatch||r.additionalVertexStreams||!m.isReadable')
wrapper=r'''
  string[] modes123={"Control","Copy","One","Two","Four","Eight","Slim","Repeat"};
  var slots123=new List<(MeshRenderer r,MeshFilter f,Mesh m,Mesh trial,int[][] ix)>();
  try{
'''
s=base+wrapper+bodies+read(t/'Costs/CaliperLimits.cs.txt')
emit('CaliperLimits',s)
