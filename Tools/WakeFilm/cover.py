from cut import *
s=Path("Titles.ass").read_text(encoding='utf-8-sig').split("Dialogue:")[0]
def line(style,y,tags,text):
 global s
 s+=f"Dialogue: 1,0:00:00.00,0:00:03.00,{style},,0,0,0,,{{\\pos(495,{y})\\blur0.5{tags}}}{text}\n"
line("Name",376,r"\fs77\fsp21\shad0","THE")
line("Name",512,r"\fs148\fsp4\shad0","KEELHOUSE")
line("Name",619,r"\p1\bord0\shad0\1c&H86C6F1&","m 0 0 l 210 0 227 -4 234 -16 241 -4 258 0 468 0 468 2 258 2 241 6 234 18 227 6 210 2 0 2")
line("Place",705,r"\an5\fs34\fsp7\shad0\bord0","A WORLD IN VRCHAT")
Path('Cover.ass').write_text(s,encoding='utf-8-sig')
def cover(src,dest,size):
 graph="[0:v]scale=1920:1080,format=yuv444p,eq=contrast=1.04:saturation=1.08[back];color=c=0x06161C:s=1920x1080,format=yuva444p,geq=lum=lum(X\\,Y):cb=cb(X\\,Y):cr=cr(X\\,Y):a='227*(1-clip((X/W-0.08)/0.54,0,1)^2)*(1-0.16*abs(Y/H-0.5))'[shade];[back][shade]overlay=format=yuv444:shortest=1,ass=Cover.ass,scale="+str(size)+":-2[v]"
 sp.run(['ffmpeg','-y','-v','error','-i',str(src),'-filter_complex',graph,'-map','[v]','-q:v','2','-update','1','-frames:v','1',str(dest)],check=True)
if len(sys.argv)>1: cover(sys.argv[1],master/'The Keelhouse - cover.jpg',1920)
else: cover("c10Trolley/0062.jpg","testcover.jpg",960)
