"""Pilot the directed-edge partition with the same width sweep as pack_hull."""
from pack_hull import emit,ext,body
paired=r'''
            for (int j=0;j<vertices.Length;j++) {
                if(!byPosition.TryGetValue(vertices[j],out int id))byPosition.Add(vertices[j],id=j);
                ids[j]=id;
            }
            int triangles = indices.Length / 3;
            var parent = new int[triangles];
            var bad = new bool[triangles];
            for(int i=0;i<triangles;i++)parent[i]=i;
            int Root(int a)
            {
                while(a!=parent[a]){parent[a]=parent[parent[a]];a=parent[a];}
                return a;
            }
            // Pair only unambiguous opposing directed edges. Reject a full
            // component if even one edge is missing, collapsed or reused.
            var seen=new Dictionary<(int,int),int>();
            for(int i=0;i<indices.Length;i++){
                int j=i%3==2?i-2:i+1;
                int a=ids[indices[i]], b=ids[indices[j]];
                var key=a<b?(a,b):(b,a);
                if(a==b){bad[i/3]=true;continue;}
                if(!seen.TryGetValue(key,out int f)){seen.Add(key,i+1);continue;}
                int original=Math.Abs(f)-1;
                if(f<0||ids[indices[original]]!=b){
                    bad[original/3]=bad[i/3]=true;
                }else{
                    int r=Root(i/3),s=Root(original/3);
                    if(r!=s)parent[r]=s;
                }
                seen[key]=-Math.Abs(f);
            }
            foreach(int f in seen.Values)if(f>0)bad[(f-1)/3]=true;
            for(int i=0;i<triangles;i++)if(bad[i])bad[Root(i)]=true;
            var first=new int[triangles];
            var next=new int[triangles];
            var count=new int[triangles];
            for(int j=0;j<indices.Length;j+=3){
                int k=Root(j/3);
                next[j/3]=first[k];first[k]=j+1;
                if(++count[k]>96)bad[k]=true;
            }
            var sign=new int[triangles];
'''
ext=ext[:ext.index('            var parent =')]+paired+ext[ext.index('            int solid ='):].replace('Root(ids[indices[j]])','Root(j/3)')
body=body.replace(' var modes81=',r''' System.IO.File.WriteAllLines(outdir+"Inputs.tsv",opaque81.Select(r=>string.Join("\t",r.GetComponent<MeshFilter>().sharedMesh.name,r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0))));
 var modes81=''')
body=body.replace('  Material Variant81','  if(variants84.Count<10)throw new Exception("pairing yielded too few meshes");\n  Material Variant81')
if __name__=='__main__': emit('PairHull',ext,body)
