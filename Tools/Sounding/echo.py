"""Echo in the whorls. Render with Python 3, standard library only."""
from array import array
from math import sin, cos, exp, tau, sqrt, log10
from pathlib import Path
from random import Random
import wave

out = Path(__file__).resolve().parent / 'Output'
out.mkdir(exist_ok=True)
rate = 24000
n = 54 * rate
rng = Random(71381)
mix = array('d', [0]) * n

# Peal/score.py, wheel order. Let the hum of each bell carry the tune.
wheel = [69, 71, 74, 76, 79, 76, 73, 74]
score = [
    (1.68, 0, .71, 6.3), (4.51, 1, .55, 4.5), (6.3, 2, .83, 7.4),
    (10.15, 3, .37, 5.2),
    (19.49, 4, .48, 6.0), (22.34, 5, .57, 5.5), (25.3, 6, .48, 4.3),
    (27.18, 7, .88, 8.1),
    (38.9, 2, .47, 7.1), (39.66, 0, .56, 6.7), (43.4, 5, .29, 4.8),
    (46.68, 7, .43, 6.9)
]

def whorl(start, hz, gain, duration, attack, drift):
    offset = round(rate * start)
    phase = rng.uniform(0, tau)
    for i in range(round(rate * duration)):
        t = i / rate
        # Soft bowed onset, then a long rounded release.
        env = sin(tau * .25 * min(1, t / attack))**2 * (.5 + .5*cos(tau*.5*t/duration))**1.6
        bend = -.0026*(1-exp(-4*t)) + .00062*sin(3.1*t+drift) + .00009*sin(9*t+phase)
        mix[(offset+i) % n] += gain * env * sin(tau*hz*(t+bend)+phase)

for at, key, volume, length in score:
    f = 110 * 2**((wheel[key]-69)/12)
    drift = rng.random()*tau
    rise = rng.uniform(.47, 1.14)
    for ratio, strength, sustain, onset in [
        (1, .68, 1, rise), (1.004, .18, .84, rise*1.6),
        (2.001, .36, .72, rise*.54), (3.012, .145, .59, .24),
        (4.17, .055, .32, .079), (5.83, .026, .19, .031)
    ]:
        whorl(at, f*ratio, volume*strength, length*sustain, onset, drift)
    # A soft, delayed glint returning from deeper inside the shell.
    whorl(at+1.26, f*2.996, volume*.069, length*.87, 1.53, drift+.8)

def sea(freq, bandwidth, level, cycles, phase):
    # Damped resonator. Warm up with the same noise that ends the loop.
    radius = exp(-tau*.5*bandwidth/rate)
    a, b = 2*radius*cos(tau*freq/rate), radius**2
    scale = level*sqrt(6*(1-b))*sin(tau*freq/rate)
    noise = array('f', (rng.random()*2-1 for _ in range(n)))
    x = y = 0.
    for i in range(-rate, n):
        x, y = a*x-b*y+noise[i]*scale, x
        if i >= 0:
            p = tau*i/n
            swell = .5+.5*sin(cycles*p+phase+.68*sin(3*p))
            mix[i] += x*(.12+.88*swell**2)*(.72+.28*cos(2*p-.4))

for band in [(93, 44, .042, 5, .2), (151, 22, .035, 6, -.4),
             (296, 70, .025, 5, -.7), (448, 37, .015, 7, .2),
             (795, 310, .013, 5, -1.1)]:
    sea(*band)

# Tiny irregular contacts of a stylus, with most of the top rolled away.
for at in (1.19, 15.7, 18.28, 34.61, 34.69, 38.66, 50.2):
    whorl(at, rng.uniform(470, 940), .024, .046, .002, 0)
    whorl(at, 241, .016, .136, .004, 0)

dry = array('d', mix)
for ms, gain in [(34, .19), (79, -.14), (129, .11), (237, -.085), (413, .062), (689, .041)]:
    lag = round(rate*ms/1000)
    for i in range(n):
        mix[i] += dry[i-lag]*gain

peak = max(map(abs, mix))
pcm = array('h', (round(20480*x/peak) for x in mix))
path = out / 'Echo.wav'
with wave.open(str(path), 'wb') as stream:
    stream.setparams((1, 2, rate, n, 'NONE', 'NONE'))
    stream.writeframes(pcm.tobytes())

def rms(data):
    return sqrt(sum(v*v for v in data)/len(data))

def db(x):
    return 20*log10(x/32768)

with wave.open(str(path), 'rb') as stream:
    assert stream.getparams()[:4] == (1, 2, rate, n)
    assert stream.readframes(n) == pcm.tobytes()
levels = [db(rms(pcm[i:i+rate])) for i in range(0, n, rate)]
step = abs(pcm[0]-pcm[-1])
local = pcm[-1200:] + pcm[:1200]
slope = rms([b-a for a,b in zip(local, local[1:])])
summary = f"""Echo | 54 s, mono 16-bit PCM, {rate} Hz
Original synthesis. Peal/score.py wheel hum: A2 B2 D3 E3 / G3 E3 C#3 D3.
Peak {db(max(map(abs, pcm))):.2f} dBFS, RMS {db(rms(pcm)):.2f} dBFS, DC {sum(pcm)/n:.3f} LSB
One-second RMS range {min(levels):.2f} to {max(levels):.2f} dBFS
Loop step {step} LSB vs local 100 ms RMS step {slope:.2f} LSB
"""
print(summary)
assert step < 4*slope and abs(sum(pcm)/n) < 4 and -32 < db(rms(pcm)) < -14
(out/'Echo.txt').write_text(summary, encoding='utf-8')
