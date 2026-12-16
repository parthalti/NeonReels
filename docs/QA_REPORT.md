# NEON REELS - QA report

Prepared 2026-12-16. **Headline: the project has NOT been compiled, played or built in a Unity Editor.**
Unity could not be installed in the preparation environment (the Unity download hosts are blocked by the sandbox's network
allow-list, and a Unity licence activation would be needed anyway). Nothing below claims otherwise.

## 1. What was actually executed

| Check | Tool | Result | Evidence |
|---|---|---|---|
| Game rules, payouts (all 4 symbols), all 64 outcomes, score deduction, insufficient points (0/5/9/10), exception safety, reset, 200 simulated games, reel-strip maths, layout constants, canvas-scaler fit rule | Mono `mcs` 6.8 + **NUnit 2.6.4.0 runtime** (Debian NUnit package) | **56 run, 0 failed** | `docs/test-results/logic-test-results.xml`, `logic-test-console.txt` |
| Art coordinates in `NeonReelsLayout.cs` vs the PNGs (3 windows, lever, symbols, reel-strip art) | `tools/verify_art_layout.py` | **25/25 pass** | `docs/test-results/art-layout-verification.txt` |
| Unity-facing code (runtime, Editor scripts, EditMode + PlayMode tests) type-checked against **hand-written API stubs** | `mcs` + `tools/stubcheck` | passes | `docs/test-results/stub-typecheck.txt` |
| Layout preview of the real art at the builder's coordinates | `tools/render_layout_preview.py` (PIL) | rendered, inspected by eye | `docs/images/layout-preview-*.png` |
| CI workflow YAML | PyYAML parse | parses (not executed on GitHub) | - |

Limits of the above: the NUnit tests cover only engine-free C#. The stub type-check proves my own code is internally consistent
and that I used the Unity APIs I *believe* exist with the signatures I *believe* they have; it is **not** a Unity compile.
The layout previews are PIL composites, **not screenshots of the running game**.

## 2. Defects found in the inherited project and what was changed

| # | Finding | Impact | Fix |
|---|---|---|---|
| 1 | `NeonReels.asmdef` and the Editor asmdef did not reference `UnityEngine.UI`, yet the scripts use `Image/Text/Button` | Compile errors on first import | Added `UnityEngine.UI` reference to runtime, Editor and test asmdefs |
| 2 | Scene builder used `Resources.GetBuiltinResource<Font>("Arial.ttf")` | Throws in Unity 2022.2+ (font renamed) | `LegacyRuntime.ttf` first, safe fallbacks |
| 3 | Test asmdef used legacy `optionalUnityReferences` with no `UnityEngine.TestRunner` / nunit / `UNITY_INCLUDE_TESTS` | Tests would not compile or be discovered reliably | Proper EditMode asmdef; new PlayMode asmdef |
| 4 | `Packages/manifest.json` lacked the `com.unity.modules.*` entries | Package/module resolution problems on a fresh project | Standard module set added |
| 5 | Scene had no camera | Game view warning "No cameras rendering"; undefined clear colour in builds | Camera added (solid dark colour) |
| 6 | Background image had `preserveAspect = true` while stretched | Letterbox bars on non-16:9 screens | Stretched, no aspect preservation |
| 7 | `CanvasScaler` 1920x1080 / match 0.5 | Content clipped on ultrawide, cramped on portrait | `ResponsiveCanvasScaler` picks fit-width / fit-height from the aspect ratio (tested rule) |
| 8 | `SlotGameModel.Spin()` deducted the cost before drawing symbols | A failing random source left the player charged | Draw first, mutate after (tested) |
| 9 | Reset created a new model; model had no `Reset()` | Not testable as a rule | `Reset()` added, UI uses it |
| 10 | Symbols just swapped sprite; 96 px symbol in a 210 px window; lever art unused | No animation, weak presentation | Masked scrolling reels, staggered stops with ease-out/overshoot, win pulse + payline flash, lever pull animation (clickable lever), score count-up, reset prompt when out of points |
| 11 | Score showed the post-payout balance only at the end; insufficient-points message was unreachable from the UI (button just disabled) | Weak feedback | Cost shown immediately; lever click on 0 points shows "NOT ENOUGH POINTS"; New Game button pulses |
| 12 | Texture import only configured when the builder menu ran; no mipmap/compression/mesh settings | Blurry or compressed UI art possible | `ConfigureArt()` sets Sprite, no mipmaps, uncompressed, FullRect, clamp, gamma; asserted by a test |
| 13 | CI ran only EditMode and had no build job; no batch build entry points | Nothing to produce a build | New CI with logic job (no licence) + licensed Unity job (EditMode, PlayMode, WebGL); `NeonReelsBuild` with GameCI-compatible `-customBuildPath` |
| 14 | ReelView's own startup fallback did not declare a per-reel initial symbol; the UI controller also reapplied the intended symbols, but the component was not self-describing | Startup configuration depended on the controller's initialization as well as the reel component | Added a serialized `initialSymbol` field, set it in the scene builder, and added an EditMode regression test for Seven / Cherries / Bell |

Verified-correct as inherited: the reel window coordinates in the original builder (-125/5/135) were right; symbol order
(7, cherries, bell, BAR) matches the enum.

## 3. Requirements coverage (brief NOT supplied)
The assignment brief was not in the ZIP. I implemented the generic requirements implied by the project and your checklist:
three reels, spin button, score, payouts for matches, deduction per spin, reset, insufficient-points handling, supplied art.
**Please compare against the employer's brief** - especially payout values, starting score, whether reset should also be
available mid-spin, and required Unity version - because those numbers are inherited demo values.

## 4. NOT verified (honest list)
1. Compilation in Unity (any version), including the asmdef reference names, `LegacyRuntime.ttf`, Test Framework 1.1.33 APIs.
2. Scene generation (`Neon Reels > Build Demo Scene`) - never executed; importer settings never applied.
3. Play Mode behaviour: animation feel and timing, mask clipping of the reels, lever click area, button states, WebGL canvas resizing.
4. Every Unity EditMode test (`SceneBuilderTests`) and every PlayMode test (`SlotGamePlayModeTests`) - written, type-checked against stubs, **never run**.
   `NoErrorsOrWarningsAreLoggedDuringNormalPlay` uses `LogAssert.NoUnexpectedReceived`, which fails on *any* log line; if Unity
   emits an unrelated message it may need loosening.
5. Console logs / warnings in Unity: none inspected.
6. Real screenshots of the running game and of Test Runner results: **none exist**.
7. WebGL or standalone build: **not produced**, nothing launched.
8. GitHub Actions was run once. The 56 pure-C# tests and stub type-check passed; the artwork job failed because `python3 -I` hid pip-installed packages from Python's isolated mode. The workflow was corrected to run the verifier without `-I`; a rerun of the corrected workflow is still required. The Unity test/build steps were skipped because no Unity licence secrets are configured. GameCI image availability for `2022.3.62f1` and licence activation are not confirmed.
9. The project was subsequently pushed successfully to the public repository `https://github.com/parthalti/NeonReels` on the `main` branch. The initial local QA preparation did not include this publishing step.
10. Generated `.meta` files do not exist yet (Unity creates them on first open); the scene is generated, not committed.
11. Follow-up review added a regression test for the serialized initial reel symbols. That new Unity-only test has not been run in the Unity Test Runner; the stub checker was extended to include the serialized enum property used by the test.

## 5. Things most likely to need a tweak on the first Unity open
* Exact asmdef reference to uGUI (`UnityEngine.UI`) - standard, but unverified here.
* `FindObjectOfType` produces an obsolescence *warning* on Unity 2023+/6 (fine on 2022.3).
* If the Test Runner shows a "domain reload"/scene-dirty prompt, save or discard the open scene before running EditMode tests
  (they rebuild and open `NeonReels.unity`).
* Win-feedback timings (1.6 s pulse, 0.8-1.6 s spin) are taste values.

## 6. Design note: return to player
Uniform symbols and the inherited payouts give 225/64 = 3.52 points back per 10 staked (35.2 %). In a 200,000-game simulation a player starting on 100 points
runs out after a median of 10 spins (mean 15, 90th percentile 26). Behaviour is correct to the stated rules; tune the constants if the brief wants a more generous game.

## 7. How to finish verification (about 10 minutes with Unity)
1. Open the project in Unity 2022.3 LTS, wait for import, check the Console is clean.
2. *Neon Reels -> Build Demo Scene*, open the scene, press Play, try: spin, lever, run out of points, New Game, New Game mid-spin.
3. Test Runner: run EditMode and PlayMode; export results (right-click -> *Export*), screenshot the Game view and the Test Runner.
4. *Neon Reels -> Build -> WebGL* (install the WebGL module first) and serve `Builds/WebGL` over HTTP.
5. Commit the generated `.meta` files.
