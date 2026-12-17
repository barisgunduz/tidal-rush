# Stage 8 visual review

Unity 6000.5.9f1, Standalone Game view. The left column shows commit 5957d5d. Both columns use level 2 before the first tap. These are Editor renders at portrait device sizes. The approved mockups remain in Screenshots.

| Before | After |
|---|---|
| ![Phone before](beforeMainGame.png) | ![Phone after](finalPhone8.png) |
| ![Tablet before](beforeTablet.png) | ![Tablet after](finalTablet8.png) |

## Visual decisions

- SS1 inspired the italic wordmark and lower action group. The approved wave logo stays. A saved player sees completed levels and stars between the title and Continue.
- SS2 and SS3 guided the raised contrast of the compass and rounded outlines. Preserve the square cells and grid pitch across rotated boards. Smaller symbols leave room for corner marks. The artwork turns independently of the hit area. The HUD retains the hint count and uses the pre-start prompt area for Rush.
- Keep Manrope SemiBold with a fixed 0.66 em advance. At 54 units the advance was 35.64 units at every digit position across 01:00, 00:59, 00:11, 00:10, 00:09 and 00:01. The last five seconds add punctuation to the orange warning.
- SS4 and SS5 retain their respective win and loss colors. The current rules require elapsed time, personal records and immediate retry. Results and records animate without moving any buttons.
- SS6 gains a separate Reduce Motion control. SS7 retains the earned star total, with a lantern beside level 3 and a persistent logbook entry. Mira and the stamp preview share the existing optional encounter.

| Match, miss and Rush | Last five seconds |
|---|---|
| ![Pair marks](phone8match.png) | ![Countdown](urgent8.png) |

| Stamp preview | Earned stamp |
|---|---|
| ![First buoy](journal8.png) | ![Earned seal](stamp8.png) |

## Checks

- Captured at 941 x 1672 and 768 x 1024. Checked 108 collider bounds at each size on levels 1, 11, 13 and 15 with simulated insets of 33 left, 25 right, 61 bottom and 96 top. All 42 level 15 card centers resolved to the correct collider on tablet.
- Checked flips, matches, miss, hint, pause, resume, timeout, retry, win, new best and unlock. A pointer raycast reached Continue at 52% result opacity. Checked settings, map and journal access with motion on and off. Completed the signal sequence in reduced motion. Restored and verified all 63 saved fields used in this run.
- Sampled 120 unscaled frame intervals during a scripted Rush sequence in each Game view. The phone layout on level 2 measured 3.52 ms median, 4.90 ms at the 95th percentile and 11.35 ms maximum. The tablet layout on level 15 measured 3.42 ms median, 4.67 ms at the 95th percentile and 8.48 ms maximum. The boards differ. These figures describe the development machine only.
- Physical screen readability, thermal performance, touch comfort and sustained device frame pacing remain unverified. Repeat the checks on target hardware before release.
