# Eye positions from the simulated 1.75 m, 90 Hz run. Look targets are composed by hand.
from pathlib import Path
base=Path(__file__).parent
out=base/'Output'
track=[r.split('\t')for r in (out/'Track.tsv').read_text().splitlines()if r.startswith('14\t')]
frames=[
 ('Edge',0,530,2.4,3906,67,'At the north slip','Enter the sea off the west side of the ferry walk, beside the outside wall of the salt pans.'),
 ('Line',3,519,-9,3850,71,'Below the waterline','Follow the outer row of timber posts south. The short ones belong to the grading house.'),
 ('Fork',11,514,-13,3853,65,'The fork','Level off about twenty metres below the surface. The twin piers frame the approach.'),
 ('Return',21,513.5,-15,3854,66,'Return pipes','The house drains through a ring of sixteen flared mouths.'),
 ('Heads',25,514,-15,3854,75,'Under the house','Rise between the mouths. There is a solid beam above the ring.'),
 ('Lip',28,517.5,-17,3852,70,'Along the rim','The pale lips give way to dark throats. Look for small patches of shellfish.'),
 ('Well',34,514,-14,3854,72,'The open well','Look up as you drop. Keep the ring centred to stay between the shafts.'),
 ('Gate',43,529,-55,3820,64,'Below the old limit','Below the narrower stems, each branch splits again.'),
 ('Shoes',57,524,-91,3841,72,'Into the silt','The broad bases disappear into a bed that slopes gently away from the house.'),
 ('Bed',64,521,-76,3844,70,'At the shelf','At the bottom, look up between the rows of supports to find your way back.'),
 ('Rise',82,512,-13,3854,65,'Back to the light','Follow the shafts up to the pipe ring. Swim north before you try to surface.'),
 ('Air',122.2,502,3,3957,62,'Open water','Once clear of the house, a single Jump starts the ascent.')]
def nearest(s):return min(track,key=lambda r:abs(float(r[1])/90-s))
def write():
 with (base/'Views.tsv').open('w')as f:
  for name,t,x,y,z,angle,*_ in frames:
   r=nearest(t)
   print(name,r[3],round(float(r[4])+float(r[2]),4),r[5],x,y,z,angle,sep='\t',file=f)
if __name__=='__main__':write()
