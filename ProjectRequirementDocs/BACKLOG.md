# Tidal Rush progress and backlog

[Game rules](PRD.md) · [Visual identity](BRAND.md) · [Approved mockups](Screenshots/) · [Original analysis and roadmap](codex-analysis.md)

## Current build

The project uses Unity 6000.5.9f1, URP 2D and the new Input System. Keep the Editor on Standalone for development. The scenes in build order are MainMenu, MainGame, Settings and LevelMap.

The status below reflects code, serialized assets and Editor references. Play Mode and device verification remain separate tasks. Roadmap numbers such as 1.1 refer to the analysis. The single numbers in the issue register preserve references from code and project instructions.

## Documentation checklist

- [x] 1.1 Reconcile this backlog with the current implementation.
- [x] 1.2 Update the README with setup instructions and current features.
- [x] 1.3 Document all 15 authored levels in the PRD.
- [x] 1.4 Update the typography section in BRAND.
- [x] 1.5 Remove stale or duplicate claims across the documents.
- [x] 1.6 Document the planned return to the map after every round in the PRD.

## Playable features

| Area | Implemented behavior |
|---|---|
| Board | The shared [LevelCatalog](../Assets/Resources/LevelCatalog.asset) references Level_01 through Level_15. Each round shuffles pairs. Grid sizing accounts for both width and height. |
| Matching | Mouse and touch input reveal cards. A match requires the same icon and rotation. A flip takes 0.30 seconds and a match pulse takes 0.18 seconds. A mismatch waits 0.7 seconds before flipping back. |
| Difficulty | The [level table](PRD.md#level-progression) lists all 15 boards. The timer reaches 15 seconds on level 10. Larger boards and rotations begin on level 11. |
| HUD | The HUD shows level, time, moves and matches. The countdown turns orange and pulses in the last five seconds. |
| Local saves | ProgressData stores the highest unlocked level and each level's best stars, fastest win and fewest moves in PlayerPrefs. Reset clears all three records and restores level 1. Sound preferences are separate. |
| Navigation | Main menu PLAY or CONTINUE opens LevelMap. Tap an unlocked node to start its board or use PLAY for the highest unlocked level. A win unlocks the next level up to 15. Continue and Level Map return to the map after a win. After a loss, Level Map selects the attempted level for Retry. Back to Menu exits directly. |

## Session checkpoint

Roadmap 4.1 through 4.4 are complete. Resume with **4.5, new level unlock animation**, in the [stage 4 checklist](codex-analysis.md#aşama-4-oyun-akışı). Continue one item at a time.

GameManager.OnAllPairsMatched saves progress before the win panel opens. Compare the highest unlocked level before and after SetUnlockedLevelIfHigher. If it increased, pass that level to LevelMapController for a single reveal on return. Keep this separate from LevelSelection.ConsumeRetry(). Replays, losses, ordinary map visits and the final win must not trigger an unlock.

Play Mode checks covered menu navigation, selecting levels 1 and 2, both win buttons, and retry after timeouts on both levels. The fresh-install label was simulated. Final-level and device checks remain open. Use isolated test progress for unlock tests.

## Next work

1. Animate the first unlock of a new level on the map.
2. Verify replay progress, add the final completion screen and restore the correct screen after Settings.
3. Address timing, input and screen layout risks. Then review visuals, audio, balance and release readiness.

## Issue register

### Gameplay and navigation

| ID | Status | Scope |
|---|---|---|
| 1 | Implemented | Current level indicator on the HUD. |
| 2 | Implemented | Both result panels lead to the map. Wins refresh saved stars and unlocks. Losses keep the attempted level selected for retry. Unlock animation is tracked in 4.5. |
| 3 | Merged into 28 | Track the path and level selection together. |
| 4 | Implemented | A single button reads PLAY on level 1 and CONTINUE after level 1. Settings contains the progress reset action. |
| 5 | Implemented | Settings includes separate audio preferences, menu navigation and reset confirmation. |
| 6 | Implemented | Quit confirmation is available from MainMenu and Settings. |
| 7 | Review on device | Check icon readability on the largest boards. |
| 25 | Implemented, test pending | Pause blocks the timer and card selection. Resume, Back to Menu and both audio toggles are wired. Check pending animations and waits during pause. |
| 26 | Implemented, test pending | Levels 1 to 3 grant 3 hints, 4 to 6 grant 2, 7 to 9 grant 1 and 10 onward grant 0. A hint reveals a random face-down pair for 1.5 seconds without adding a move. At zero the button dims and disables. Check pause and timeout during a hint. |
| 27 | Implemented, balance pending | [Star scoring](PRD.md#stars-and-local-progress) uses time and move efficiency. The result shows this run's rating. ProgressData keeps the highest rating. |
| 28 | Map implemented | [LevelMap](../Assets/Scenes/LevelMap.unity) follows [SS7](Screenshots/SS7%20-%20Level%20Map.png) with a live star total, scrollable route, node states and automatic focus. The main menu opens the map. Unlocked nodes start their boards. Both result panels offer a return to the map. |
| 29 | Implemented | Settings and Pause share persistent SFX and music preferences. Audio playback is tracked under 8 and 16. |

### Visual design

| ID | Status | Scope |
|---|---|---|
| 13 | References ready | Seven approved mockups cover the menu, two board states, both results, settings and the map. |
| 18 | Implemented | Face-up cards use cream backgrounds and navy icons. |
| 19 | Implemented | The lighthouse background and wave logo are available under Assets/Art. |
| 20 | Review later | MainMenu uses the two-tone title, anchor divider and three buttons. Revisit the visual balance after the map and gameplay review. |
| 21 | Partially implemented | Card.prefab already has the compass pattern. GameplayHUD includes the stat captions, frames, dividers, pause and hint controls. Compare Play Mode captures against SS2 and SS3 before changing layout or art. |
| 22 | Implemented, follow-up needed | Win and fail panels are styled. Continue, Level Map and Back to Menu are wired in GameManager and assigned in MainGame. BEST THIS LEVEL shows this run's matches. TIME REACHED shows zero on timeout. Revise those statistics. |
| 23 | Implemented | Settings uses the lighthouse background, audio panel and shared buttons. |
| 24 | Decision pending | The countdown currently uses TextMeshPro with Manrope. Review digit stability and the digital numeral treatment in the mockups. |

### Audio, repository and release

| ID | Status | Scope |
|---|---|---|
| 8 | Open | Flip, match, mismatch and win hooks check the SFX setting but play no clips. Source and wire effects. Consider the Dustyroom and SwishSwoosh packs identified earlier. Review fail, button and unlock sounds later. |
| 9 | Complete | The [README](../README.md) covers setup, gameplay, saves, project structure and planned progression. |
| 10 | Implemented | Unity ignore rules are present. Keep regenerated folders out of version control. |
| 11 | Implemented | Git LFS is active for binary assets. |
| 12 | Decision pending | Choose a license if the repository becomes public. |
| 14 | Deferred | Prepare the bundle ID, app name, icon and splash before a real iOS build. Plan Mac or cloud build access, TestFlight and store preparation. |
| 15 | Deferred | Revisit Game Center and cloud saves if cross-device progress becomes necessary. |
| 16 | Deferred | Add music playback using the saved preference. Dynamic music remains optional. |
| 17 | Deferred | Revisit the Medium article with before and after captures once the design settles. |

## Unity implementation notes

30. **Rounded sprites.** Image.Type.Sliced distorted rounded buttons and panels into capsules. Use Image.Type.Simple with sprites baked at final display size in Assets/UI/Generated. Reuse ButtonPrimaryTeal and ButtonSecondarySlate.
31. **Layered buttons.** Enable Raycast Target on exactly one layer and assign that graphic to the Button's targetGraphic. Check a real click or raycast. Calling onClick.Invoke() bypasses hit testing.
32. **HUD visibility.** Complete, Failed and Pause hide GameplayHUD explicitly. Restore it on resume or retry. Reuse that mechanism for new panels to avoid bleed-through.
33. **TextMeshPro migration complete.** All scenes use Manrope SDF assets. Both shared button prefabs use SemiBold. Keep legacy UI.Text out of new UI. Verify small text on a device.

## Verification queue

- [ ] Exercise flip, match, mismatch, timer expiry, win, fail, retry, pause, hints and continue in Play Mode.
- [ ] Pause during a hint or mismatch. Check whether the wait finishes while the timer is frozen.
- [ ] Retry immediately after a timeout during a pending reveal. Check for stale card references and input locks.
- [ ] Verify save persistence, best-star retention, progress reset and separate audio preferences.
- [ ] Check the 15-second limit on levels 11 through 15, especially the 21-pair final board. Review rotated compass readability, star thresholds and hint allowances.
- [ ] Check safe areas, board edges and touch targets on tall phones and tablets. Compare screen captures with the approved mockups.
- [ ] When the map ships, verify both result paths, replay without progress loss, final completion and returning from Settings.

Roadmap 2.1 is implemented. GameManager and ProgressData use LevelCatalog.Instance.Count. To add a level, create its LevelData asset and append it to the catalog in the Inspector. Keep level numbers consecutive starting at 1 so existing progress keys retain their meaning.

Roadmap 2.2 is implemented. [LevelSelection](../Assets/Scripts/LevelSelection.cs) accepts unlocked levels only. Load MainGame only when TrySelect returns true. MainGame consumes the request once. Retry keeps the active level. Main menu Continue and progress reset clear pending selections. The highest unlocked level stays in ProgressData.

Roadmap 2.3 is implemented. ProgressData.GetBestTimeSeconds returns the fastest winning time in seconds or zero when no record exists. Treat zero as an empty record in future UI.

Roadmap 2.4 is implemented. ProgressData.GetBestMoves returns the fewest moves in a win or zero when no record exists. A slower win can still improve the move record.

Roadmap 2.5 is implemented. ProgressData.GetSummary() calculates total stars, maximum stars, completed levels, level count and completion percentage on demand. Read a fresh summary when the map opens or progress changes. No aggregate keys are stored.

Roadmap 2.6 passed 12 isolated compatibility checks using in-memory records. An upgrade on a real device remains untested.

Roadmap 3.1 is implemented. LevelMap uses a full-screen lighthouse with controls inside the safe area. Back opens MainMenu, Play starts the highest unlocked level and Settings opens the existing settings scene. Settings still returns to MainMenu until roadmap 4.8.

Roadmap 3.2 through 3.6 is implemented. The map creates a [LevelNode](../Assets/Prefabs/UI/LevelNode.prefab) for each catalog entry inside a vertically clamped ScrollRect. Each node has one circular 136 px touch target. LevelNodeUI.Bind(levelNumber, bestStars, unlockedLevel, current, selectLevel) takes the highest unlocked level number. Earlier wins show checks even if an old save has no stars. The selection callback passes the tapped level number to LevelMapController.

Roadmap 3.7 through 3.10 is implemented. The CURRENT marker uses teal and off-white to reserve orange for warnings. Each node shows up to three saved stars. [LevelRouteGraphic](../Assets/Scripts/UI/LevelRouteGraphic.cs) draws the unlocked and locked segments behind the buttons. Focus follows the selected level on entry and screen changes. LevelSelection.ConsumeRetry() supplies a one-time override after a loss. The final win replaces the marker with a check.

Play Mode checks covered all 15 focus positions, route colors, star and lock states, raycasts and scrolling. Camera previews included portrait phone and tablet proportions. Real device checks remain open.
