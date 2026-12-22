"""Use the current full course and an isolated desktop preview, never the live player."""
from bridge_tiers import T,O,generate,read
from quay_verify import extend
def prepare(name):
 generate(name,read(T/(name+'.cs.txt')))
 p=O/(name+'.cs.txt')
 data=extend(read(p))
 assert len(data)<50000
 p.write_text(data,encoding='utf8')
if __name__=='__main__':prepare('ApertureCost')
