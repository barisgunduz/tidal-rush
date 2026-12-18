# 12.5.4 Gameplay

| Previous | Opening deal | Correct pair and miss |
| --- | --- | --- |
| ![Previous](../Readability/AfterMainGame.png) | ![Opening deal](Board1.png) | ![Match and miss](Pair4.png) |

| Corrected pair | Last five seconds | Level 30 |
| --- | --- | --- |
| ![Two matches](Correct4.png) | ![Urgent](Urgent4.png) | ![42 cards](Board30.png) |

## Layout

The HUD uses 68 units for the timer, 54 for the level and 44 for moves and matches. The two divider fills track whole seconds remaining, including Rush bonuses. Practice keeps the anchor and divider without countdown fills.

Card height is 1.18 times the width on square and wide grids. Grids with more rows than columns use 1.02 to keep touch targets wider. Each collider matches the paper and stays still through the flip. Both faces preserve the original symbol proportions. Matches retain a teal rim and a check. Misses show a cross until the cards turn back.

## Verification

Compared Play mode captures at 941 × 1672 against SS2 and SS3. Checked card center hits on 16 and 42 card boards. Exercised flips through GameManager, mismatch recovery, matching the same card after a miss, countdown, timeout, retry, hint, pause, resume, victory and return to the map. Button checks used UI raycasts. Practice showed FREE with eight cards and no timer fill. The test used isolated progress. No physical device run was performed.
