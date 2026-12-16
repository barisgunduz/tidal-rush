# Tidal Rush product requirements

Tidal Rush is a portrait memory game for short mobile sessions. Players race the clock to match nautical symbols, unlock levels and improve their personal records. The first ten levels reduce the time limit. Later levels increase board size and introduce rotated symbols.

The project aims to deliver a polished iOS game and document a repeatable Unity workflow from setup through store submission. Android remains a possible later target. See the [README](../README.md) for Editor setup and the [backlog](BACKLOG.md) for implementation status.

## Current round rules

Cards scale as one grid inside the camera viewport and device safe area. Resizing preserves the current deal. Menu controls, gameplay controls and result panels stay inside the safe area. Backgrounds cover the full screen.

1. Start a round with shuffled, face-down cards and a running countdown. Tap or click two cards to make one move.
2. A pair must share both symbol and orientation. Matches remain visible. A mismatch locks input for 0.7 seconds before the cards turn back over.
3. A hint reveals a random face-down pair for 1.5 seconds without adding a move. The timer keeps running. Retry restores the level's full hint allowance.
4. Pause freezes the countdown, card animations, hint duration and mismatch delay. It blocks card selection. Resume continues from the same point. The countdown turns orange and pulses during the final five seconds.
5. Match all pairs before time runs out to win. A timeout ends the round without unlocking another level.

## Level progression

[Level assets](../Assets/ScriptableObjects/) define the level number, time limit and dimensions. [RoundRules](../Assets/Scripts/RoundRules.cs) supplies hint allowances. [CardDeck](../Assets/Scripts/CardDeck.cs) applies the rotations below to directional icons. The compass, shell and treasure map always stay upright. Board dimensions below are columns × rows. The time limit must never fall below 15 seconds.

| Level | Seconds | Board | Pairs | Hints | Allowed rotations |
|---:|---:|---|---:|---:|---|
| 1 | 60 | 4 × 4 | 8 | 3 | 0° |
| 2 | 50 | 4 × 4 | 8 | 3 | 0° |
| 3 | 45 | 4 × 4 | 8 | 3 | 0° |
| 4 | 38 | 4 × 4 | 8 | 2 | 0° |
| 5 | 32 | 4 × 4 | 8 | 2 | 0° |
| 6 | 27 | 4 × 4 | 8 | 2 | 0° |
| 7 | 23 | 4 × 4 | 8 | 1 | 0° |
| 8 | 20 | 4 × 4 | 8 | 1 | 0° |
| 9 | 17 | 4 × 4 | 8 | 1 | 0° |
| 10 | 15 | 4 × 4 | 8 | 0 | 0° |
| 11 | 15 | 4 × 5 | 10 | 0 | 0°, 180° |
| 12 | 15 | 4 × 6 | 12 | 0 | 0°, 180° |
| 13 | 15 | 5 × 6 | 15 | 0 | 0°, 90°, 180°, 270° |
| 14 | 15 | 6 × 6 | 18 | 0 | 0°, 90°, 180°, 270° |
| 15 | 15 | 6 × 7 | 21 | 0 | 0°, 90°, 180°, 270° |

## Stars and local progress

A win earns one to three stars. The score combines the fraction of time left with move efficiency.

`score = 0.4 × (seconds remaining / time limit) + 0.6 × (pairs / moves)`

| Winning score | Stars |
|---|---:|
| At least 0.75 | 3 |
| At least 0.45 and below 0.75 | 2 |
| Below 0.45 | 1 |

The result panel shows the current run's stars and remaining time. [ProgressData](../Assets/Scripts/ProgressData.cs) saves the highest unlocked level and three independent records per level in PlayerPrefs. An unfinished level stores its highest match count on timeout. A previous win implies the full pair count, including on older saves. Reset Progress returns the player to level 1 and clears stars, times, move and match records while preserving audio preferences.

Each win can improve the star rating, completion time or move count independently. Each two-card attempt counts as one move, including mismatches and the final match. Hints add no moves. The first win on a level with no move record sets the baseline. Only a win with fewer moves replaces it.

Elapsed time is the level time limit minus the remaining countdown at the final match. It excludes pauses and includes time spent on hints and mismatches. Compare fractional seconds before display rounding. Only a faster win replaces a time record, independently of stars. Older saves gain their first time record on the next win for each level.

## Progress totals

Count each level's best stars once. A replay that raises a rating from two to three adds one star. Maximum stars equal the catalog size multiplied by three, currently 45. No separate totals are saved.

Completion percentage is the number of completed levels divided by the catalog size, multiplied by 100. Each level before the highest unlocked level counts as complete because unlocks are sequential. Missing star records contribute zero stars. The highest unlocked level counts as complete once it has a winning star rating. Unlocking level 15 alone gives 14 of 15 completions. Winning it gives 100% completion even with fewer than 45 stars.

## Current navigation

MainMenu shows PLAY at level 1 and CONTINUE after unlocking level 2. Both clear any pending level selection and open LevelMap. A win unlocks the next level up to level 15. The win panel shows the round result. CONTINUE and LEVEL MAP return to the map. When a new level opens, its lock shrinks, the path lights up and the ring pulses once. The final win shows GAME COMPLETE, total stars and a choice of LEVEL MAP or MAIN MENU. A loss shows the level, pairs left, matches found, best matches and moves. It offers LEVEL MAP and BACK TO MENU. LEVEL MAP focuses the attempted level and offers RETRY for that board. Previous wins, stars and unlocks are preserved.

LevelMap normally focuses the highest unlocked level within the scroll limits. A teal route connects unlocked levels. Gray segments lead to locked levels. Completed nodes show a check and their best stars. A white ring and a teal CURRENT marker identify the selected level, including a previously completed level selected for retry. After the final win the map focuses the last node, shows its check and hides the marker. Tapping an unlocked node starts that board without changing the highest unlocked level. PLAY starts the highest unlocked board.

## Navigation acceptance criteria

The [level map](Screenshots/SS7%20-%20Level%20Map.png) is available from both result panels. Keep the result panels for the round summary. Show the player's position on the map before starting another board.

| Event | Expected map behavior |
|---|---|
| First visit | Focus level 1. Show all 15 levels in order along a scrollable path. Lock levels 2 through 15. |
| Returning player | Focus the highest unlocked level. Show saved best stars, completed levels and locked nodes. Allow selection of any unlocked level. |
| First win at the current frontier | Save the result, reveal stars on the completed node, light the path and animate the next unlock. Focus the new level and offer PLAY. |
| Timeout | Return to the attempted level and offer RETRY. Preserve all previous stars and unlocks. |
| Replay | Keep the selection separate from the highest unlocked level. Update only improved records. Do not repeat an unlock animation for an already open level. |
| Final win | Show completion and total stars out of 45. Return to the completed map with replay and menu access. Never unlock level 16 or automatically restart level 15. |
| Return from Settings | The back arrow restores the source screen, including map scroll position and retry selection. BACK TO MENU always opens MainMenu. After reset, focus level 1 and clear previous results. |

Opening level 15 and completing it are separate milestones. A saved win on level 15 establishes completion. For example, with level 10 unlocked, replaying level 3 must leave levels 1 through 10 available even after a restart.

The map will show personal best times, move counts and the progress totals above.

## Scope and validation

The first release focuses on one sequential mode, local progress, level selection and replay. Multiplayer, leaderboards, purchases, ads, daily events and unlockable themes remain outside the initial scope. Audio preferences and event hooks exist. Effects and music playback are planned separately.

- Verify all 15 boards on a real iOS device, including touch targets, safe areas and the final 21-pair board. A Mac or cloud build service is needed for the iOS build.
- Playtest the 15-second boards, the star thresholds and hint allowances. Verify that players can distinguish the rotated directional symbols on small screens.
- Verify save retention across restarts, losses, replays and the final win. Confirm that an intentional reset clears progress.
- Keep level authoring repeatable. The shared [level catalog](../Assets/Resources/LevelCatalog.asset) defines the order and upper limit for gameplay and progress.
- Follow the [brand guide](BRAND.md) for typography, color, motion and audio direction.
