# NEON REELS — Setup and Run

## Requirements
- Unity Editor **2022.3.62f1** (the version recorded in `ProjectSettings/ProjectVersion.txt`).
- Unity Hub with the Editor installed.
- Include the **WebGL Build Support** module only if you intend to create a WebGL build.
- Windows, macOS or Linux desktop capable of running the Unity Editor.

## Open the project
1. Download or clone this repository: https://github.com/parthalti/NeonReels
2. In Unity Hub, choose **Add > Add project from disk**.
3. Select the repository's root folder (the folder containing `Assets`, `Packages` and `ProjectSettings`).
4. Open it with Unity 2022.3.62f1 and allow the first asset import to finish.

## Generate the demo scene
The scene is generated from the supplied artwork by an Editor menu command:
1. In the Unity Editor, select **Neon Reels > Build Demo Scene**.
2. Wait for the command to finish. It creates `Assets/NeonReels/Scenes/NeonReels.unity` and registers it in Build Settings.
3. Open that scene if it is not already open.
4. Press **Play** in the Editor.
5. Use **SPIN** or click the lever area to spin. **NEW GAME** resets the virtual-points balance.

The generated scene and Unity `.meta` files are created by the Editor on first setup and are not included as pre-generated files in this repository.

## Run tests
1. In Unity, open **Window > General > Test Runner**.
2. Run the **EditMode** tests first.
3. Run the **PlayMode** tests after the scene-builder setup has completed.

The Unity EditMode and PlayMode suites are included in the project, but they have **not yet been executed in a Unity Editor**. Do not treat the engine-free test result as a Unity Test Runner result.

## Build
To build WebGL, install the WebGL Build Support module, then use **Neon Reels > Build > WebGL**. The generated output is written under `Builds/WebGL`. A successful build has not yet been produced or verified for this repository.

## Verification status
The GitHub Actions workflow runs:
- Engine-independent C# logic tests using Mono/NUnit.
- A stub-based type-check of Unity-facing scripts (not a Unity compilation).
- Artwork/layout verification against the supplied PNGs.

The actual Unity test and WebGL jobs require Unity licence credentials configured as repository secrets. If those secrets are absent, those steps are skipped; a skipped Unity job is **not** evidence of a successful Unity build.

## Troubleshooting
- If Unity reports missing packages, open **Window > Package Manager** and allow package resolution to complete.
- If the generated scene is missing, run **Neon Reels > Build Demo Scene** again.
- If Unity reports a compile error, capture the complete first Console error and address it before running tests or building.
- Never commit Unity licence files, passwords, API keys or other credentials.
