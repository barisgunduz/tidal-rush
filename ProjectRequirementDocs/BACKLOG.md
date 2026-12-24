# Tidal Rush progress and backlog

[Game rules](PRD.md) · [Visual identity](BRAND.md) · [Approved mockups](Screenshots/) · [Active roadmap](ROADMAP.md) · [Voyage design](VOYAGE.md) · [Archived review](codex-analysis.md)

## Current build

The project uses Unity 6000.5.9f1, URP 2D and the new Input System. Keep the Editor on Standalone for development. The scenes in build order are MainMenu, MainGame, Settings and LevelMap.

The status below reflects code, serialized assets and Editor references. Play Mode and device verification remain separate tasks. Stages 1 through 5 use the original numbering. Use ROADMAP.md from stage 6 onward. The single numbers in the issue register preserve references from code and project instructions.

## Documentation checklist

- [x] 1.1 Reconcile this backlog with the current implementation.
- [x] 1.2 Update the README with setup instructions and current features.
- [x] 1.3 Document all 30 authored levels in the PRD.
- [x] 1.4 Update the typography section in BRAND.
- [x] 1.5 Remove stale or duplicate claims across the documents.
- [x] 1.6 Document the planned return to the map after every round in the PRD.

## Playable features

| Area | Implemented behavior |
|---|---|
| Board | The shared [LevelCatalog](../Assets/Resources/LevelCatalog.asset) references Level_01 through Level_30. Each round shuffles pairs. Grid sizing accounts for both width and height. |
| Matching | Mouse and touch input reveal cards. A match requires the same icon and rotation. A flip takes 0.24 seconds and a match pulse takes 0.18 seconds. A mismatch waits 0.7 seconds before flipping back. |
| Difficulty | The [level table](PRD.md#level-progression) lists all 30 boards. The first flip or hint starts the clock. The timer reaches 28 seconds on level 10 and rises to 95 seconds on level 15. Larger boards and rotations begin on level 11. |
| HUD | The HUD shows level, time, moves and matches. The countdown turns orange and pulses in the last five seconds. |
| Local saves | ProgressData stores the highest unlocked level and each level's best stars, fastest win, fewest moves and best partial match count in PlayerPrefs. Reset clears all records and restores level 1. Sound preferences are separate. |
| Navigation | Main menu PLAY or CONTINUE opens LevelMap. Tap an unlocked node for its board or route choices. The numbered PLAY or RETRY action identifies the target. A win unlocks the next level up to 30. Regular wins lead to the map. The final win offers the map or main menu. After a loss, Retry starts the same board immediately. Level Map selects the attempted level for Retry. Back to Menu exits directly. |

## Session checkpoint

**23 December 2026.** Stage 12.5.8.8 is complete. Commit `b5bb28e` was pushed to GitHub and verified on `master`. The [Standalone regression pass](Stage12/README.md) covered all 30 boards. Scripted play earned 90 stars across 321 pairs. All 190 test preference fields matched the original snapshot after restoration.

**24 December 2026.** Both Manrope SDF assets were backed up, verified and restored to `b5bb28e`. The local versions contained 1,925 extra Regular pairs, 1,410 extra SemiBold pairs and four extra ligatures per font. At 941 × 1672 in Standalone Play Mode, all 63 labels across LevelMap, MainMenu and Settings had matching horizontal character positions and advances to three decimal places. Neither run reported overflow. Small pixel differences remained. Other screens and devices were outside this comparison.

Further Play Mode checks included collection tabs, the guide, gameplay and pause. Unity regenerated 286 Regular and 1,246 SemiBold pairs in memory relative to Git. All matched backed-up pairs at four decimal places. Both files stayed clean after leaving Play Mode. The original disk write trigger remains unknown. Dynamic font settings remain unchanged.

### Manual Manrope check before committing

After staging, run `node Tools/check-manrope.cjs` from the repository root. The [read-only check](../Tools/check-manrope.cjs) exits with 0 when neither SDF asset is staged and 1 when either needs review. It reports recognized additions to the pair and ligature tables separately from other changes. It cannot determine intent. No Git hook runs it automatically.

Inspect `git diff --cached -- Assets/Fonts/Manrope` before including font edits. For accidental additions, unstage only the affected file with `git reset HEAD -- "Assets/Fonts/Manrope/Manrope-Regular SDF.asset"` or the corresponding SemiBold path. This preserves the working copy. Rerun the check. Preserve a copy before discarding local changes.

### Start here next session

1. Run [new and returning player sessions](STAGE12.md#observer-sheet-for-123) and [balance comparisons](BALANCE.md). Include muted and reduced motion sessions. The scripted results establish functional coverage only.
2. Continue with [Stage 13](ROADMAP.md#stage-13-validation-and-release-decision) for device, save and performance checks. Keep the Editor on Standalone until a real iOS build is requested.

| Stage | Implemented |
|---|---|
| 1 to 5 | Four scenes, 15 levels, shared catalog, scrollable map, unlocks, local records, replay, responsive boards and final results. |
| 6 | First-action clock, revised time limits, immediate retry, hints and next-star targets. |
| 7 | Capped Rush bonus, Mira, Lighthouse Echo and the first logbook stamp. See the [balance trials](BALANCE.md). |
| 8 | Card feedback, stable timer digits, illustrated journal, transitions and reduced motion. See [screen comparisons](Stage8/README.md). |
| 9 | Three music loops, 14 cues and optional vibration. All 15 boards and Echo were completed muted in Play Mode. The [audio report](AUDIO.md) covers interruptions and restoration of 65 saved fields. |
| 10 | Two passages through three regions, practice, 30 stops, 90 stars, Chart the Channel, the stop 8 fork and offline pages. |
| 11 | Five card backs, six port badges, harbor pennants, equipment and records. No commerce in the game. |
| 12 | Untimed first pair, optional one-time tips, nine replayable lessons and map invitation preferences. |
| 12.5 | Updated controls, menus, HUD, results, map, collection, journal, guide, practice summary and confirmations. |

### Open checks

- [ ] 6.1 and 6.5. Compare first plays and replays with people. Repeat levels 11 through 15 on physical touchscreens.
- [ ] 7.2b and 7.4b. Observe the first ten levels. Ask players to explain Rush and describe which encounters they would replay.
- [ ] 8 and 9. Check readability, touch comfort, sustained frame pacing, speaker balance, vibration and real interruptions on hardware. Verify saves after a cold restart.

### Remaining milestones

1. Complete editorial and player review of the stage 10 candidate before final balancing.
2. Stage 11. Run the voluntary concept study outside the game before deciding on V1.1.
3. Stage 12.3. Observe new and returning players, including reduced motion and muted sessions.
4. Stage 13. Validate the catalog, saves, accessibility and performance on real iOS devices.
5. Stage 14. Prepare the signed build, TestFlight testing, store assets and submission.
6. After launch. Evaluate daily charts, Harbor Shift, cosmetic packs, untimed exploration and endless expeditions. See the [roadmap](ROADMAP.md) for decision criteria.

### Earlier Editor checks

CardBoard fits the camera and safe area without restarting the deal. SafeAreaLayout keeps controls inside the visible frame while backgrounds fill the screen. CardDeck keeps the compass, shell and treasure map upright. RoundRules owns star thresholds and hint allowances.

Play Mode checks covered 1,500 deals and 75 simulated board layouts across all 15 levels, including 9:16, 9:19.5, 9:20, 3:4 and asymmetric insets. All 42 final board colliders responded at their centers. Loss, retry, reset, menu navigation, pause and wins were checked separately. All 61 saved progress fields matched the pre-test snapshot after restoration.

Timeout cancels pending hint and mismatch waits. MainGame and LevelMap each accept only the first navigation request. Play Mode tests sent four clicks per button on consecutive frames after both kinds of timeout. Each scene loaded once and the original level accepted input with 16 face-down cards and zero moves.

Play Mode checks covered the level 2 to 3 unlock, replaying level 1, a level 12 timeout and retry, both final win destinations, Settings from both screens and a confirmed reset. The test used a saved progress snapshot and checked all 46 fields after restoration.

## Next work

For the human comparison use separate builds of baseline e323383 and the candidate. Follow the [balance protocol](VOYAGE.md#balance-protocol) before changing any timer. Use a separate test save. For each observed run, record the following in local test notes.

| Build and device | Level and deal | First play or replay | First tap delay | Pairs and moves | Misses and hints | Seconds left | Retry or exit | Observer note |
|---|---|---|---|---|---|---|---|---|
| Pending | | | | | | | | |

**6.1 exit criteria.** Cover levels 1, 5, 10, 11, 13 and 15. Separate human observations from simulations. Identify the first difficulty spike and propose two budgets to compare per board size. Record device and sample limitations. Follow [the roadmap](ROADMAP.md) for subsequent tasks.

Device and cold restart checks remain open. See the [audio review](AUDIO.md) for stage 9. Further boards, encounters and collection features remain on the roadmap.

## Issue register

### Gameplay and navigation

| ID | Status | Scope |
|---|---|---|
| 1 | Implemented | Current level indicator on the HUD. |
| 2 | Implemented | Both result panels lead to the map. Wins refresh saved stars and unlocks. Losses keep the attempted level selected for retry. Only a newly opened level triggers the unlock animation. |
| 3 | Merged into 28 | Track the path and level selection together. |
| 4 | Implemented | A single button reads PLAY on level 1 and CONTINUE after level 1. Settings contains the progress reset action. |
| 5 | Implemented | Settings includes separate audio preferences, menu navigation and reset confirmation. |
| 6 | Implemented | Quit confirmation is available from MainMenu and Settings. |
| 7 | Review on device | Check icon readability on the largest boards. |
| 25 | Verified in Play Mode | Pause freezes scaled time for flips, match pulses, hints and mismatches. Resume and leaving the paused scene restore the previous time scale. The timer advanced normally in a new round after returning through MainMenu. |
| 26 | Verified in Play Mode | The [level table](PRD.md#level-progression) lists the allowance at each stop. Levels 1 to 3 grant three hints. Later levels grant one or two. A hint reveals a random face-down pair for 1.5 seconds without adding a move. At zero the button dims and disables. Pause preserves the reveal. Timeout cancels it. |
| 27 | Implemented, balance pending | [Star scoring](PRD.md#stars-and-local-progress) uses time and move efficiency. The result shows this run's rating, next goal and personal records. ProgressData keeps the highest rating. |
| 28 | Map implemented | [LevelMap](../Assets/Scenes/LevelMap.unity) follows [SS7](Screenshots/SS7%20-%20Level%20Map.png) with a live star total, scrollable route, node states and automatic focus. The main menu opens the map. Unlocked nodes open boards or route choices. Both result panels offer a return to the map. |
| 29 | Implemented | Settings and Pause share persistent SFX and music preferences. Settings also provides optional vibration. |

### Visual design

| ID | Status | Scope |
|---|---|---|
| 13 | References ready | Seven visual references guide the menu, two board states, both results, settings and the map. |
| 18 | Implemented | Face-up cards use cream backgrounds and navy icons. |
| 19 | Implemented | The lighthouse background and wave logo are available under Assets/Art. |
| 20 | Implemented | Main menu shows the italic title, progress summary and shared controls. |
| 21 | Implemented | See the [board comparison](Stage8/README.md) for the SS2 and SS3 review and layout choices. |
| 22 | Implemented | The loss panel shows the level, pairs left, matches found, best matches and moves. Winning the final board shows the total star count and map and menu actions. |
| 23 | Implemented | Settings uses the lighthouse background, audio panel and shared buttons. |
| 24 | Decided | Keep Manrope SemiBold with fixed digit spacing. The [visual review](Stage8/README.md) records the measurements. |

### Audio, repository and release

| ID | Status | Scope |
|---|---|---|
| 8 | Implemented | Card, UI, timer, Rush, result, unlock and signal cues share a bounded mix. See the [audio inventory](AUDIO.md). |
| 9 | Complete | The [README](../README.md) covers setup, gameplay, saves, project structure and planned progression. |
| 10 | Implemented | Unity ignore rules are present. Keep regenerated folders out of version control. |
| 11 | Implemented | Git LFS is active for binary assets. |
| 12 | Decision pending | Choose a license if the repository becomes public. |
| 14 | Deferred | Prepare the bundle ID, app name, icon and splash before a real iOS build. Plan Mac or cloud build access, TestFlight and store preparation. |
| 15 | Deferred | Revisit Game Center and cloud saves if cross-device progress becomes necessary. |
| 16 | Implemented | Three looping themes crossfade between screens. Important cues lower the music temporarily. |
| 17 | Deferred | Revisit the Medium article with before and after captures once the design settles. |

## Unity implementation notes

30. **Rounded sprites.** Image.Type.Sliced distorted rounded buttons and panels into capsules. Use Image.Type.Simple with sprites baked at final display size in Assets/UI/Generated. Reuse ButtonPrimaryTeal and ButtonSecondarySlate.
31. **Layered buttons.** Enable Raycast Target on exactly one layer and assign that graphic to the Button's targetGraphic. Check a real click or raycast. Calling onClick.Invoke() bypasses hit testing.
32. **HUD visibility.** Complete, Failed and Pause hide GameplayHUD explicitly. Restore it on resume or retry. Reuse that mechanism for new panels to avoid bleed-through.
33. **TextMeshPro migration complete.** All scenes use Manrope SDF assets. Both shared button prefabs use SemiBold. Keep legacy UI.Text out of new UI. Verify small text on a device.

## Verification queue

- [x] Exercise flip, match, mismatch, timer expiry, win, fail, retry, pause, hints and continue in Play Mode.
- [x] Pause during a hint or mismatch. Verify the wait resumes with the timer.
- [x] Retry immediately after a timeout during a pending reveal. Check for stale card references and input locks.
- [x] Verify best-star retention, progress reset and separate audio preferences in Play Mode.
- [ ] Verify progress and preferences after a cold restart on hardware.
- [ ] Check the candidate time limits on levels 11 through 15, and 16 through 30, especially both 21-pair boards. Review rotated symbol readability, star thresholds and hint allowances.
- [x] Compare Editor captures with the approved mockups and test simulated safe areas.
- [ ] Check safe areas, board edges and touch targets on physical phones and tablets.
- [x] Verify both result paths, replay, final completion and Settings navigation in Play Mode.

Roadmap 2.1 is implemented. GameManager and ProgressData use LevelCatalog.Instance.Count. To add a level, create its LevelData asset and append it to the catalog in the Inspector. Keep level numbers consecutive starting at 1 so existing progress keys retain their meaning.

Roadmap 2.2 is implemented. [LevelSelection](../Assets/Scripts/LevelSelection.cs) accepts unlocked levels only. Load MainGame only when TrySelect returns true. MainGame consumes the request once. Retry keeps the active level. Main menu Continue and progress reset clear pending selections. The highest unlocked level stays in ProgressData.

Roadmap 2.3 is implemented. ProgressData.GetBestTimeSeconds returns the fastest winning time in seconds or zero when no record exists. Treat zero as an empty record in future UI.

Roadmap 2.4 is implemented. ProgressData.GetBestMoves returns the fewest moves in a win or zero when no record exists. A slower win can still improve the move record.

Roadmap 2.5 is implemented. ProgressData.GetSummary() calculates total stars, maximum stars, completed levels, level count and completion percentage on demand. Read a fresh summary when the map opens or progress changes. No aggregate keys are stored.

Roadmap 2.6 passed 12 isolated compatibility checks using in-memory records. An upgrade on a real device remains untested.

Roadmap 3.1 is implemented. LevelMap uses a full-screen lighthouse with controls inside the safe area. Back opens MainMenu, Play starts the highest unlocked level and Settings opens the existing settings scene. The Settings back arrow restores the source screen.

Roadmap 3.2 through 3.6 is implemented. The map creates a [LevelNode](../Assets/Prefabs/UI/LevelNode.prefab) for each catalog entry inside a vertically clamped ScrollRect. Each node has one circular 136 px touch target. LevelNodeUI.Bind(levelNumber, bestStars, unlockedLevel, current, selectLevel) takes the highest unlocked level number. Earlier wins show checks even if an old save has no stars. The selection callback passes the tapped level number to LevelMapController.

Roadmap 3.7 through 3.10 is implemented. The CURRENT marker uses teal and off-white to reserve orange for warnings. Each node shows up to three saved stars. [LevelRouteGraphic](../Assets/Scripts/UI/LevelRouteGraphic.cs) draws the unlocked and locked segments behind the buttons. Focus follows the selected level on entry and screen changes. LevelSelection.ConsumeRetry() supplies a one-time override after a loss. The final win replaces the marker with a check.

Play Mode checks covered all 15 focus positions, route colors, star and lock states, raycasts and scrolling. Camera previews included portrait phone and tablet proportions. Real device checks remain open.
