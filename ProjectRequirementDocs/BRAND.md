# Brand and Visual Identity Document

## Game Title (working name)
Tidal Rush

## Positioning
A casual mobile memory game that feels tense and satisfying rather than childish. It should feel closer to a reflex arcade game in tone than to a kids matching app, even though the mechanic itself (flip two cards, find pairs) is simple and familiar to everyone.

## Name Rationale
Tidal Rush ties into a nautical visual language (waves, tides, timing) which mirrors the time pressure mechanic. Working name only, can change once the build exists and the feel is confirmed.

## Tone of Voice
- Direct and calm in UI copy, no exclamation heavy language
- Short instructions, no long onboarding text
- Slightly competitive in framing (best time, personal record) without being aggressive
- No slang, no forced humor, no filler words
- Avoid em dashes, en dashes and semicolons in prose.

## Color Palette

| Role | Color | Hex |
|------|-------|-----|
| Background (primary) | Deep navy | #0F1420 |
| Card back (default) | Muted slate blue | #1E2A45 |
| Card back (hover/active) | Lighter slate blue | #263352 |
| Accent (primary, success/match) | Teal | #4FD1C5 |
| Accent (secondary, urgency/warning) | Warm orange | #F6AD55 |
| Text (primary) | Off white | #E8ECF4 |
| Text (muted/secondary) | Cool gray | #8B93A7 |
| Success state | Deep teal green | #1C5F4F |
| Card face-up background | Cream / off-white | #DEDDDB |
| Card face-up icon tint | Deep navy | #102640 |

Usage rule: teal is the calm, positive color (matches, progress, confirm actions). Orange is reserved for urgency only (last 5 seconds of the timer, fail warnings). Do not use orange decoratively, it should always signal time pressure.

Face-down cards use the slate blue shades above. Face-up cards use a cream background and deep navy icons.

## Typography

Use TextMeshProUGUI with the existing [Manrope SDF assets](../Assets/Fonts/Manrope/) on all screens and shared buttons. The migration is complete across MainMenu, MainGame, Settings and both shared button prefabs.

| Role | Font asset |
|---|---|
| Headings and primary button labels | `Manrope-SemiBold SDF` |
| Body copy and supporting text | `Manrope-Regular SDF` |
| Gameplay countdown | `Manrope-SemiBold SDF` |

Use Manrope SemiBold at 68 units with 0.66 em fixed spacing for the gameplay clock. See the [gameplay comparisons](Stage12/Gameplay/README.md) and [earlier digit measurements](Stage8/README.md). Use 26 for gameplay captions, audio descriptions and toggle states, 27 for result captions and 32 for the live status line. Keep labels clear of the urgency marks and the Rush bonus.

Keep the paired time bars centered on the anchor. They follow the clock color and retreat towards the center. Practice keeps a static divider. Use a check for matched pairs and a cross for misses. Preserve the aspect ratio of the symbols at every rotation.

Use deep navy (#0F1420) for labels and icons over bright teal and orange fills. Keep off-white on slate. Shared button labels use 38 units with a 376 by 56 text area for longer actions. The button dimensions and hit areas stay unchanged.

## Iconography and Symbol Set
Default card symbol set follows a light nautical theme:
- Anchor
- Compass
- Wave
- Sailboat
- Shell
- Map
- Dolphin
- Lightning (used sparingly, represents speed/energy rather than the sea theme)

Symbols should be simple, single color line or flat icons, readable at small mobile card sizes (roughly 70 to 90 px). Avoid detailed illustration style, it will not read clearly at that scale.

Keep UI icons such as Settings, Quit, Pause, Hint and stars separate from the eight matching symbols. Both sets live in `Assets/Sprites/Icons`.

## Layout and Spacing System
This section defines fixed, reusable layout values so every screen is built to the same proportions instead of being re-derived by eye from a mockup each time. All values are expressed against the established reference canvas of 941 wide by 1672 tall, the same reference already used for Main Menu and Settings. Scale proportionally for any other resolution, never re-guess these ratios per screen.

Spacing scale (base unit 8px at reference scale, use these tokens instead of arbitrary numbers):
- XS: 8px
- S: 16px
- M: 24px
- L: 32px
- XL: 48px
- XXL: 64px

Buttons (established and validated on Main Menu, reused via the ButtonPrimaryTeal and ButtonSecondarySlate prefabs for every screen, never rebuilt from scratch):
- Standalone menu buttons (no panel directly above them, for example Main Menu's Play/Settings/Quit): width 630px (67 percent of canvas width), horizontal margin 155px each side
- Panel-adjacent buttons (buttons that sit directly beneath a bordered content panel, for example Settings' Back to Menu/Reset Progress/Quit beneath the AUDIO panel, or Level Complete's Continue and Level Failed's Retry/Back to Menu beneath their stat boxes): width 828px, matching the panel above them exactly, same 56px margin as the panel, so button and panel edges align
- Both sizes use a height of 115px and a corner radius of 24px. Bake the [630 and 828 variants](Stage12/Controls/README.md) separately with [the control renderer](../Tools/render-controls.cjs). Use Simple images at their authored size. Glow adds 28 units per side and shadow adds 12.
- Vertical gap between stacked buttons: S (16px)
- Icon and label positions inside the button scale proportionally with button width, not as fixed pixel offsets, so the wider panel-adjacent buttons do not look off-center compared to the narrower standalone ones

Bordered content panels (for example the Settings AUDIO panel, or any future stat box or grouped content panel):
- Width: 828px (88 percent of canvas width), horizontal margin from screen edge: 56px each side
- Use 828 × 350 art for the audio panel and 828 × 273 art for results. The corner radius is 24 units and the outline is two units wide.
- Internal padding: L (32px) on all four sides, top, bottom, left, and right equally
- Section header (for example "AUDIO") sits at the top-left of the internal padding area, immediately at the top padding boundary, not with extra empty space above it
- Gap between a section header and the divider line beneath it: S (16px)
- Gap between the divider line and the first content row: M (24px)
- Gap between subsequent content rows within the same panel: M (24px)
- Gap between the last content row and the panel's bottom edge: equal to the top padding, L (32px), never larger than the top padding, panels must feel vertically symmetric, not bottom-heavy with empty space

Vertical rhythm between major screen sections (for example between a panel and the button group beneath it, or between a title block and the content beneath it):
- Gap: XL (48px)

Start with these layout values and shared prefabs. Adjust composition for safe areas, accessibility and demonstrated usability improvements. Document deliberate changes to shared measurements here before applying them across screens.

## Collection, help and confirmations

Use the [Stage 12.5 captures](Stage12/README.md) for the secondary screens. Keep the lighthouse behind the content and darken the reading area. Use an underline for the current collection tab and a frame for the selected back. Keep IN USE visible on the equipped back even while another is selected.

The map uses a second 181-unit ring around the current node. Retain the 136-unit touch circle. Use 32 units for numbered PLAY and RETRY actions, reducing RETRY to 30 for two digits. Keep the title of LOGBOOK stable. Add NEW PAGE underneath when an invitation is available.

Use three rows of three lesson tiles. Each tile measures 264 by 192 units. Use 30-unit labels and 27 for Chart the Channel. Confirmation buttons reuse the source screen's slate artwork at 630 or 828 units. Use 38-unit action labels, teal for CANCEL and off-white for the named action. Allow the warning to wrap and inspect the rendered lines.

## Background and Logo Assets
Two illustration assets were produced externally (via AI design tools) and approved as the visual direction, both live under Assets/Art:
- Main Menu uses `Assets/Art/Backgrounds/bg_menu_harbor.png`. Keep the lens at 808, 483 pixels from the upper left of the 941 × 1672 painting. MenuHarbor draws the beam and reflections separately and keeps the lens in frame during cropping. Reduced motion holds the light, water and logo still.
- Level Complete and Level Failed retain `Assets/Art/Backgrounds/bg_lighthouse_scene.png` with its painted beam.
- Assets/Art/Logos/logo_wave.png: a standalone stylized teal wave mark, transparent background, used as a logo graphic above the "Tidal Rush" title on the Main Menu

Both assets are approved for these screens. Settings also uses the lighthouse background with a dark overlay.

## Voyage identity

Treat the approved screens as references for hierarchy and atmosphere. Preserve the existing palette, Manrope assets and shared controls. Document improvements using side-by-side captures at the same resolution. Check small screens and touch targets before accepting a change.

- Calm Waters uses the open horizon and a steady beacon. Deep Current brings the chart closer. Storm Tide adds distant weather and calmer intervals between peaks. Keep the board still during recall.
- Give Mira an original silhouette, a weathered lantern and a chart case. Her lines should sound like observations from a working sailor. Aim for one vivid detail and one invitation. Put longer history and sources in the logbook.
- Use FACT, HISTORY and TALE labels. Distinguish earned items from paid packs with explicit text. SAIL ON always remains clear beside an optional encounter.
- Use the current teal for the streak and keep orange for urgency. Support each cue with a shape, word or number. Never rely on flashing, sound or color alone.
- Reduced motion replaces moving water and camera sweeps with static states. A reward animation may never delay retry, navigation or pause. Keep alternate card backs uniform and equally legible.
- A collection preview shows exactly what changes. Avoid urgency badges, artificial scarcity, guilt and reminders to buy.

See the [voyage design](VOYAGE.md) for examples, story review and reward rules.

## App Icon Direction
Dark navy background, a single bold symbol (compass or anchor), teal accent line work, no text on the icon itself. Should read clearly at the smallest iOS icon size.

## Motion and Feel
- Card flip: fast, under half a second, no bounce or elastic easing, this is a speed game and animation should never slow the player down
- Match confirmation: brief teal glow or scale pulse, no more than 200ms
- Timer urgency: at 5 seconds remaining, timer text shifts to orange and can pulse gently, no jarring flash or shake

## Sound Direction

See the [audio inventory](AUDIO.md) for the original arrangements, cue sources and mix behavior.
- Card flip: short, soft click
- Match: short positive chime, teal in feeling (not a full melody, a single clean tone)
- Mismatch: neutral short tone, not punishing or negative in character
- Level complete: short upbeat stinger, under 2 seconds
- Timer urgency: optional subtle heartbeat or tick under the last 5 seconds, must be possible to mute independently from music

## Writing Style Rules for All Game Text and Documentation
- Use short sentences and avoid long dashes
- No exclamation point stacking, one is enough if used at all
- Keep UI microcopy under 6 words where possible ("Level Complete", "Try Again", "Best Time: 42s")
- All documentation and in game text in English
