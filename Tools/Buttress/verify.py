from loom import *
def audit(tag):
 feet=table(tag+'Depth')
 links=table(tag+'Links')
 trees=table(tag+'Lanes')
 assert len(feet)==405 and min(float(t[-1])for t in feet)>.35
 assert len(links)==617 and all(t[-1]=='ok'for t in links)
 assert len(trees)==84 and all(' via ' in t[-1] for t in trees)
 dive=table(tag+'Dive') if (D/(tag+'Dive.tsv')).exists() else (D/(tag+'Dive.txt')).read_text().splitlines()
 assert len(dive)>8
 assert len(table(tag))==120 and all(not t[-1] for t in table(tag))
 assert (D/(tag+'.bin')).read_bytes()==Path('Tools/Resonance/Output/Saved.bin').read_bytes()
 print('feet',len(feet),'minimum depth',min(float(t[-1])for t in feet),'links',len(links),'trees',len(trees),'dive moves',len(dive)-1,'unchanged walks',len(table(tag)))
if __name__=='__main__':audit(sys.argv[1])
