# First session and accessibility review

18 December 2026. Standalone Unity Editor. Scripted checks use the separate test save. Human sessions are pending.

See the [Stage 12.5 review](Stage12/README.md) for current layouts and regression checks. The original captures below document the first implementation.

## Screen review

- [Settings](Stage12/set12.png) keeps navigation, sound, motion and vibration in place. HOW TO PLAY opens a [lesson index](Stage12/menu12.png) with tips and encounter controls.
- [First tap](Stage12/first12.png) and [second tap](Stage12/second12.png) use two framed cards. A first pass with six indistinguishable backs required blind guessing. The frames and text now indicate a pair without moving cards. Other cards remain selectable.
- [A miss](Stage12/missFinal12.png) leaves both symbols available for inspection until the next choice. [Completion](Stage12/done12.png) explains what starts the clock. Skip remains available before completion. Neither route consumes a hint or starts a countdown in the guide.
- [Channel example](Stage12/chart12.png) uses numbered buoys and labeled endpoints. Echo uses three distinct shapes and numbers. Pattern previews end when the player chooses. The examples have no sound dependency or animated deadline.

## Editor checks

UI pointer events were dispatched after raycasts. Test runs covered the first pair, a miss, completion, skip, a returning profile and re-enabling tips. First mismatch and Rush messages used the existing HUD. Both events and the introduction were recorded once. The first two taps in practice never enter the ranked board.

All nine lessons were exercised in normal mode and with reduced motion on and both sound settings off. The audio and motion values were restored and verified. The test save stayed at level 1 with zero stars. Trial results for level 1 used the live move and time rules. Hiding map encounters removed the lantern and kept both games available in the logbook.

The scripted player completed all 30 stops with 90 stars, including hint, pause, mismatch and the stop 8 fork. Repeating level 1 showed the regular Rush meter after a miss and after a bonus. The help index fit within simulated safe rectangles of 760 × 1160, 1080 × 1200 and 941 × 1672 Unity UI units with no reported text overflow. These layout checks do not establish readability or touch comfort on hardware.

## Observer sheet for 12.3

Recruit consenting new and returning players. Use a separate local save. Include sound off, reduced motion and a small phone. Record anonymous observations only. Ask returning players to start a board without coaching. Let new players explore the map and play the first board before offering help.

1. Note whether the player starts unaided, knows what starts the clock and can predict what happens after a miss.
2. Ask what earned the extra seconds after their first Rush. Note whether the status line hid the next action.
3. Ask them to find a lesson, replay it, hide invitations and start a side game from the logbook.
4. Reopen the game. Record any repeated prompts or lost preferences. Check if the player can distinguish direction and recall the path without audio.
5. Remove confusing steps and repeat any failed task. Compare with the [pilot criteria](VOYAGE.md#playtest-review), including eight unaided starts among ten new players. Keep observed behavior separate from scripted runs.

| Session | New or returning | Device and settings | Unaided start | Miss and Rush understood | Replay and invitations | Obstruction or missed tap |
|---|---|---|---|---|---|---|
| Pending | | | | | | |
