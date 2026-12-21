"""Compile the Teku trial against the same preview as SpanReachWalk."""
from bridge_tiers import T,O,generate,read
def extend(text):
 a='skylineIds99.Where(x=>x!=11&&x!=324)'
 b='beforeBanks99!=20'
 assert text.count(a)==1 and text.count(b)==1
 return text.replace(a,'skylineIds99.Where(x=>x!=11&&x!=12&&x!=324)').replace(b,'beforeBanks99!=21')
def build(tag,src):
 generate(tag,read(T/(src+'.cs.txt')))
 f=O/(tag+'.cs.txt')
 s=extend(read(f))
 key='  scope=(IDisposable)aspect.'
 assert s.count(key)==1
 pre='''  var rowQ=gs.Single(g=>g.name=="Long view 493");
  var oldQ=rowQ.GetLODs().SelectMany(t=>t.renderers).Append(distant[12]).ToDictionary(r=>r,r=>r.GetComponent<MeshFilter>().sharedMesh);
  var collisionQ=scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<MeshCollider>(true)).ToDictionary(c=>c,c=>c.sharedMesh);
'''
 s=s.replace(key,pre+key)
 key='  System.IO.File.WriteAllLines(outdir+"SkylineViews.tsv"'
 end='''  if(collisionQ.Any(k=>k.Key.sharedMesh!=k.Value))throw new Exception("Gameplay mismatch");
  System.IO.File.WriteAllText(outdir+"Colliders.txt",collisionQ.Count.ToString());
'''
 s=s.replace(key,end+key)
 assert len(s)<50000
 f.write_text(s,encoding='utf8')
if __name__=='__main__':
 build('QuayFitted','QuayLens')
 if (T/'QuayCompare.cs.txt').is_file():build('QuayCompare','QuayCompare')
