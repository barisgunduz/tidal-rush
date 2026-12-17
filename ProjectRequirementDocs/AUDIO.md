# Stage 9 sound and touch

## Source and usage record

All 17 WAV files in [the audio directory](../Assets/Resources/Audio/) were synthesized for Tidal Rush by [render-audio.cjs](../Tools/render-audio.cjs). The source contains the note sequences, instrument envelopes, deterministic noise seed and mixing instructions. No sampled performances, imported melodies, external libraries or third-party audio packs were used. There is no third-party audio attribution or purchase record. Keep the generator and this inventory with the assets. This record does not set a public license for the repository.

Run `node Tools/render-audio.cjs --check` from the repository root to render in memory and compare every byte. Omit `--check` to regenerate the WAV files. The source format is 24 kHz, signed 16-bit PCM. Unity keeps the music compressed in memory. Effects are short mono files. Music is stereo and wraps sustained notes across the loop boundary.

| Files | Purpose |
|---|---|
| Harbor | 28.8 seconds of soft keys and filtered surf for the main menu |
| Chart | 24 seconds of lower melodic phrases for the map and logbook |
| Current | 20 seconds of rhythmic plucks under gameplay |
| Flip, Match, Miss, Hint | Card turn, clean pair, missed pair and a requested reveal |
| Rush, Tick | Rising wave on bonus and one quiet pulse per countdown second from five to one |
| Win, Loss | 1.72 second finish and 1.18 second descending response |
| Tap, Unlock | Buttons, switches and a newly available map stop |
| Lantern1, Lantern2, Lantern3, Stamp | Numbered signal notes and completion chord |

## Runtime

[VoyageAudio](../Assets/Scripts/VoyageAudio.cs) persists between scenes. Two looping sources crossfade on theme changes. Settings keeps the theme from its entry screen. Four effect sources separate taps, hints and ticks, lanterns and outcomes. Repeated clicks within 55 ms share the current click. Rush replaces the ordinary match cue. Results stop outstanding effects. Echo keeps the music low for the full activity.

Music and SFX default on. Vibration defaults off. Settings exposes all three preferences. Pause shares the audio preferences. Reset Progress preserves them. Haptics use the iOS impact generator on device and the system vibration call on Android. Desktop stays silent to touch. Matching, Rush, victory and the harbor stamp can trigger feedback. Consecutive impacts are separated by at least 120 ms.

## Verification

Standalone Play Mode at 941 x 1672. Scripted checks used known pairs and observed on-screen lantern numbers.

- Completed all 15 levels with music, effects and vibration disabled. The observer checked every source for unexpected playback. Completed Lighthouse Echo with one slow replay and verified the stamp. Mixer output was zero while muted.
- Raycasts changed the three switches independently. Values survived a Settings reload. Pause switches also affected the resumed round. Verified the original 65 saved values or absent keys after restoration.
- Observed one persistent manager, one listener and all three themes. A burst of 100 flip requests occupied one source. The music gain went from 0.36 to 0.14 during the victory cue and returned to 0.36. The journal used 0.08. Confirmed five warning cues, loss, retry, hint, miss, bonus and route unlock.
- Sent simulated application pause and resume callbacks during hint and lantern playback. The music stayed paused until manual resume. Actual OS interruption, device vibration, native iOS compilation, speaker balance, perceived loop seams and cold restart remain device checks. Keep development on Standalone until a device build is requested.
