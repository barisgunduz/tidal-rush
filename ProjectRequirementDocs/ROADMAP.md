# Tidal Rush delivery roadmap

This is the active plan from stage 6 onward. [Backlog](BACKLOG.md) records what runs today. [PRD](PRD.md) describes the shipped-to-repository rules and [Voyage design](VOYAGE.md) defines the proposed changes. The [original review](codex-analysis.md) preserves the completed stages 1 through 5 and earlier ideas. The new numbering replaces its open checklist.

**The 30-level build includes the [Stage 12.5 interface updates](Stage12/README.md).** See the [audio inventory and checks](AUDIO.md) for source files and remaining hardware tests. See the [visual review](Stage8/README.md) for Editor captures, measured frame intervals and device limitations. [Evidence and remaining tests](BALANCE.md) distinguish scripted checks from human observations. Player feedback on Rush and the encounter is still needed before accepting the design. Physical touchscreen checks also remain open.

## Release choices

| Milestone | What a player gets | Decision |
|---|---|---|
| First playtest | A fair ten-level route, fast retry, one Rush experiment and one optional encounter | Test the rhythm before commissioning a second region |
| V1.0 | A complete voyage with a finale, two distinct side games, the sailor, an offline logbook, earned cosmetics and records | Target 30 levels. Ship 15 if the second half adds repetition or delays testing. Both sizes need a satisfying ending |
| V1.1 | A daily chart, a third side game, more stories and an optional one-time cosmetic pack | Require stable saves and evidence players value returning and collecting |
| V2.0 | A relaxed voyage, an endless expedition and new waters | Choose expansion order from playtests. Evaluate cloud saves, Game Center and Android separately |

The first ten levels remain a test slice. The current catalog contains 30 levels. Preserve existing progress and unlocked content across upgrades.

## Stage 6. Fair rounds and fast retry

- [ ] 6.1 Collect human observations alongside the completed simulation baseline. Record time to first tap, pairs found, moves, mismatch waits, time left, hints, retries and exit point for levels 1, 5, 10, 11, 13 and 15. Use local test notes and fresh test saves. Separate first plays from replays.
- [x] 6.2 Test a timer that starts on the first card or hint. Compare two time budgets per board size using the [balance protocol](VOYAGE.md#balance-protocol). Teach rotation before testing speed.
- [x] 6.3 Add one-tap RETRY to failure. Keep LEVEL MAP and menu access. Exercise double taps, timeout during reveals and pause.
- [x] 6.4 Tune star thresholds and hints. Show a reason for the next star and compare personal records. Keep legacy bests.
- [ ] 6.5 Test on physical touch screens after the completed virtual touch passes. Repeat the hardest five boards. Do not require a lucky opening, Rush or paid help to finish.

## Stage 7. Tidal Rush and a first surprise

- [x] 7.1 Prototype the three-match streak, two-second bonus and cap. Track actual elapsed time separately.
- [x] 7.2a Compare the same simulated deals with and without Rush. Check pause, final pair, timeout and hints.
- [ ] 7.2b Have players explain the bonus and describe whether they enjoyed it. Decide whether to keep it.
- [x] 7.3 Prototype Mira's first buoy story and Lighthouse Echo after level 3. Include skip, reopen and a logbook stamp.
- [x] 7.4a Run through the first ten boards with the encounter enabled in Play Mode.
- [ ] 7.4b Observe players on the first ten levels. Ask what they remember, where they got stuck and what they would play again. Revise before expanding.

## Stage 8. Visual identity and interaction

- [x] 8.1 Review the board and HUD against SS2 and SS3. Improve card edges, contrast, spacing and touch feedback. Test timer digit stability before choosing a type treatment.
- [x] 8.2 Make turns, matches, mismatches, Rush and the last five seconds distinct without relying on color alone.
- [x] 8.3 Refine the menu, map, sailor portrait, logbook and reward previews using the existing palette and type.
- [x] 8.4 Animate results, records, route reveals, screen changes and subtle sea movement. Respect reduced motion. Keep controls usable during effects.
- [x] 8.5 Compare phone and tablet Game view captures with earlier builds. Check safe areas, readability and frame pacing.

## Stage 9. Sound and touch

- [x] 9.1 Source and document rights for card, result, UI, route, Rush and encounter sounds.
- [x] 9.2 Wire SFX, music and optional haptics. Keep settings independent and persistent. Lower music during short cues.
- [x] 9.3 Finish every activity muted and without vibration. Test rapid taps, pause, simulated app interruption and resume in Play Mode.

## Stage 10. Regions, encounters and replay

See the [stage 10 review](STAGE10.md) for Play Mode results and publication checks.

- [x] 10.1 Author the first 15 stops with stable IDs, alternating tasks and a complete ending. Build Chart the Channel as the second side game.
- [ ] 10.2 Optional map encounters, offline logbook, replay, sources and story preferences implemented. Complete independent publication review of copy, illustrations and future translations.
- [x] 10.3 Test the three regions, a skill recap at each boundary and a short recovery stop after each peak. Prototype an [alternate route](VOYAGE.md#a-different-way-through-a-stop) at stop 8. Verify separate records and a single star total. Reject levels differentiated only by a tighter timer.
- [x] 10.4 Expand to 30 only after the first route passes. Verify 15-to-30 upgrades, prior completion badges and rewards. Freeze the launch catalog before final balancing.

## Stage 11. Rewards and sustainable revenue

The [collection review](STAGE11.md) covers Editor checks. The [artist pack study](ARTIST_PACK_STUDY.md) is a concept only. Volunteer evidence and a V1.1 decision are pending.

- [x] 11.1 Expose best time, moves and stars. Add badges, earned card backs and a preview and equip screen.
- [x] 11.2 Verify one-time grants, offline play, resets, accessibility and duplicate protection. Keep every core activity free.
- [ ] 11.3 Test interest in a clearly marked concept preview with volunteers outside live play. No purchase prompts or live payments in V1.0.
- [ ] 11.4 Decide whether to build the V1.1 pack using the [commercial safeguards](VOYAGE.md#commercial-safeguards). No revenue experiment may change difficulty.

## Stage 12. First session and accessibility

See [screen review and observer sheet](STAGE12.md). Scripted checks passed for both preference configurations. Volunteer sessions remain open.

- [x] 12.1 Refine the first two taps, first mismatch and first Rush using contextual guidance. Let returning players bypass guidance.
- [x] 12.2 Teach each new rule in one practice example. Add a replayable help page and an encounters toggle.
- [ ] 12.3 Test with new and returning players, including players using reduced motion or sound off. Remove interruptions that obscure the next action.

### Stage 12.5. Interface review

- [x] 12.5.1 through 12.5.7. Update typography, controls, menu, gameplay, level map, round results, pause and settings.
- [x] 12.5.8.1 through 12.5.8.7. Review collection, records, journal, Mira, lessons, practice results, map navigation and confirmations.
- [x] 12.5.8.8. Record the [Standalone regression pass and remaining checks](Stage12/README.md).

## Stage 13. Validation and release decision

- [ ] 13.1 Test all authored boards on real iOS devices, including small screens and tablets. Check touch targets, thermal behavior, memory, pause and low frame rates.
- [ ] 13.2 Verify old saves, interrupted writes, reset, offline launch, retries, replays, final completion and a cold restart.
- [ ] 13.3 Run the [playtest review](VOYAGE.md#playtest-review). Resolve blocking defects, unreadable symbols and unfair progression. Cut optional scope before compromising the ending.

## Stage 14. Release

- [ ] 14.1 Confirm name, bundle ID, icon, splash, version, signing and Mac or cloud build access. Keep local development on Standalone until an iOS build is requested.
- [ ] 14.2 Run TestFlight, fix blockers and verify the release build on hardware. Review privacy, accessibility, asset rights, support and store disclosures against the actual build.
- [ ] 14.3 Capture real gameplay, write store copy, prepare release notes and submit after approval. Monitor feedback and crashes before adding content.

## After launch

- [ ] 15.1 V1.1 daily chart with a repeatable seed, free retries, no attendance penalties and accessible past challenges.
- [ ] 15.2 Add Harbor Shift, a new set of verified log entries and an overview of personal records. Finish the second 15 levels first if launch used the short route.
- [ ] 15.3 Pilot the optional cosmetic pack only if purchase restoration, refunds, offline use and pricing comprehension pass tests.
- [ ] 16.1 V2.0 prototype untimed exploration and endless expeditions with voluntary checkpoints. Retain the better experience first.
- [ ] 16.2 Evaluate new regions, cross-device progress, leaderboards and other platforms separately. Avoid tying core play to a network account.
