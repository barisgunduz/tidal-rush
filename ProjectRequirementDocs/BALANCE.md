# Stage 6 balance report

**Decision.** Keep the [candidate budgets](PRD.md#level-progression) for touch playtests. The first major difficulty spike in the original simulation occurs around levels 7 and 8. Level 10 remains the short sprint. Levels 11 and 13 have breathing room for a new rotation, a pre-clock explanation and one extra hint. Larger boards have longer budgets. Results below are synthetic. No player completion rate has been measured.

## Reproduce the comparison

Run `node Tools/round-balance.cjs` from the repository root using Node 20 or newer. The [script](../Tools/round-balance.cjs) uses seed 612345 with 1,000 deals per level per profile, or 45,000 deals. The original limits come from e323383. The candidate limits and pair counts come from the level assets. Each deal is evaluated against the old clock, two alternatives and the candidate. Old trials include a fixed initial delay. Alternative and candidate trials start on the first flip.

| Synthetic profile | Initial delay | Seconds per tap | Remembered positions |
|---|---:|---:|---:|
| First | 2 | 0.80 | 10 |
| Replay | 0.5 | 0.55 | 14 |
| Slow | 2 | 0.95 | 6 |

The model explores outside its recent memory and uses remembered pairs first. It forgets the oldest positions when full. After a miss the next input takes the greater of the tap interval and 0.7 seconds, plus 0.15 seconds to reorient. Each miss represents one mismatch wait. No hints, Rush, purchased assistance, auto-retries or early exits. Replay uses fresh deals and a faster profile. The simulation does not model visual confusion, touch accuracy, fatigue or actual learning. Star estimates mirror RoundRules and must be updated if those rules change.

### Baseline sample

Means for the first profile up to victory or timeout. Time left is averaged over wins only. Two seconds to first tap is an assumption. The script prints corresponding replay and slow runs.

| Level | Pairs found | Moves | Misses | Seconds left on wins | First wins | Replay wins |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 8.0 | 12.4 | 4.4 | 38.3 | 100% | 100% |
| 5 | 8.0 | 12.4 | 4.4 | 10.3 | 100% | 100% |
| 7 | 8.0 | 12.4 | 4.4 | 1.4 | 95.7% | 100% |
| 8 | 6.6 | 11.0 | 4.4 | 0.8 | 8.3% | 100% |
| 10 | 4.0 | 8.0 | 4.0 | None | 0% | 54.4% |
| 11 | 3.4 | 8.0 | 4.6 | None | 0% | 0% |
| 13 | 2.5 | 8.0 | 5.5 | None | 0% | 0% |
| 15 | 1.9 | 7.9 | 6.0 | None | 0% | 0% |

### Slow profile sensitivity

| Level | Seconds A / B | Wins A / B | Candidate seconds | Candidate wins |
|---|---|---|---:|---:|
| 1 | 50 / 60 | 100% / 100% | 60 | 100% |
| 10 | 28 / 35 | 97.1% / 100% | 28 | 97.1% |
| 11 | 45 / 55 | 99.9% / 100% | 45 | 99.9% |
| 12 | 45 / 55 | 84.1% / 99.0% | 50 | 94.7% |
| 13 | 60 / 75 | 62.9% / 97.7% | 65 | 83.9% |
| 14 | 60 / 75 | 4.2% / 49.1% | 75 | 49.1% |
| 15 | 80 / 95 | 9.3% / 41.9% | 95 | 41.9% |

The first and replay profiles cleared every candidate board in these trials. The slow profile still struggled on 14 and 15. Three stars on level 15 ranged from 0% for slow to 82.3% for first and 100% for replay. Treat these gaps as a reason to check symbol recognition, pacing and thresholds on real devices. If scanning 42 cards feels tedious, test a smaller finale before adding more time.

## Play Mode evidence

Unity Editor, Standalone, 941 × 1672. Test progress was restored and all 76 player progress fields were compared with the snapshot.

- Waiting before input and opening and closing Pause left the timer full. A hint started timing. Pausing during a reveal and simulating suspension during a mismatch preserved the wait. Resume continued it.
- Multiple result button events during one frame loaded one fresh board. Retrying level 1 with level 2 open preserved the selection. A level 13 hint timed out with zero moves. Direct retry reopened level 13 at 65 seconds. A mismatch at timeout counted as one attempt. LEVEL MAP returned to level 13 with RETRY selected.
- A virtual Input System touchscreen drove card centers through the gameplay input path twice on each of levels 11 through 15. All ten runs reached the win panel without hints. The harness knew the pairs. These runs verify input routing, not human difficulty. An initial background input test had a temporary routing error. The default input setting was restored and a fresh session passed without game errors.
- Checked all 45 threshold boundaries across 15 boards. A level 5 run with 17 moves earned one star and showed the 16-move target. An eight-move replay earned three and updated the record. A slower level 10 run earned two and showed the 19-second target.
- Verified separate legacy and first-action times, slower replay protection, star retention, reset and the final win route. Compared loss and win captures with SS5 and SS4. The loss panel retains map and menu below direct retry. The win panel reports elapsed time and moves alongside the next goal.

## Pending human evidence

No physical touchscreen was available to the Editor. No volunteer attempts were collected. Use the [observation sheet](BACKLOG.md#next-work) with separate test saves on the baseline and candidate builds. Alternate build order. Record first and replay attempts separately on 1, 5, 10, 11, 13 and 15. Repeat each of 11 through 15 on touch hardware, including a small phone. Check grip, target misses, orientation readability, pause, retry, app switching and cold restart. Review the [pilot criteria](VOYAGE.md#playtest-review) before accepting the balance.
