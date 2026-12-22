"""From the Nightjar project directory, run python -B Tools/WakeFilm/cut.py."""
from pathlib import Path
import os,subprocess as sp,sys,json
base=Path(__file__).resolve().parent
master=base.parents[1]/'Walkthrough'
master.mkdir(exist_ok=True)
os.chdir(base/'Output')
def stamp(sec):
 n=round(sec*100)
 return '%d:%02d:%02d.%02d'%(n//360000,n//6000%60,n//100%60,n%100)
def titles():
 s="""[Script Info]
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080
ScaledBorderAndShadow: yes
YCbCr Matrix: TV.709
WrapStyle: 2
[V4+ Styles]
Format: Name,Fontname,Fontsize,PrimaryColour,SecondaryColour,OutlineColour,BackColour,Bold,Italic,Underline,StrikeOut,ScaleX,ScaleY,Spacing,Angle,BorderStyle,Outline,Shadow,Alignment,MarginL,MarginR,MarginV,Encoding
Style: Voice,Georgia,51,&H00F0F9FF,&H00FFFFFF,&H800C100E,&H90151A0F,0,-1,0,0,100,100,0,0,1,1.8,2.5,5,20,20,40,1
Style: Place,Segoe UI Semibold,30,&H00D9EDFF,&H00FFFFFF,&H990B120B,&H77150A06,0,0,0,0,100,100,5,0,1,1,2,4,18,18,30,1
Style: Name,Baskerville Old Face,119,&H00E1F5FF,&H00FFFFFF,&H990B120B,&H77150A06,0,0,0,0,100,100,12,0,1,0,2,5,20,20,10,1
Style: Note,Segoe UI,33,&H00DDEFFF,&H00FFFFFF,&H990B120B,&H77150A06,0,0,0,0,100,100,3.5,0,1,0,2,5,20,20,10,1
[Events]
Format: Layer,Start,End,Style,Name,MarginL,MarginR,MarginV,Effect,Text
"""
 def put(a,b,t,style="Voice",x=960,y=948,fade=510,extra=""):
  nonlocal s
  if style in ('Voice','Place'):
   s+=f"Dialogue: 0,{stamp(a)},{stamp(b)},{style},,0,0,0,,{{\\pos({x},{y+2})\\fad({fade},{fade})\\blur16\\bord10\\shad0\\1c&H100A06&\\3c&H100A06&\\alpha&H65&}}{t}\n"
  s+=f"Dialogue: 1,{stamp(a)},{stamp(b)},{style},,0,0,0,,{{\\pos({x},{y})\\fad({fade},{fade})\\blur0.65{extra}}}{t}\n"
 for a,b,t in [
 (2.1,6.43,"I thought it was a harbour at first."),
 (16.1,21.6,"Four notes followed me through the market."),
 (31.05,33.55,"The school was empty."),
 (33.95,38.18,"The organ was still playing."),
 (46.0,51.5,"I took the first car out of Lockwater."),
 (60.9,66.0,"The trees knew the next verse."),
 (78.5,82.7,"So did the rain."),
 (97.8,104.15,"Here they play it on cups of river clay."),
 (114.65,120.2,"I tried humming the first four notes."),
 (121.25,126.8,"Something sang the next four.")]:
  put(a,b,t)
 for a,b,t in [(9.1,14.1,"Lockwater"),(56.95,60.48,"White Forest"),(74,77.98,"Rain Comb"),(92.57,96.2,"First Soil"),(109.95,113.85,"Listening Pool")]:
  put(a,b,t.upper(),"Place",102,109,405)
 put(136.5,143.75,"THE KEELHOUSE","Name",960,499,1060)
 put(137.65,143.5,"A VRChat world built with GPT-6.3 Astra","Note",960,634,970)
 # A brass compass in the rule between title and byline.
 put(137,143.6,r"m 0 0 l 210 0 227 -3 234 -12 241 -3 258 0 468 0 468 2 258 2 241 5 234 14 227 5 210 2 0 2","Name",960,585,960,r"\p1\bord0\shad0\1c&H8BD8F1&")
 Path("Titles.ass").write_text(s,encoding='utf-8-sig')
titles()
if __name__=="__main__":
 shots=[json.loads(s) for s in Path('edit.jsonl').read_text().splitlines()]
 assert sum(t["frames"] for t in shots)==144*24
 # Precise frame ordering, with each JPEG kept as captured until final encoding.
 files=[Path(t["name"])/f'{i:04}.jpg' for t in shots for i in range(t["frames"])]
 grade="scale=1920:1080:in_range=full:out_range=limited:in_color_matrix=bt601:out_color_matrix=bt709:flags=lanczos,format=yuv420p,eq=contrast=1.035:saturation=1.045:brightness=0.007,vignette=angle=PI/8.2:eval=init,fade=in:st=0:d=1.25,fade=out:st=134.4:d=3.0,ass=Titles.ass"
 if 'check' in sys.argv:
  for t in shots:
   if not (Path(t["name"])/f'{t["frames"]-1:04}.jpg').is_file():print('Missing',t['name'])
  sys.exit()
 if 'sample' in sys.argv:
  for s in map(float,sys.argv[2:]):
   sp.run(['ffmpeg','-v','error','-y','-i',str(files[round(s*24)]),'-vf',f'settb=1/24,setpts=PTS+{round(s*24)},'+grade+',scale=960:-2',f'sample{s}.jpg'],check=True)
  sys.exit()
 assert all(f.is_file() and f.stat().st_size>14000 for f in files)
 name='The Keelhouse'
 cmd=['ffmpeg','-y','-hide_banner','-loglevel','warning','-stats_period','5','-progress','encode.txt','-filter_threads','4','-f','image2pipe','-framerate','24','-c:v','mjpeg','-i','pipe:0','-i','Wake.wav','-vf',grade,'-c:v','libx264','-preset','fast','-crf','16','-threads','6','-pix_fmt','yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-movflags','+faststart','-metadata','title=The Keelhouse','-c:a','aac','-b:a','256k','-ar','48000','edit.mp4']
 with open("encode.log","w") as log:
  with sp.Popen(cmd,stdin=sp.PIPE,stderr=log) as proc:
   for f in files:proc.stdin.write(f.read_bytes())
   proc.stdin.close()
   assert proc.wait()==0
 import shutil
 shutil.copyfile("edit.mp4",master/(name+".mp4"))
