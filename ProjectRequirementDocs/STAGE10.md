# Stage 10 route review

18 December 2026. Standalone Editor candidate.

## Catalog

The first passage keeps the fifteen original board slots, dimensions, clocks and numeric record keys. The return passage uses slots 16 through 30. Each passage visits Calm Waters, Deep Current and Storm Tide for five stops each. This preserves the original ending at 15. Treat the [level table](PRD.md#level-progression) and [authored IDs](../Assets/Scripts/VoyageRoute.cs) as the baseline for balancing. Never reorder slots or reuse IDs.

A highlighted pair comes from the current deal. Try it first, build a clean streak or avoid hints where prompted. Missing these goals never cancels a win. Stops 6, 11, 16, 21 and 26 offer a short four-pair practice after a port. Stops 9, 13, 15 and 30 offer full practice. A port seal follows from completing that stop. Its log entry remains available even if the map invitation is skipped.

## Content

The English pages are bundled with the game. Only opening a source link requires a connection. The three source notes were checked against [NOAA tides](https://oceanservice.noaa.gov/facts/tides.html), [Royal Museums Greenwich on H4](https://www.rmg.co.uk/stories/time/harrisons-clocks-longitude-problem) and [NOAA waves](https://oceanservice.noaa.gov/facts/wavesinocean.html). Other pages are original fiction. The harbor uses original geometry and the brand palette. Its lamp and buoys reflect the two stamps. There are no translated editions. Independent editorial approval remains open before publication.

## Editor checks

Progress checks used a separate Stage10.Test prefix. The first route passed with 45 stars before expansion. The expanded run reached 90 stars through all 30 boards. The scripted player grouped cards by symbol and rotation, waited through previews and returned to the map after each win. This measures functionality only.

Checks included hint, pause, mismatch, matching, unranked practice, timeout, retry, chart completion by UI raycasts, a chart-only unlock, a lower matching rating after a perfect chart, reset, and migration of a locked successor with and without a level 15 win. The migration retained stars and a perfect Echo record. No equippable card backs existed in the preceding build.

Still required for release are human timing and comprehension trials, device coverage, cold restart and interruption checks, and the stage 11 reward inventory. Keep the launch catalog at 30 while those checks are open.
