# NEON REELS - QA report

Prepared 2026-12-16. **The project has not yet been compiled, played or built in a Unity Editor.** This report separates checks that have actually run from Unity-specific checks that remain outstanding.

## 1. Checks actually executed

| Check | Tool | Result | Evidence |
|---|---|---|---|
| Game rules, payouts, all 64 symbol outcomes, score deduction, insufficient points, exception safety, reset, simulations, reel-strip maths, layout constants and canvas-scaler fit rule | Mono mcs 6.8 + NUnit 2.6.4.0 runtime | **56 passed, 0 failed** | `docs/test-results/logic-test-results.xml`, `logic-test-console.txt` |
| Art coordinates against supplied PNGs | `tools/verify_art_layout.py` | **25/25 passed** | `docs/test-results/art-layout-verification.txt` |
| Unity-facing runtime, Editor and test code type-check against hand-written Unity API stubs | mcs + `tools/stubcheck` | Passed | `docs/test-results/stub-typecheck.txt` |
| Layout preview composited from supplied artwork | PIL preview script | Generated and visually inspected | `docs/images/layout-preview-*.png` |
| GitHub Actions | GitHub Actions | Latest available non-Unity checks passed | [Latest workflow run](https://github.com/parthalti/NeonReels/actions) |

The NUnit suite covers engine-independent C# only. The stub type-check is not a Unity compilation. Layout previews are generated composites, not screenshots of the running game.

## 2. Implementation work

The project includes three reels, randomized outcomes, matching-symbol win detection, configurable virtual-point payouts, score deduction, reset, insufficient-points handling, supplied artwork, staggered reel animations, lever interaction, win feedback and responsive canvas scaling.

Code is separated into game model, reel calculations, reel presentation, UI coordination, Editor scene/build tools and test assemblies. See the README for the design approach and project map.

## 3. Assignment requirements coverage

The employer's brief requests:
- A playable slot game using the supplied assets.
- Matching-symbol winning logic.
- Smooth reel animations.
- Clear and consistently aligned symbols.
- Randomized outcomes using an RNG.
- Defined winning combinations and simulated payouts.
- Clean OOP structure, meaningful names, comments and organized folders.
- A public GitHub repository containing the full Unity project.
- A WebGL build in the repository (example path: `Build/WebGL`).
- A README describing the game, WebGL run instructions, bonus features and development approach.
- Meaningful Git commit history.

The repository is public and includes the Unity project folders, source code, supplied artwork, tests, documentation and commit history. The README now documents the game, approach, bonus polish and how to create/run a WebGL build.

**Outstanding submission requirement:** the WebGL build is not yet present. The demo scene and Unity-generated metadata are produced when the project is first opened in Unity and are not yet committed. The actual Unity Editor compile, scene execution, EditMode/PlayMode tests and WebGL build remain unverified.

The brief does not prescribe exact starting points, spin cost or payout amounts. The values documented in the README are the prototype's chosen demo values and are centralized for tuning.

## 4. Outstanding verification

1. Open with Unity 2022.3.62f1 and resolve any import or compilation errors.
2. Run **Neon Reels -> Build Demo Scene**, open the generated scene and inspect the Console.
3. Play the game and check spin, lever, each win type, non-winning combinations, score deduction, insufficient points and reset.
4. Run Unity Test Runner EditMode and PlayMode suites.
5. Build WebGL with the WebGL Build Support module.
6. Include the resulting build in the repository under the requested `Build/WebGL` folder (or document the actual output path), and commit generated scene and metadata files.
7. Test the WebGL build through a local HTTP server or suitable static host.

## 5. CI details

The latest GitHub Actions run completed successfully for the available checks: engine-independent logic tests, stub-based type-check and artwork-layout verification. The workflow's Unity job was **skipped** because Unity licence credentials are not configured. A skipped job is not evidence of a successful Unity compile, runtime test or WebGL build.

## 6. Design note

The prototype uses four equally likely symbols per reel. The payout constants are demo choices rather than values mandated by the brief. They can be tuned in `SlotGameModel.cs` without changing the reel presentation code.
