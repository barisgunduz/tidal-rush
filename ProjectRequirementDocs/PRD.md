# Tidal Rush product requirements

Tidal Rush is a portrait memory game for short mobile sessions. Players race the clock to match nautical symbols, unlock levels and improve their personal records. The first ten levels reduce the time limit. Later levels increase board size and introduce rotated symbols.

The project aims to deliver a polished iOS game and document a repeatable Unity workflow from setup through store submission. Android remains a possible later target. See the [README](../README.md) for Editor setup and the [backlog](BACKLOG.md) for implementation status.

## Reading this document

The round rules, level table, save behavior and navigation below describe the stage 12 candidate build. The [active roadmap](ROADMAP.md) defines delivery order. The [voyage design](VOYAGE.md) defines the planned experience and experiment parameters.

## First session and help

Starting stop 1 from a fresh map offers an untimed practice pair. SKIP TIPS goes directly to the board and disables tips. Completing the pair and choosing PLAY LEVEL 1 dismisses the introduction permanently. Experienced saves beyond stop 1 bypass it. The first actual mismatch and first Rush can replace the existing status line once each. These messages never pause the round or block taps.

Settings opens HOW TO PLAY. The nine exercises run separately from ranked boards and never award progress. Tips controls automatic guidance. Encounters shares the logbook map preference, so hiding invitations preserves journal access and the stop 8 route choice. Reset Progress retains learning preferences and completed guidance. Manual practice remains available.

## Current round rules

Cards scale as one grid inside the camera viewport and device safe area. Resizing preserves the current deal. Menu controls, gameplay controls and result panels stay inside the safe area. Backgrounds cover the full screen.

1. Start with a stationary clock. A preview or highlighted pair closes before input opens. The first accepted flip or successful hint starts timing. Rotations begin at level 11. Tap or click two cards to make one move.
2. A pair must share both symbol and orientation. Matches remain visible. A mismatch locks input for 0.7 seconds before the cards turn back over.
3. A hint reveals a random face-down pair for 1.5 seconds without adding a move. The timer keeps running. Retry restores the level's full hint allowance.
4. Pause freezes the countdown, card animations, hint duration and mismatch delay. It blocks card selection. Suspending an active round opens Pause. Resume continues from the same point. The final five seconds turn orange and add exclamation marks. The clock pulses unless Reduce Motion is enabled.
5. Match all pairs before time runs out to win. A timeout ends the round without unlocking another level.
6. Rush adds two seconds for three consecutive unassisted matches, up to twice per round. The final pair wins immediately. Misses and hints clear partial charge. Previously hinted pairs earn no charge. Pause preserves charge and retry clears it. Stars and best times use elapsed play time regardless of bonuses.

## First buoy

After level 3, Mira's lantern opens Lighthouse Echo and LOGBOOK opens the journal on the map. PLAY remains available. SAIL ON returns to the same map position. After one practice tap, repeat the growing pattern of three to six lanterns. Each lantern has a shape, number and optional tone. The SFX preference controls tones. Music remains quieter during the encounter. Slow replay is available after a mistake or during recall. Pause preserves the current signal.

Completing all four sequences earns the harbor stamp. The lowest replay count is stored in TidalRush.LighthouseEcho.BestReplays. Zero is perfect. An absent key means the stamp is unearned. Reset Progress clears the stamp. The encounter never changes stars or level unlocks.

## Level progression

[Level assets](../Assets/ScriptableObjects/) define the level number, time limit and dimensions. [RoundRules](../Assets/Scripts/RoundRules.cs) supplies hint allowances. [CardDeck](../Assets/Scripts/CardDeck.cs) applies the rotations below to directional icons. The compass, shell and treasure map always stay upright. Board dimensions below are columns × rows. The time limit must never fall below 15 seconds.

| Level | Seconds | Board | Pairs | Hints | Allowed rotations |
|---:|---:|---|---:|---:|---|
| 1 | 60 | 4 × 4 | 8 | 3 | 0° |
| 2 | 54 | 4 × 4 | 8 | 3 | 0° |
| 3 | 50 | 4 × 4 | 8 | 3 | 0° |
| 4 | 45 | 4 × 4 | 8 | 2 | 0° |
| 5 | 40 | 4 × 4 | 8 | 2 | 0° |
| 6 | 36 | 4 × 4 | 8 | 2 | 0° |
| 7 | 33 | 4 × 4 | 8 | 1 | 0° |
| 8 | 31 | 4 × 4 | 8 | 1 | 0° |
| 9 | 29 | 4 × 4 | 8 | 1 | 0° |
| 10 | 28 | 4 × 4 | 8 | 1 | 0° |
| 11 | 45 | 4 × 5 | 10 | 2 | 0°, 180° |
| 12 | 50 | 4 × 6 | 12 | 1 | 0°, 180° |
| 13 | 65 | 5 × 6 | 15 | 2 | 0°, 90°, 180°, 270° |
| 14 | 75 | 6 × 6 | 18 | 1 | 0°, 90°, 180°, 270° |
| 15 | 95 | 6 × 7 | 21 | 1 | 0°, 90°, 180°, 270° |
| 16 | 36 | 4 × 3 | 6 | 2 | 0° |
| 17 | 42 | 4 × 4 | 8 | 2 | 0° |
| 18 | 52 | 4 × 5 | 10 | 2 | 0°, 180° |
| 19 | 38 | 4 × 4 | 8 | 1 | 0°, 180° |
| 20 | 48 | 4 × 5 | 10 | 1 | 0°, 180° |
| 21 | 32 | 4 × 3 | 6 | 2 | 0°, 180° |
| 22 | 50 | 4 × 5 | 10 | 2 | 0°, 180° |
| 23 | 55 | 4 × 6 | 12 | 1 | 0°, 180° |
| 24 | 40 | 4 × 4 | 8 | 2 | 0°, 90°, 180°, 270° |
| 25 | 68 | 5 × 6 | 15 | 2 | 0°, 90°, 180°, 270° |
| 26 | 39 | 4 × 4 | 8 | 2 | 0°, 90°, 180°, 270° |
| 27 | 65 | 5 × 6 | 15 | 2 | 0°, 90°, 180°, 270° |
| 28 | 80 | 6 × 6 | 18 | 1 | 0°, 90°, 180°, 270° |
| 29 | 48 | 4 × 5 | 10 | 2 | 0°, 90°, 180°, 270° |
| 30 | 95 | 6 × 7 | 21 | 1 | 0°, 90°, 180°, 270° |

[VoyageRoute](../Assets/Scripts/VoyageRoute.cs) defines stable IDs, goals and regional endings. Each passage visits three regions in five-stop chapters. Practice is untimed and unranked. At rest stops, practice deals four pairs. PRACTICE COMPLETE shows matched pairs, level, moves and misses. Hide the star row, clock and record line. TRY AGAIN repeats practice at the same stop. LEVEL MAP leaves without saving a result. At stop 8 either matching or Chart the Channel opens 9. Keep the better star result for the stop. The chart awards three for a clean crossing, two with at most one extra preview and one otherwise. It never writes matching records.

## Stars and local progress

A win earns one star. Meeting the move target adds a second. Meeting both the move and time targets earns three.

Move limit = ceil(1.9 × pairs). Time target = floor(0.7 × level seconds). Both limits are inclusive.

| Winning run | Stars |
|---|---:|
| Meets both targets | 3 |
| Meets only the move target | 2 |
| Above the move limit | 1 |

The result panel shows this run's stars, elapsed time, moves, personal bests and next star target. [ProgressData](../Assets/Scripts/ProgressData.cs) saves the highest unlocked level and three independent records per level in PlayerPrefs. An unfinished level stores its highest match count on timeout. A previous win implies the full pair count, including on older saves. Reset Progress returns the player to level 1 and clears stars, times, move and match records while preserving audio, vibration and motion preferences.

Each win can improve the star rating, completion time or move count independently. Each two-card attempt counts as one move, including mismatches and the final match. Hints add no moves. The first win on a level with no move record sets the baseline. Only a win with fewer moves replaces it.

Elapsed time accumulates from the first action to the final match independently of the countdown. Display seconds rounded up to hundredths. The v2 clock uses a separate time key so scene-start records remain intact until reset. It excludes pauses and includes time spent on hints and mismatches. Compare fractional seconds before display rounding. Only a faster win replaces a time record, independently of stars. Older saves gain their first time record on the next win for each level.

## Collection

COLLECTION opens from the map. BACKS shows a preview, availability and remaining stars. Compass is the default. Ocean Wave requires 15 stars, Deep Sea 35, Storm 60 and Golden Anchor 90. All face-down cards share the selected design. Earned designs persist without spending stars. BADGES shows the six port clears and two activity stamps. Each port adds a flag to the journal harbor. RECORDS groups five stops per page. Time and moves show independent matching records. Stop 8 also shows the two route ratings. Missing records show N/A.

Reset clears badges, earned backs, equipped selection, pages, stamps and gameplay progress. Preferences survive. See the [verification notes](STAGE11.md).

## Progress totals

Count each level's best stars once. A replay that raises a rating from two to three adds one star. Maximum stars equal the catalog size multiplied by three, currently 90. No separate totals are saved.

Completion percentage is the number of completed levels divided by the catalog size, multiplied by 100. Each level before the highest unlocked level counts as complete because unlocks are sequential. Missing star records contribute zero stars. The highest unlocked level counts as complete once it has a winning star rating. Unlocking level 30 alone gives 29 of 30 completions. Winning it gives 100% completion even with fewer than 90 stars.

## Current navigation

MainMenu shows PLAY at level 1 and CONTINUE after unlocking level 2. Both clear any pending level selection and open LevelMap. A win unlocks the next level up to level 30. The win panel shows the round result. CONTINUE and LEVEL MAP return to the map. When a new level opens, its lock shrinks, the path lights up and the ring pulses once. The final win shows GAME COMPLETE, total stars and a choice of LEVEL MAP or MAIN MENU. A loss shows the level, pairs left, matches found, best matches and moves. RETRY immediately shuffles the same board with a fresh clock and hints. LEVEL MAP and BACK TO MENU remain available. LEVEL MAP focuses the attempted level and offers RETRY for that board. Previous wins, stars and unlocks are preserved.

LevelMap normally focuses the highest unlocked level within the scroll limits. A teal route connects unlocked levels. Gray segments lead to locked levels. Completed nodes show a check and their best stars. A double ring and the CURRENT marker identify the selected level, including a previously completed level selected for retry. After the final win the map focuses the last node, shows its check and hides the marker. Tapping an unlocked node opens its board or route choices without changing the highest unlocked level. PLAY and RETRY include the selected level number. LOGBOOK keeps its name when an unread invitation is available. NEW PAGE opens the invited entry and disappears after viewing it. Turning invitations off preserves access to the journal.

## Current navigation acceptance criteria

The [level map](Screenshots/SS7%20-%20Level%20Map.png) is available from both result panels. Keep the result panels for the round summary. Direct retry bypasses the map. The first valid navigation request wins.

| Event | Expected map behavior |
|---|---|
| First visit | Focus level 1. Show all 30 levels in order along a scrollable path. Lock levels 2 through 30. |
| Returning player | Focus the highest unlocked level. Show saved best stars, completed levels and locked nodes. Allow selection of any unlocked level. |
| First win at the current frontier | Save the result, reveal stars on the completed node, light the path and animate the next unlock. Focus the new level and offer PLAY. |
| Timeout | Offer direct retry or focus the attempted level on map return. Preserve all previous stars and unlocks. |
| Replay | Keep the selection separate from the highest unlocked level. Update only improved records. Do not repeat an unlock animation for an already open level. |
| Final win | Show completion and total stars out of 90. Return to the completed map with replay and menu access. Never unlock level 31 or automatically restart level 30. |
| Return from Settings | The back arrow restores the source screen, including map scroll position and retry selection. BACK TO MENU always opens MainMenu. After reset, focus level 1 and clear previous results. |

Opening level 15 and completing it are separate milestones. A saved win on level 15 unlocks level 16 and retains the first voyage seal. For example, with level 10 unlocked, replaying level 3 must leave levels 1 through 10 available even after a restart.

The win panel shows personal records. The map also provides access through COLLECTION and RECORDS. Reset and quit confirmations name the action and offer CANCEL. Reset warns that progress cannot be recovered.

## Planned release requirements

The launch goal is a complete, replayable sea voyage. Target 30 stops in three regions, with a complete 15-stop edition if additional levels do not pass playtests. The shared catalog determines the last stop. Each edition has its own ending, rewards and completion totals. A longer catalog preserves earned items and completed voyages.

| Area | Acceptance for V1.0 |
|---|---|
| Core play | Teach one rule at a time. Test first-action timing, immediate retry and a capped Tidal Rush streak. All boards must be finishable without bonuses. |
| Variety | Combine search, position memory, orientation and planning. Offer Lighthouse Echo and Chart the Channel as optional, replayable activities. Test a route fork that lets either activity advance the voyage. Keep a matching path available. |
| Discovery | Mira's optional encounters lead to an offline logbook. Distinguish fiction from verified science and history. Every factual entry includes a source. |
| Progress | Show records and next goals. Grant permanent badges and earned card backs once. Preserve them across catalog growth. |
| Player trust | Free offline campaign, no forced account, no ads or live purchases. No expiring earned items or penalties for missing a day. |
| Presentation | Respect safe areas, reduced motion, sound and haptic preferences. A player can finish using visual cues alone. |

V1.1 candidates include daily charts, Harbor Shift and a permanent cosmetic pack found only in the collection. See [commercial safeguards](VOYAGE.md#commercial-safeguards). V2.0 explores untimed and endless play. These remain subject to playtest results.

## Validation

- Verify every board in the release catalog on a real iOS device, including touch targets, safe areas and the current 21-pair board. A Mac or cloud build service is needed for the iOS build.
- Playtest the [candidate budgets](BALANCE.md), the star thresholds and hint allowances. Verify that players can distinguish the rotated directional symbols on small screens.
- Verify save retention across restarts, losses, replays and the final win. Confirm that an intentional reset clears progress.
- Keep level authoring repeatable. The shared [level catalog](../Assets/Resources/LevelCatalog.asset) defines the order and upper limit for gameplay and progress.
- Follow the [brand guide](BRAND.md) for typography, color, motion and audio direction.
