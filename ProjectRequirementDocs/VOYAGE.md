# A voyage worth returning to

Design proposal for [stages 6 through 16](ROADMAP.md). The [current build](PRD.md) still has 15 timed matching boards. The numbers below are starting points for tests. See the [stage 6 results](BALANCE.md) for current candidate settings.

## What a session feels like

A player leaves a quiet harbor, reads the sea and brings home a page of a voyage. A short visit can be one satisfying board. A longer visit might include tracing a channel, hearing about an old watch or returning to a favorite port for a better result.

The map is the home of discovery. Keep PLAY, RETRY and the next stop easy to find. Give one clear reward on the results screen. Put everything else in the logbook. No compulsory reading, login, energy meter or reward carousel.

### A first session

1. At the first buoy, a short example shows two matching symbols. The first real choice starts the clock. Leave the example available in Help.
2. After a miss, the two cards stay visible briefly. A single line explains that their positions stay fixed. Never run a tutorial over a live timer.
3. Three clean pairs bring a ripple across the board. The player sees the seconds earned. An early mistake only resets the streak.
4. After stop 3, a small lantern appears beside the route. Mira offers a short signal game. PLAY NEXT remains available. Skipping leaves the lantern in the logbook.
5. At the first port, the map gains a lighthouse and the player earns a new back. The player can equip it, continue, or close the app without losing anything.

## Route and variety

| Region | Full route | Short route | What changes | Finish |
|---|---|---|---|---|
| Calm Waters | 1 to 10 | 1 to 5 | Learn position memory, find a marked pair first for an optional distinction, then try a brief preview | Light the harbor beacon |
| Deep Current | 11 to 20 | 6 to 10 | Introduce half turns on a familiar board. Later add quarter turns and a route recall challenge | Recover the missing chart |
| Storm Tide | 21 to 30 | 11 to 15 | Mix orientation and larger boards with short recovery rounds. Allow practice before a new combination | Guide the ship home and complete the illustrated chart |

Region boundaries are narrative stops. They do not force a change in board size. Keep current board identities when migrating a save. Introduce rotations at the first actual rotated board. A region finale combines two familiar tasks with a checkpoint between them. The second task is an optional encore. Completing the main board awards its stars and opens the next route even if the player sails past the encore.

**Authoring rule.** A row in the catalog needs a goal, pair count, time budget, hint budget, orientation set, optional encounter and a reason to exist. Vary one major demand at a time. Avoid three consecutive stops with the same task and difficulty. After a peak, offer a shorter board. Never secretly shuffle revealed positions.

### First ten stops for the prototype

| Stop | Player action | Purpose or surprise |
|---|---|---|
| 1 | Match a familiar pair, then finish freely | Learn through touch with generous time |
| 2 | Remember two positions after a miss | Optional first hint and a visible retry |
| 3 | Build a clean streak | First lantern and Lighthouse Echo |
| 4 | Study a brief preview before the clock starts | Plan the first two moves |
| 5 | Find the marked anchor pair early | Optional search objective and a harbor stamp |
| 6 | Play a relaxed standard board | Introduce personal best comparisons |
| 7 | Use a preview to find a marked symbol | Mira offers a chart fragment |
| 8 | Recall a route through buoys | Optional Chart the Channel beside a regular board |
| 9 | Choose a practice run or a timed attempt | Learn the next finale without losing progress |
| 10 | Combine planning and streaks on familiar cards | Beacon finale, reward and a glimpse of the next region |

A marked pair must exist in the deal. Select it from the dealt identities. Failure of a secondary objective never cancels a win. Practice is free and unranked, with no stars or persistent records. On a short release, adapt the finale to stops 5, 10 and 15 and preserve one ending per region.

### A different way through a stop

At selected forks, let the player make real route progress without flipping a single card. Prototype the first fork at stop 8 after testing the optional version. The chart route and the matching route lead to the same next harbor. Show the task, length and rewards before the choice. Players can change routes after a failed attempt. Keep both paths available for replay.

| Route | One star | Two stars | Three stars |
|---|---|---|---|
| Matching | Finish the board | Meet the tested efficiency target | Meet both efficiency and time targets |
| Chart the Channel | Reach the harbor | Use at most one extra preview | Finish without an extra preview or a wrong turn |
| Lighthouse Echo | Complete the pattern | Use at most one replay | Complete on the first uninterrupted attempt |

Accessibility settings and the initial example never count as assistance. Score each activity independently. The stop contributes the highest star rating earned on any route, never the sum. Save each activity's records separately. Winning a signal game must not create a perfect matching record. Before enabling forks, replace the assumption that every unlocked successor proves a matching win for new saves. Preserve this inference for legacy boards only. Test switching routes, replaying both, upgrading, restoring and resetting.

If alternate routes prove too costly for launch, keep both games freely playable from the logbook and ship the fork in V1.1. Preserve the encounter IDs and migrate earned stamps.

## Balance protocol

The stage 5 final board needed at least 42 taps in 15 seconds. In an exploratory simulation the median was 66 taps including 12 misses. The model remembered every seen card, took 0.25 seconds per tap and waited 0.7 seconds after each miss in place of the normal next tap interval. That gives about 21.9 seconds. This is a design warning. It cannot predict human completion rates.

| Pairs | Starting budgets to compare | Target experience |
|---|---|---|
| 8 | 60 or 50 seconds for learning, 35 or 28 for later boards | Read, learn and improve |
| 10 to 12 | 45 or 55 seconds | Learn orientation without a time cliff |
| 15 to 18 | 60 or 75 seconds | Scan and plan |
| 21 | 80 or 95 seconds | A demanding but finishable finale |

Test matched layouts in alternating order with different players. Separate the first attempt, learned layout and new deal. Adjust by board and observed misses. Shorten boards if scanning becomes tedious. Respect the 15-second minimum. Keep a short sprint as an optional challenge.

- Start timing on the first card or hint. A preview ends before ranked input begins. Pause and app suspension freeze all clocks and reveals.
- A failed attempt offers immediate RETRY on a fresh shuffle, LEVEL MAP and menu access. Preserve the attempted board through navigation. Allow unlimited retries.
- First test the existing star formula against a board-specific move target and time target derived from successful runs. A win always earns a star. Show the next reachable improvement, such as “Two fewer moves”. Never lower earned stars.
- Keep active elapsed time independent of bonus seconds. For records and time efficiency use actual active seconds and clamp the time ratio to 0 through 1. Never infer elapsed time by subtracting a boosted countdown. Use a rules version when comparing new times with legacy records.
- Offer a free practice suggestion after repeated failures. Do not lower the ranked difficulty silently. No purchase, ad or attendance reward can extend a ranked run.

### Tidal Rush

Prototype one charge per consecutive correct pair. At three, add two seconds, clear the meter and show “+2s” with a brief teal wave. Cap bonuses at two per board. A miss or hint clears the partial streak. The pair shown by a hint cannot earn charge that round. Pause preserves the meter. A matched final pair completes immediately without a bonus delay. Once timeout has fired no late match can revive a run.

Test input at the timer boundary, no charge from repeated taps, a bonus crossing the five-second warning, an assisted pair, two bonuses, a third streak and retry reset. If players focus on the meter instead of the board, simplify it.

## Surprise games

These use other ways of thinking. Give each a short interactive example, replay, pause and exit. Target 15 to 40 seconds. No lives, leaderboards, mandatory success or paid attempts. Each first completion leaves one illustration in the logbook. Replay can improve a personal best.

| Activity | What the player sees and does | How it changes |
|---|---|---|
| Lighthouse Echo | Three uniquely shaped lanterns flash in sequence. Tap their shapes in order. A mistake replays the pattern at a slower pace on request | Grow from three signals to six. Use numbers and outlines as well as sound. Reduced motion uses a steady highlight |
| Chart the Channel | A safe path appears across a small chart, then fades. Connect neighboring buoys from the ship to the harbor | Add a bend or a fork. Let players retrace the last step or request another preview. Support taps instead of dragging |
| Harbor Shift, V1.1 | Read two cargo clues and place three pictured crates at separate docks. Check the arrangement when ready | Add a fourth dock or a new constraint. Validate a unique solution before publishing. Provide pictorial clues and unlimited corrections |

An encounter appears only after a first clear at an authored stop. Keep at least two regular clears between new invitations. Do not interrupt a loss, retry, purchase, tutorial or timed round. Offer at most one invitation at once. Unopened entries stay on the map. A replay never forces a repeat. Turning encounters off hides prompts while retaining logbook access.

## Mira and the ship's log

Mira is a fictional sailor who repairs harbor lights and collects unfinished charts. She notices details and asks small questions. Her own journey provides the thread. She leaves the harbor with a broken lantern, discovers why the chart has a blank corner, then finds a light kept burning for her return. At the final dock, assemble the player's illustrations into a keepsake chart. Leave silhouettes for optional discoveries and let players collect them later.

**Example encounter.** A lantern flickers beside stop 3. Mira says “My lamp works again. Can you send the harbor its signal?” The player chooses TRY SIGNAL or SAIL ON. The signal is a fictional memory pattern. The player can open a sourced note about the sea later. No quiz blocks progress.

| Entry | Kind | Draft text | Connection |
|---|---|---|---|
| The wet step | Ocean science | “Yesterday the water covered this step. Today it's dry. The Moon and Sun both help pull our tides.” | Show the same pier at two tide heights. [NOAA, What are tides?](https://oceanservice.noaa.gov/facts/tides.html) |
| A watch at sea | Maritime history | “In 1761 William Harrison took his father's H4 watch to sea. It helped him predict an earlier sighting of Madeira than the crew expected.” | A watch illustration opens a route memory game. [Royal Museums Greenwich, Harrison's timekeepers](https://www.rmg.co.uk/stories/time/harrisons-clocks-longitude-problem) |
| The spare wick | Original fiction | “I nearly threw away that last bit of wick. Tonight it lit the way for a boat smaller than ours.” | Add a tiny fishing boat to the returning harbor scene |

Keep the first line short, with optional expansion and no auto-dismiss. SHOW LATER saves the entry. Let players reopen collected pages offline by region, topic and type. Clearly label FACT, HISTORY and TALE. Never attribute fictional dialogue to a real person. No real-world navigation instructions.

For each entry store a stable ID, locale, type, region, stop, short and expanded copy, source title and URL for facts, review date, reviewer, artwork rights, accessibility text, optional activity ID and reward ID. Require an editorial review before publication. Check dates, names and context against a museum, archive or scientific institution. Retain the citation in the log. Replace uncertain claims with clearly labeled fiction or omit them. Plan a launch set of at least two entries per region across ocean science, shipboard life and history.

## Rewards and long-term play

Stars are permanent best results. Never spend them. Use fixed unlocks with visible requirements and a preview. Each back changes the face-down design uniformly across the board. Check identical outlines, contrast and visibility on small cards. A theme must never reveal a match.

| Back | 30 levels, 90 stars | 15 levels, 45 stars |
|---|---:|---:|
| Compass | Start | Start |
| Ocean Wave | 15 | 8 |
| Deep Sea | 35 | 18 |
| Storm | 60 | 30 |
| Golden Anchor | 90 | 45 |

A region clear grants a badge and a permanent harbor detail. An encounter grants an illustration. A better run shows one relevant record. No currencies, repeated reward popups, random chests or daily attendance penalties. If Golden Anchor is too demanding, add a permanent mastery route through side games before launch.

After the finale, offer the next missing page, a personal record to beat or a free replay. In V1.1 rotate a daily chart between matching, signals and route recall. Use a stable date, seed and rules version for the same puzzle offline. Store completion by challenge ID. Missing a day costs nothing. Past charts stay accessible. Only add a new region if it changes a decision the player makes.

### Save and upgrade behavior

- Give boards, rules, rewards, activities and stories stable IDs. Map existing numeric keys to the original 15 boards. Never reinterpret an old score as a different board. Preserve the highest unlocked level and independent best records.
- On a 15-to-30 upgrade keep earned backs, the first voyage badge and all prior stars. A prior level 15 win unlocks 16. Merely unlocking 15 does not. Show the expanded total and explain new waters once. Grant missed eligible items once.
- Save an award before showing its animation. Reopening a page, reinstall restoration or resuming after interruption must not duplicate it. Track discovered, read, played and earned separately.
- Reset explains which gameplay records, earned items and discoveries will clear. Keep audio, accessibility preferences and purchased entitlements. Reapply the default back if the selected earned item is removed. Verify offline, cold restart and interrupted migration with test saves.

## Commercial safeguards

**V1.0.** Make the full voyage, logbook, all activities and earned backs free. No ad SDK, payment prompt, account gate or subscription. Observe whether players voluntarily revisit the collection before adding commerce.

**V1.1 proposal.** Put a quiet “Artist packs” link inside the collection. A player opens it to preview a named set of alternate card backs, a matching harbor sky and an optional logbook cover. One permanent purchase, one displayed local price, a complete contents list, an obvious close action and restore access. The free collection remains first. Mark paid content plainly. No red dots, disguised rewards, countdown offers, forced interstitials, paid hints, extra time or lost-streak recovery. No sales pitch after failure, on app launch or between boards.

Assess interest with voluntary concept tests. Pick a price only after players can explain what they keep and how to restore it. Verify cancel, pending, failure, duplicate transactions, refunds, restore on another device, offline use of owned items and reset. Hide purchasing if the store is unavailable. Do not block play. Review the current platform rules and privacy disclosures before enabling sales. If interest is low, improve the art or defer the pack.

Consider a later one-time themed expansion only if it adds original locations, a new activity and a self-contained story. Never remove existing free stops, charge for the original ending or require purchase for existing completion targets. Advertising is outside the current plan.

## Playtest review

Use local notes with consenting volunteers for the prototype. No external telemetry is required. Record the build, device, rules, board and attempt number. Separate simulation results from observed behavior.

| Question | First decision rule |
|---|---|
| Can someone start alone? | In an initial group of ten new players, aim for eight to complete the first board unaided. Watch where the other two hesitate |
| Is the final route fair? | Look for at least six of ten returning testers to finish each late board within five unassisted attempts. Review abandoned attempts and retry reasons separately |
| Does variety feel welcome? | Ask which activity players would choose again. If prompts interrupt momentum, reduce frequency. If a task is confusing, revise its example before adding variants |
| Is replay meaningful? | Invite a second session without a reward reminder. Note voluntary records, logbook revisits, side games and points of exit |
| Does the offer feel optional? | Every participant must find the free route and dismiss the offer. If anyone mistakes a purchase for required progression, stop the test and redesign |

These are small pilot decision rules, not population estimates. Record what changed and repeat the test. Do not approve release with a save-loss bug, a blocked free route or unreadable controls.
