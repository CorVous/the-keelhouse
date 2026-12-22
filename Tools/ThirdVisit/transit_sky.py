"""Independence of companion atlas halves and one-second orbital tangent sweep.
Use numpy and Pillow from the Visit environment, run in Nightjar.
"""
import numpy as np
import csv
from PIL import Image
from pathlib import Path
T=Path(__file__).resolve().parent
E=T/'Evidence'/'TransitSky'
def rows(name):
    return list(csv.DictReader((E/(name+'.tsv')).open(),delimiter='\t'))
def key(x):
    return tuple(x[k] for k in ('Moon','Fov','Roll','X','Y','Offset'))
for suffix in ['', 'Edge']:
    old=rows('ProbePilot')+rows('ProbeOther') if not suffix else rows('ProbeEdgeAll')
    trial=rows('Guard'+suffix+'All')
    saved=rows('Saved'+suffix+'All')
    assert len(old)==len(trial)==len(saved)==len(set(map(key,old)))==48
    assert set(map(key,old))==set(map(key,saved)) and trial==saved
    for data in (old,trial,saved):
        assert min(int(x['Positive']) for x in data)>0 and not any(int(x['Repeat']) for x in data)
        print(suffix or 'Centre',sum(int(x['PixelsChanged']) for x in data),max(int(x['Peak']) for x in data))
    assert all(int(x['PixelsChanged'])==0 for x in saved)
def diff(a,b):
    return np.abs(np.asarray(Image.open(a),dtype=int)-np.asarray(Image.open(b),dtype=int))
for variant in ['Safe','Guard']:
    hits=0
    for old in E.glob('Probe*.png'):
        if 'Edge' in old.name:continue
        suffix=old.name.replace('ProbePilot','').replace('ProbeOther','')
        alt=E/(old.name.replace('Probe','Safe') if variant=='Safe' else 'GuardAll'+suffix)
        hits+=(diff(old,alt)>8).any(axis=2).sum()
        assert diff(E/('GuardAll'+suffix),E/('SavedAll'+suffix)).max()==0
    print(variant,'changed pixels above 8 across six close frames',hits)
for label in ('Chalk','Rust','Ice'):
    changes=[]
    for j in range(8):
        k=label+'-'+str(j)+'.png'
        delta=diff(E/'ClosePrevious'/k,E/'Close'/k)
        changes.append(int((delta>8).any(axis=2).sum()))
        if label=='Chalk':assert delta.max()==0
    print(label,changes)
# Independent numerical reference for KeelDaywatch. A fixed north is defined
# only when the moon direction is not parallel to the vertical.
from math import pi
def unit(x):
 a=np.array(x);return a/np.linalg.norm(a)
def rot(v,n,t):
 along=np.sum(v*n,axis=-1)*(1-np.cos(t))
 return v*np.cos(t[:,None])+np.cross(n,v)*np.sin(t[:,None])+along[:,None]*n
pole=unit([-.302268,.9135455,.272164])
for name,days,v in [('Chalk',1,[-.862,.347,.369]),('Rust',11,[-.920,.184,.247]),('Ice',31,[-.739,.481,.547])]:
 v=unit(v)
 phase=np.arange(days*7200+1)/7200*2*pi
 moving=v if days==1 else rot(v,unit(pole-v*(pole@v)),-phase/days)
 world=rot(moving,pole,phase+pi)
 east=np.cross([0,1,0],world);size=np.linalg.norm(east,axis=1)
 east/=size[:,None]
 assert min(size)>.25 and np.linalg.norm(world[-1]-world[0])<1e-9
 print(name,len(phase),np.linalg.norm(world[-1]-world[0]),min(size),max(world[:,1]),max(np.linalg.norm(east[1:]-east[:-1],axis=1)))
