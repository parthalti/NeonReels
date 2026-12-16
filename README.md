# NEON REELS - Unity slot-machine game

A small single-player slot machine built with Unity UI (uGUI) and C#, using the supplied "JACKPOT" cabinet artwork.
Virtual points only: there is no real-money wagering, cash-out or payment functionality.

> **Verification status - please read.** The code in this repository has **not been compiled or run inside the Unity Editor**
> (no Unity install or licence was available where it was prepared). What *has* been run is listed in
> [`docs/QA_REPORT.md`](docs/QA_REPORT.md). Unity Test Runner results and the WebGL build have to be produced on a machine
> with Unity, or by the CI job in this repo once a Unity licence secret is added. Steps below.

## Rules
| | |
|---|---|
| Start | 100 points |
| Spin cost | 10 points (paid up front) |
| 3x Seven | +100 |
| 3x Cherries | +60 |
| 3x Bell | +40 |
| 3x BAR | +25 |
| Anything else | +0 |
| New Game | resets to 100 points (works at any time, also mid-spin) |
| Below 10 points | Spin is disabled; the lever and the model refuse with a "NOT ENOUGH POINTS" message; New Game pulses |

Symbols are drawn uniformly, so a win has probability 4/64 and the theoretical return is 225/64/10 = **35.2 %** per point staked
(see "Tuning" below). Payouts live in `SlotGameModel.cs`.

## Open and run (Unity)

For the step-by-step setup, see [Setup and Run](docs/SETUP_AND_RUN.md).
1. Install **Unity 2022.3 LTS** (project is pinned to `2022.3.62f1`; any 2022.3 LTS patch should open it).
2. Unity Hub -> *Add project from disk* -> select this folder. First import takes a minute and generates the `.meta` files.
3. Menu **Neon Reels -> Build Demo Scene** (generates `Assets/NeonReels/Scenes/NeonReels.unity`, sets the sprite import
   settings and registers the scene in Build Settings).
4. Open that scene and press **Play**. Click **SPIN**, or click the red lever on the right of the cabinet.

Please commit the generated `.meta` files after the first open so GUIDs stay stable for everyone.

## Tests
**In Unity** - *Window -> General -> Test Runner*: run **EditMode** (game rules, reel maths, layout constants, scene-builder
output, importer settings) and **PlayMode** (clicks the real buttons in the generated scene; every payout, non-match, score
deduction, lever, reset, reset-during-spin, insufficient points). Or headless:

```
Unity -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults TestResults/editmode.xml
Unity -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults TestResults/playmode.xml
```
(PlayMode needs a graphics-capable or virtual-display editor; omit `-nographics` for it.)

**Without Unity** - the engine-free logic (model, reel strip maths, layout constants) is plain C#, so it runs anywhere with Mono:
```
sudo apt-get install -y mono-mcs nunit-console libnunit-framework2.6.3-cil
./tools/run-logic-tests.sh            # 56 NUnit tests
./tools/stubcheck/check.sh            # type-checks the Unity-facing code against hand-written API stubs (NOT a Unity compile)
python3 -I tools/verify_art_layout.py # re-measures the PNGs and checks NeonReelsLayout.cs (needs pillow numpy scipy)
```

## Build
* **WebGL** (needs the WebGL Build Support module): menu *Neon Reels -> Build -> WebGL*, or
  `Unity -batchmode -quit -projectPath . -executeMethod NeonReels.EditorTools.NeonReelsBuild.BuildWebGL` -> `Builds/WebGL`.
  Compression is disabled so it can be served by any static host: `cd Builds/WebGL && python3 -m http.server 8080`.
* Standalone: `BuildWindows64`, `BuildLinux64`, `BuildMac` in the same class (or *Neon Reels -> Build*).

## CI (GitHub Actions, `.github/workflows/ci.yml`)
* `logic-tests` - always runs, needs no licence: Mono + NUnit logic tests, stub type-check, art-layout check.
* `unity` - GameCI EditMode + PlayMode tests and a WebGL build. It only runs when the repository secret `UNITY_LICENSE`
  (plus `UNITY_EMAIL` / `UNITY_PASSWORD`) exists; otherwise it prints a warning and is reported as skipped, never as passed.
  See the GameCI docs for obtaining a (free personal) activation licence. **Never commit licence files** - `.gitignore` blocks `*.ulf`/`*.alf`.

## Project layout
```
Assets/NeonReels/
  Art/        supplied artwork (unchanged)
  Scripts/    SlotGameModel (rules) - ReelStrip (scroll maths) - NeonReelsLayout (art-derived constants)
              ReelView (animated reel) - SlotGameUI (controller) - ResponsiveCanvasScaler
  Editor/     NeonReelsSceneBuilder (generates the scene) - NeonReelsBuild (batch builds)
  Tests/      EditMode/Logic (pure C#) - EditMode/Editor (Unity) - PlayMode
tools/        run-logic-tests.sh - stubcheck/ - verify_art_layout.py - render_layout_preview.py
docs/         QA_REPORT.md - images/ (layout previews, not Unity screenshots) - test-results/
```

### How the artwork is used
`slot-machine1` cabinet back -> `slot-machine2/3` lever (up / pulled) -> three masked reels (`slot-symbol1..4`) ->
payline -> `slot-machine4` front frame whose three windows are transparent -> HUD (`popup` score panel, `slot_machine_Middle_box`
buttons). Window rectangles (108x210 at x = 229/359/489, y = 246) were measured from the PNG alpha and are re-verified by
`tools/verify_art_layout.py`. `slot-machine5`, the button/arrow icon sheets, `Yes_No_Btn` and the reference `4tXlXs.gif` are
kept in `Art/` but not used by the game.

## Tuning
The theoretical return is ~35 %, so a default 100-point game typically ends after about 10 spins (median 10, mean 15 in simulation). If the brief asks for a friendlier game, change
the four `*Payout` constants (and/or `SpinCost`) in `SlotGameModel.cs`; tests reference those constants or the documented values
and will need the matching numbers updated.

## Asset note
Artwork came with the assignment archive. Confirm the employer's terms before publishing it in a public repository.
