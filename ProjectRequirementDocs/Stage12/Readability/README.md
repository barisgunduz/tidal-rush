# 12.5.1 Readability review

Standalone Editor at 941 × 1672. Both columns use the same view size and a separate test profile. Shuffles, finish times and animation frames vary across runs.

| Screen | Before | After |
|---|---|---|
| MainMenu | ![Before MainMenu](BeforeMainMenu.png) | ![After MainMenu](AfterMainMenu.png) |
| MainGame | ![Before MainGame](BeforeMainGame.png) | ![After MainGame](AfterMainGame.png) |
| Settings | ![Before Settings](BeforeSettings.png) | ![After Settings](AfterSettings.png) |
| Pause | ![Before Pause](BeforePause.png) | ![After Pause](AfterPause.png) |
| Win | ![Before Win](BeforeWin.png) | ![After Win](AfterWin.png) |
| Urgent | ![Before Urgent](BeforeUrgent.png) | ![After Urgent](AfterUrgent.png) |
| Loss | ![Before Loss](BeforeLoss.png) | ![After Loss](AfterLoss.png) |

## Findings

- The existing Manrope assets remain in use. [Brand measurements](../../BRAND.md#typography) describe the updated sizes. Dark ink replaces off-white on bright fills. Approximate contrast from sampled fill centers and nominal label colors rose from 1.58 to 9.86 on teal and from 1.87 to 8.33 on orange. These are source color estimates.
- RESET PROGRESS measured 356.61 units wide at 38. The new 376-unit label width fits it. The title, settings heading and result metrics gained vertical space without moving their centers. The tested labels fit their final bounds.
- Verified button centers by raycast, retry, hint, mismatch, pause, resume, matching, countdown, timeout, win, collection and badges. Map controls were shielded while Collection was open. PLAY returned to gameplay after closing it.
- Physical screen legibility and tablet checks remain open. The image sizes, artwork and motion pass are separate tasks.
