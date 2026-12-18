# 12.5.3 Main menu

| Previous menu | Moving light | Reduced motion |
| --- | --- | --- |
| ![Before](../Controls/MainMenu.png) | ![Animated menu frame](MainMenu.png) | ![Still menu](Still.png) |

The new painting keeps the original 941 × 1672 resolution. A higher resolution source remains outstanding. The menu uses a separate sprite so the other scenes keep their original art.

MenuHarbor draws the beam and water highlights on a non-interactive child of Background. It replaces the decorative bottom lines on this screen. The logo moves up to five canvas units from its resting position. The animation updates at most 30 times per second.

## Editor checks

- Compared 941 × 1672 Play mode captures to the previous menu and SS1. The progress line and the existing button layout remain in place.
- Checked background coverage in 1080 × 2400, 1536 × 2048 and 1080 × 1920 layout rectangles. The lens stayed at 86% from the left and 29% from the top.
- Verified pointer raycasts and clicks for Play, Settings, Quit and No. Play opened LevelMap and Settings opened Settings. The confirmation was dismissed after the panel appeared.
- Two captures 1.5 seconds apart with reduced motion enabled had identical SHA-256 hashes. The original preference was restored.
- Physical devices and the full gameplay flow were outside this menu check.
