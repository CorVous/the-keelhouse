"""Compare the saved central frames to the first baseline, including baseline repeat noise."""
from pathlib import Path
import csv,sys
import numpy as np
from PIL import Image
for label in sys.argv[1:]:
    assert label.isalpha()
    D=Path('Tools/Visit/Output/bench/Output')/label
    def frame(path):
        with Image.open(path) as im:
            return np.asarray(im.convert('RGB'),dtype=np.int16)
    with (Path('Tools/ThirdVisit/Evidence')/label/'Pixels.tsv').open('w',newline='') as f:
        wr=csv.writer(f,delimiter='\t')
        wr.writerow('View Mode Changed Over8 Max Mean'.split())
        for name in ['ReverseCrest','Water_Backwash','Pier']:
            base=frame(D/(name+'Baseline.png'))
            for path in sorted(D.glob(name+'*.png')):
                diff=np.abs(frame(path)-base).max(axis=2)
                wr.writerow([name,path.stem[len(name):],np.count_nonzero(diff),np.sum(diff>8),diff.max(),diff.mean()])

