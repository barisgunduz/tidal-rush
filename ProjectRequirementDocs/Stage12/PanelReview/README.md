# 12.5.6 Pause and round results

The left column shows the [previous controls](../Controls/README.md). The right column follows one level 2 session in Unity 6000.5.9f1. Both columns use 941 × 1672 captures. The level and scores differ between runs.

| Panel | Before | After |
| --- | --- | --- |
| Pause | ![Previous pause](../Controls/Pause.png) | ![Paused during a mismatch](PausePanel.png) |
| Timeout | ![Previous timeout](../Controls/Loss.png) | ![Four of eight pairs found](LevelFailedPanel.png) |
| Win | ![Previous win](../Controls/Win.png) | ![Three stars after retry](LevelCompletePanel.png) |

The panels share a centered symbol, larger heading and upright anchor. The win panel keeps elapsed time, moves and records. The timeout panel keeps the remaining pair count and direct access to the map. This capture predates the [practice summary and replay action](../Practice/Clean.png) introduced in 12.5.8.5.

## Combined Play Mode check

All 30 checks passed. TextMeshPro reported no overflow across 34 visible labels. The gameplay HUD and the three panels were mutually exclusive at each transition checked.

1. Pause during a mismatch. The timer and exposed cards stayed still. A third flip was blocked. Both audio switches responded to clicks on the track and state text. Resume restored the HUD and resolved the mismatch.
2. Pause during a hint. Two cards stayed visible until play resumed. The hint consumed one use.
3. Match four pairs and let the clock expire. The test ran the game clock at four times normal speed during the wait and restored normal speed before retry.
4. Retry opened level 2 with 54 seconds, zero moves and the full hint allowance. Pausing after two consecutive matches preserved the streak.
5. Complete all eight pairs. Three stars were saved. Continue opened the map with level 3 available.

## Scope

The test used a temporary Standalone Editor project with isolated progress and sound preferences. It called RequestFlip for cards and used UI raycasts and pointer clicks for controls. The test camera captured each panel on a render texture. The canvas returned to its original overlay mode before button checks. Editor startup logged an exception in UnityEditor.Search.SearchDatabase. No C# compiler errors or warnings appeared. Physical devices remain untested.

Additional views include [practice](../LevelComplete/win6.png), [final completion](../LevelComplete/win30.png), [one pair left](../LevelFailed/loss30.png), [audio off](../Pause/pauseOff.png) and [tablet layout](../Pause/pauseTablet.png).
