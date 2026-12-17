# HAERIN · NewJeans v4 (fan-made, unofficial)

Cute mint-green WPF (.NET 8) Windows optimization suite: checkerboard theme, animated sparkles, your own photos in polaroid frames, Thai/English UI and system-tray mode.

Pages: Dashboard · PC Tweaks (10) · Network (5) · System Tools (9 + Junk Scanner) · Games (FiveM, Valorant, CS2, Minecraft, Roblox, Fortnite, Apex, LoL, Overwatch 2 + your own .exe) ·
Boost (close background apps, startup manager) · Profiles · Before/After Report · Hardware · Settings.

## Build
GitHub Actions (.github/workflows/build.yml) builds `HAERIN NewJeans.exe` (self-contained, win-x64, single file).
Or on Windows with the .NET 8 SDK: run `build.bat`.

## Safety
- Requires Administrator rights.
- Original values are saved to `%AppData%\XoneUncrownedKings\state.json` before any registry change.
- Every card has Revert; Settings > Restore defaults reverts everything.
- One-time actions (cleaning, network reset) cannot be reverted.
- Not included on purpose: disabling UAC, Defender, CPU vulnerability mitigations.

## Pop-up notifications
Every button reports its result with an animated toast (top right): a spinner while it works, then a check mark (success), a shake (error) or a warning. Batch actions show live progress ("7/22: ...") and lock the page until they finish.

## Health Check
The Health page reads the real values from this PC and compares them with what each active tweak should have set, so a setting reset by Windows Update shows as RESET with a one-click re-apply. A silent check also runs a few seconds after start-up.

## Sound effects
Every button, switch and menu item plays a small sound, and finished actions play a success / warning / error jingle. Choose the style (cute music-box bells or 8-bit chiptune), the volume, or turn it off in Settings > Sound effects. The sounds are synthesized in code (`Sfx.cs`, tuned in `SfxData.cs`), so there are no audio files in the project.

## Startup
An animated splash (rising pastel waves, a heart-framed photo or cat face, bubble HAERIN letters) loads the app's data while it plays. Turn it off in Settings > Intro animation. It is skipped when the app starts minimized at sign-in.

## Theme and your photos
The whole app uses a pastel mint-green theme (checkerboard background, rounded cards, lime buttons) with original sticker artwork (daisies, hearts, stars, clovers, a kitty doodle). Settings > Your photos lets you add your own JPG/PNG pictures: they float in polaroid frames on the Dashboard banner and appear inside a heart on the loading screen. Photos are copied to %AppData%\XoneUncrownedKings\photos on your PC only; they are never part of the project or uploaded.

## Banner animation
The Dashboard banner plays an animated pastel artwork (`Assets/hero.gif`, made for this app). Settings > Banner animation lets you choose your own anime GIF or MP4/WMV video (copied to %AppData%, never uploaded) or switch back to the built-in animated / static art. Prefer MP4 (H.264) for long or colourful clips; GIFs over 40 MB are refused.

## Customising
- Hero art: replace `Assets/hero.png` (about 1500x400) and rebuild.
- Background: Settings > Background (particles / still / your own MP4 or WMV video).
- Language: Settings > Language. Translations live in `Loc.cs`.
