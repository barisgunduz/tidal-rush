# Collection review

Standalone Play Mode, 18 December 2026. All progress tests used the isolated Editor test prefix.

## Behavior and evidence

- [Back selection](Stage11/selected.png) and [locked preview](Stage11/locked.png). Checked every total from 1 to 90 against the four thresholds, rejected a locked selection and verified that equipping Ocean Wave left 16 stars after another Play Mode session. Replaying with fewer stars preserved the top reward. Removing the grant mask and reopening the summary restored earned designs from progress.
- [Badges](Stage11/badges.png). Each fifth stop gives a seal and pennant. Six completion checks passed. The lamp and buoys use existing Echo and Channel stamps. The harbor shows the earned illustrations offline.
- [Records](Stage11/records.png). A two-star chart and one-star match at stop 8 counted twice only in the separate route breakdown. The total counted two stars once. This synthetic save has no matching time or move record for that stop.
- [Ocean Wave board](Stage11/wave.png). The default compass keeps its original tint and size. Each design uses the existing project symbols. Golden Anchor uses the brand teal, as the palette reserves orange for urgency. All five designs showed a uniform emblem on all 42 cards of stop 30. Each scripted round paused, resumed and completed. Card position, orientation and scoring are independent of the back.
- [Reset confirmation](Stage11/resetNew11.png). Raycast clicks opened the warning and confirmed reset. The test save lost its stars and earned back and returned to Compass. Preferences use separate keys.
- Unity reported no errors. The Editor automation warning concerned modal dialogs. MainMenu loaded after reset. No changes to scenes, build target or player settings.

## Remaining checks

Check physical device contrast, touch targets, assistive technology, airplane mode and a full application restart before release. No volunteer observations or sales evidence have been collected. The [concept sheet](ARTIST_PACK_STUDY.md) stays outside the game.
