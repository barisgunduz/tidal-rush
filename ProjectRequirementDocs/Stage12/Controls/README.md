# 12.5.2 Button and panel review

Standalone Editor at 941 × 1672. The left column uses the typography pass. The right column adds the baked surfaces.

| Screen | Before | After |
|---|---|---|
| MainMenu | ![Before MainMenu](../Readability/AfterMainMenu.png) | ![After MainMenu](MainMenu.png) |
| Settings | ![Before Settings](../Readability/AfterSettings.png) | ![After Settings](Settings.png) |
| Pause | ![Before Pause](../Readability/AfterPause.png) | ![After Pause](Pause.png) |
| Win | ![Before Win](../Readability/AfterWin.png) | ![After Win](Win.png) |
| Loss | ![Before Loss](../Readability/AfterLoss.png) | ![After Loss](Loss.png) |

## Artwork

Run `node Tools/render-controls.cjs` from the repository root with Node 22 or later to reproduce the artwork. All panels and buttons use 24-unit corners. The shared prefabs store two sets of Simple sprites. The wide instances use the 828 set. [Settings help](Guide.png) switches back to the 630 set when cloning a button. The map retains its separate outlines.

## Checks

Reopened MainMenu, Settings and MainGame and checked 40 image layers. All matched their sprite sizes. Only the fill receives raycasts in each layered button. The audio background is 828 × 350 and both result backgrounds are 828 × 273. Unity imported the new wide artwork and panels as RGBA32 without mipmaps in the Standalone Editor.

Play Mode checks covered menu navigation, help, collection, pause, resume, matching, timeout, retry, hints and mismatches using an isolated save. The Unity console reported no errors and one automation warning. Device rendering and GPU memory still need validation. Unity wrote trailing spaces on empty prefab override values when saving the scenes. Keep the Editor output intact.
