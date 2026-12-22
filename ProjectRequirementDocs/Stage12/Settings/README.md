# 12.5.7 Settings

| Previous controls | Updated settings |
| --- | --- |
| ![Previous settings](../Controls/Settings.png) | ![Updated settings](Default.png) |

Both captures use 941 × 1672. The [SS6 reference](../../Screenshots/SS6%20-%20Settings.png) guides the header and audio controls. The motion and vibration preferences now share a second 828 × 350 panel above the navigation buttons. Each switch accepts taps on its track and its ON or OFF label.

| Tall phone, 1080 × 2400 | Tablet, 1536 × 2048 | Guide on tablet |
| --- | --- | --- |
| ![Tall phone](Phone.png) | ![Tablet](Tablet.png) | ![Guide with visible return button](GuideTablet.png) |

## Verification

Unity 6000.5.9f1 ran in Standalone Play Mode in a temporary project with isolated preferences. The camera used render textures for captures. Raycast checks used the original overlay canvas in a 640 × 480 window.

The first run exposed a guide return button outside the window. The guide now accounts for the safe area's scale. All 32 checks passed on the second run. TextMeshPro reported no overflow in the four captures.

* Changed all four preferences and checked their values after reloading Settings.
* Opened and closed How to Play. Opened each confirmation and cancelled it.
* Checked Back from both the menu and map. The map retained the scroll position and retry selection. Back to Menu cleared the map request.

The run did not test physical vibration, device audio, confirmed reset or application exit. Unity logged a SearchDatabase exception during Editor startup. There were no C# compiler errors or warnings.
