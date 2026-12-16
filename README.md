# NEON REELS - Unity slot-machine game

A single-player slot machine prototype built with Unity UI (uGUI) and C#, using the supplied JACKPOT cabinet artwork. It uses virtual points only; there is no real-money wagering, payment or cash-out functionality.

## Game overview

- Three animated reels with Seven, Cherries, Bell and BAR symbols.
- Spin button and clickable animated lever.
- Randomized reel outcomes, matching-symbol win detection and configurable virtual-point payouts.
- Score feedback, win animation, insufficient-points handling and New Game reset.
- Responsive canvas layout for different screen shapes.

### Demo rules

These are the prototype's chosen demo values; the assignment asks the developer to define clear payouts but does not prescribe these exact numbers.

| Rule | Demo value |
|---|---:|
| Starting balance | 100 points |
| Spin cost | 10 points |
| Three Sevens | +100 |
| Three Cherries | +60 |
| Three Bells | +40 |
| Three BARs | +25 |
| Other combinations | 0 |

Payout values and spin cost are centralized in `SlotGameModel.cs` for straightforward tuning.

## Approach and implementation

I separated game rules from presentation: `SlotGameModel` owns the balance, random outcomes and payout rules; `ReelStrip` handles reel-strip calculations; `ReelView` presents the animated reels; and `SlotGameUI` coordinates player input and feedback. An Editor scene builder creates the demo UI from the supplied artwork, while layout constants are kept separately and checked against the source images.

The implementation focuses on readable, focused C# components, predictable state changes, reusable layout logic and testable game rules. The project includes comments around key behaviour and tests for the engine-independent logic.

## Bonus / polish

- Staggered reel stops with easing and overshoot.
- Win pulse and payline feedback.
- Animated lever interaction.
- Score count-up and insufficient-points feedback.
- Responsive canvas scaling.
- Automated logic and artwork-layout checks.

## Open and run in Unity

See [Setup and Run](docs/SETUP_AND_RUN.md).

1. Open the repository root in Unity **2022.3.62f1** (or a compatible 2022.3 LTS patch).
2. Run **Neon Reels -> Build Demo Scene**.
3. Open the generated `Assets/NeonReels/Scenes/NeonReels.unity` scene and press Play.
4. Select **SPIN** or click the lever; **NEW GAME** resets the virtual-points balance.

The scene and Unity-generated `.meta` files are created on first setup and are not pre-generated in this repository. Commit generated metadata after opening the project if you continue development.

## Tests and verification

The latest GitHub Actions run is available [here](https://github.com/parthalti/NeonReels/actions). The engine-independent C# logic tests, Unity API-stub type-check and artwork-layout check passed.

**Important limitation:** this repository has not yet been compiled or run inside the Unity Editor. Unity EditMode/PlayMode tests and the requested WebGL build have not yet been produced. The Unity CI job is skipped unless Unity licence credentials are configured; a skipped job is not a passing Unity build. See [QA Report](docs/QA_REPORT.md) for exact verification details.

## WebGL build

The assignment requests a WebGL build in the repository (for example, `Build/WebGL`). Once Unity 2022.3.62f1 and WebGL Build Support are installed, use **Neon Reels -> Build -> WebGL**. The current build script writes output to `Builds/WebGL`. The generated WebGL output is not currently included because a Unity Editor build has not yet been run.

## Project structure

```
Assets/NeonReels/
  Art/       supplied game artwork
  Scripts/   game model, reel maths, reel view, UI controller, responsive layout
  Editor/    scene builder and build commands
  Tests/     EditMode and PlayMode test suites
Packages/    Unity package manifest
ProjectSettings/
docs/        QA report, setup guide, test evidence and layout previews
tools/       logic tests, stub type-check, art-layout verification
```

## Asset note

The artwork was supplied with the assignment archive. It is included here as part of the assignment project.
