# Windows ride replay · 17 December 2026

Keelhouse and Keelhouse Trials at 622ee268. The tests run the C# movement scripts with simulated inputs. See [the replay method](../README.md#replaying-the-saved-routes).

| Check | Runs | Maximum measured difference |
| --- | ---: | ---: |
| First car of each railway line, one complete circuit | 30 | 0.968 mm local foot position |
| Both ferries, one complete round trip | 20 | 2.381 mm local foot position |
| Fresh ferry position compared with a continuing ride on the same clock | 660 | 5.762 mm hull position |

All runs completed. No request changed the simulated VR tracking origin’s rotation. The separate clock checks exercised an eight-second correction in both directions, a 600 ms stall, dismounting and returning to the deck. The binding check found three railway controllers and one ferry controller in each saved scene with the expected program references. The saved Udon programs contain the tracking and movement method names.

**What still needs people**
Ride standing, look to the side and behind during acceleration, then turn through a bend and brake. Stop if the view pulls back. Have a friend join mid-journey and compare where the car stops. These runs cannot measure physical headset tracking, comfort, collisions or actual network timing.

## Recorded output

```text
Keelhouse Sound
  15 Hz VR | 11010 moves | 210 rest checks | worst error 0.172 mm
  30 Hz desktop | 22016 moves | 210 rest checks | worst error 0.171 mm
  72 Hz VR | 52832 moves | 210 rest checks | worst error 0.341 mm
  90 Hz VR | 66037 moves | 210 rest checks | worst error 0.169 mm
  120 Hz VR | 88033 moves | 210 rest checks | worst error 0.256 mm
Keelhouse Salt
  15 Hz VR | 7800 moves | 120 rest checks | worst error 0.195 mm
  30 Hz desktop | 15596 moves | 120 rest checks | worst error 0.195 mm
  72 Hz VR | 37427 moves | 120 rest checks | worst error 0.232 mm
  90 Hz VR | 46781 moves | 120 rest checks | worst error 0.198 mm
  120 Hz VR | 62367 moves | 120 rest checks | worst error 0.343 mm
Keelhouse Gale
  15 Hz VR | 11790 moves | 270 rest checks | worst error 0.178 mm
  30 Hz desktop | 23576 moves | 270 rest checks | worst error 0.183 mm
  72 Hz VR | 56577 moves | 270 rest checks | worst error 0.182 mm
  90 Hz VR | 70717 moves | 270 rest checks | worst error 0.297 mm
  120 Hz VR | 94270 moves | 270 rest checks | worst error 0.237 mm
Keelhouse Trials Sound
  15 Hz VR | 1256 moves | 90 rest checks | worst error 0.079 mm
  30 Hz desktop | 2504 moves | 90 rest checks | worst error 0.182 mm
  72 Hz VR | 5996 moves | 90 rest checks | worst error 0.383 mm
  90 Hz VR | 7480 moves | 90 rest checks | worst error 0.610 mm
  120 Hz VR | 9948 moves | 90 rest checks | worst error 0.968 mm
Keelhouse Trials Salt
  15 Hz VR | 1256 moves | 90 rest checks | worst error 0.080 mm
  30 Hz desktop | 2504 moves | 90 rest checks | worst error 0.182 mm
  72 Hz VR | 5996 moves | 90 rest checks | worst error 0.383 mm
  90 Hz VR | 7480 moves | 90 rest checks | worst error 0.610 mm
  120 Hz VR | 9948 moves | 90 rest checks | worst error 0.968 mm
Keelhouse Trials Gale
  15 Hz VR | 1256 moves | 90 rest checks | worst error 0.079 mm
  30 Hz desktop | 2504 moves | 90 rest checks | worst error 0.182 mm
  72 Hz VR | 5996 moves | 90 rest checks | worst error 0.383 mm
  90 Hz VR | 7480 moves | 90 rest checks | worst error 0.610 mm
  120 Hz VR | 9948 moves | 90 rest checks | worst error 0.968 mm
Keelhouse boat 1 15 Hz VR | 3056 moves | 660 at rest | 50 join samples | worst foot error 0.151 mm | clock gap 0.691 mm
Keelhouse boat 1 30 Hz desktop | 6106 moves | 1320 at rest | 50 join samples | worst foot error 0.174 mm | clock gap 1.563 mm
Keelhouse boat 1 72 Hz VR | 14636 moves | 3168 at rest | 50 join samples | worst foot error 0.400 mm | clock gap 3.420 mm
Keelhouse boat 1 90 Hz VR | 18291 moves | 3960 at rest | 50 join samples | worst foot error 0.580 mm | clock gap 4.200 mm
Keelhouse boat 1 120 Hz VR | 24370 moves | 5280 at rest | 50 join samples | worst foot error 0.821 mm | clock gap 5.762 mm
Keelhouse boat 2 15 Hz VR | 3056 moves | 660 at rest | 50 join samples | worst foot error 0.151 mm | clock gap 0.691 mm
Keelhouse boat 2 30 Hz desktop | 6106 moves | 1320 at rest | 50 join samples | worst foot error 0.182 mm | clock gap 1.563 mm
Keelhouse boat 2 72 Hz VR | 14638 moves | 3168 at rest | 50 join samples | worst foot error 0.303 mm | clock gap 3.420 mm
Keelhouse boat 2 90 Hz VR | 18294 moves | 3960 at rest | 50 join samples | worst foot error 0.487 mm | clock gap 4.200 mm
Keelhouse boat 2 120 Hz VR | 24372 moves | 5280 at rest | 50 join samples | worst foot error 0.731 mm | clock gap 5.762 mm
Keelhouse Trials boat 1 15 Hz VR | 896 moves | 300 at rest | 16 join samples | worst foot error 0.046 mm | clock gap 0.275 mm
Keelhouse Trials boat 1 30 Hz desktop | 1784 moves | 600 at rest | 16 join samples | worst foot error 0.305 mm | clock gap 0.641 mm
Keelhouse Trials boat 1 72 Hz VR | 4262 moves | 1440 at rest | 16 join samples | worst foot error 0.977 mm | clock gap 1.633 mm
Keelhouse Trials boat 1 90 Hz VR | 5318 moves | 1800 at rest | 16 join samples | worst foot error 1.465 mm | clock gap 1.999 mm
Keelhouse Trials boat 1 120 Hz VR | 7072 moves | 2400 at rest | 16 join samples | worst foot error 2.381 mm | clock gap 2.716 mm
Keelhouse Trials boat 2 15 Hz VR | 896 moves | 300 at rest | 16 join samples | worst foot error 0.023 mm | clock gap 0.275 mm
Keelhouse Trials boat 2 30 Hz desktop | 1784 moves | 600 at rest | 16 join samples | worst foot error 0.297 mm | clock gap 0.641 mm
Keelhouse Trials boat 2 72 Hz VR | 4262 moves | 1440 at rest | 16 join samples | worst foot error 0.969 mm | clock gap 1.633 mm
Keelhouse Trials boat 2 90 Hz VR | 5319 moves | 1800 at rest | 16 join samples | worst foot error 1.388 mm | clock gap 1.999 mm
Keelhouse Trials boat 2 120 Hz VR | 7074 moves | 2400 at rest | 16 join samples | worst foot error 2.250 mm | clock gap 2.716 mm
Clock correction failures: 0
```
