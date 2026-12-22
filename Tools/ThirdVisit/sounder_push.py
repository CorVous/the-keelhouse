from sounder_prepare import o,build,t
raw=(o/'RailAngle.cs.txt').read_text(encoding='utf-8-sig')
i=raw.index(' for(int pass7=')
j=raw.index('\n }\n }finally{scope?.Dispose();',i)
code=''' var check8=new List<string>();
 var uploads8=origBuffers.Values.Distinct().Where(m=>m.vertexCount>=65535).Select(m=>buffers[m]).ToArray();
 foreach(var m in uploads8){
   m.UploadMeshData(false);
   check8.Add(string.Join("\\t",m.name,m.vertexCount,m.vertexBufferCount,m.indexFormat));
 }
 System.IO.File.WriteAllLines(outdir+"Uploads.tsv",check8);
'''+raw[i:j]
build('SounderPush',code)
