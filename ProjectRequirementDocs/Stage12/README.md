# Stage 12.5 interface review

23 December 2026. Unity 6000.5.9f1, Standalone Windows, portrait Game view at 941 × 1672. The [approved references](../Screenshots/) and [brand guide](../BRAND.md) set the visual direction. The [observer sheet](../STAGE12.md#observer-sheet-for-123) is for separate player sessions.

## Screen history

The earlier reviews cover [typography](Readability/README.md), [controls](Controls/README.md), [main menu](Menu/README.md), [gameplay](Gameplay/README.md), [map](LevelMap/six.png), [results and pause](PanelReview/README.md) and [settings](Settings/README.md).

| Stage | Current examples | Focused checks from the implementation passes |
|---|---|---|
| 12.5.8.1 | [Locked](Collection/Locked.png), [unlocked](Collection/Unlocked.png), [equipped](Collection/Equipped.png) | Preview five backs, show remaining stars and retain the equipped back after reopening. |
| 12.5.8.2 | [Badges](Collection/Badges.png), [records](Collection/Records.png) | Check empty and earned states, group navigation and the separate stop 8 ratings. |
| 12.5.8.3 | [Journal](Journal/Tale.png), [source](Journal/History.png), [filter](Journal/Filter.png), [Mira](Journal/Mira.png), [stamp](Journal/Stamp.png) | Open 15 entries, cycle seven filters, check the empty state and return from both side games. |
| 12.5.8.4 | [Lessons](Guide/Menu.png), [intro](Guide/Intro.png), [miss](Guide/Miss.png), [completion](Guide/Done.png) | Complete nine lessons, change both guide preferences and take both introductory paths. |
| 12.5.8.5 | [Perfect practice](Practice/Clean.png), [one miss](Practice/OneMiss.png) | Replay four pairs, check moves and misses, verify progression and records stay unchanged. |
| 12.5.8.6 | [Unlock](MapNavigation/Six.png), [retry](MapNavigation/Retry.png), [complete](MapNavigation/Done.png) | Check the new entry invitation, numbered actions, locked nodes and scroll restoration after Settings. |
| 12.5.8.7 | [Reset](Confirmations/Reset.png), [menu quit](Confirmations/Main.png), [settings quit](Confirmations/Settings.png) | Check one raycast target per action, cancel all dialogs and reset an isolated save. Quit targets were hit tested without exiting. |

## 12.5.8.8 regression method

Use the Editor-only [test preference namespace](../../Assets/Scripts/VoyageTestPrefs.cs). Snapshot its progression and guidance fields before resetting it. Restore those fields after the run. Keep the player save separate.

1. Start from MainMenu. Cancel quit and reset, open a lesson through Settings, return to the map and complete the introductory pair.
2. On level 1, verify the stationary clock. Pause during a hint, resume, then pause during a mismatch. Check the pending cards, move count and timer before and after each pause. Match a pair and let the round expire. Retry directly.
3. Play the catalog in order. Match by icon and rotation through `GameManager.RequestFlip`. Check each win for a hidden HUD, visible result, positive time, expected move count, stars and the next unlock. Confirm that progression stops at 30.
4. Return from the finale and inspect the completed map, rewards and replay behavior. Verify the saved state before restoring the test snapshot.

## Results

The [final result](Final90.png) showed 30 completed boards, 90 stars, six port badges and five available card backs across 321 matched pairs. The result screen displayed the star total. The remaining counts came from the saved progress summary and record queries. All 30 rows of the [level table](../PRD.md#level-progression) matched the level assets and route definitions for board size, time, hints and rotations.

| Check | Observation |
|---|---|
| Navigation | Menu, Settings, lesson, intro and map actions worked through UI raycasts and pointer clicks. Some immediate clicks during scene loads missed. Repeating after the destination settled passed. |
| Hint and pause | Level 1 stayed at 60 seconds until input. A hint left two cards visible during pause, used one of three hints and counted zero moves. Resume hid the cards and advanced the clock. |
| Mismatch and retry | Pausing held two mismatched cards at 58 seconds and one move. Resume resolved the pair. After a match and timeout the HUD was hidden. Direct retry restored 60 seconds, three hints and zero moves. |
| Catalog | All 30 matching boards produced positive times, three stars, one move per pair and the expected unlock. Each result hid the HUD. No result text overflow was reported. |
| Rewards and journal | Equipped Golden Anchor, visited badges and records, read the final entry and opened Mira. SAIL ON returned to the same completed route. NEW PAGE cleared after reading. |
| Practice and replay | Stop 26 practice showed four pairs and four moves. Progress stayed at 90 stars. A [two-star replay of stop 29](Replay29.png) took 39.13 seconds and 11 moves. The stored best stayed at three stars, 2.75 seconds displayed and ten moves. |
| Reset | Cancel retained all progress. Confirm returned to PLAY 1, zero stars, zero badges and the default back. The final journal entry was unread. After leaving Play Mode, all 190 test preference fields matched the original snapshot. |

The catalog pass used the matching route at stop 8. It used map navigation on the opening boards and direct unlocked level selection for the remaining boards. The scripted player could see card identities. Scaled time ran at 3× during matching and faster during timeout and replay checks. An initial same-frame trial produced a zero time, so the measured run started over with a delay between pairs. These times only verify game logic. They provide no evidence about human difficulty or performance on a phone.

The Unity console reported an Editor automation warning. No project compiler warnings or errors appeared.

## Remaining verification

Run [player comparisons](../BALANCE.md) before changing time limits or scoring. Test small phones and tablets for touch comfort, rotated symbols and safe areas. Check real audio, haptics, interruptions, cold starts, old saves, offline behavior, sustained frame pacing and memory on hardware. Application exit and signed iOS delivery remain outside this Editor pass.
