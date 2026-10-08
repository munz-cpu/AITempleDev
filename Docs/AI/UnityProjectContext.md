# Unity project context

- Confirmed Unity version: 6000.6.3f1 (`ProjectSettings/ProjectVersion.txt`).
- Confirmed render pipeline: URP with a 2D scene template (`Packages/manifest.json`, `Assets/Settings/Scenes`).
- Confirmed packages: Input System, uGUI, Unity Test Framework. TextMesh Pro is available through Unity UI dependencies, but should be verified in the Editor.
- First-party gameplay code is under `Assets/Scripts/Temple`; `Assets/Welcome` is template content.
- Enabled startup scene: `Assets/Scenes/SampleScene.unity` (`ProjectSettings/EditorBuildSettings.asset`).
- Architecture: one scene controller, plain serializable models, local JSON history, separate Node proxy for Gemini. No pre-existing gameplay architecture was found.
- Testing: Unity Test Framework package present; no first-party tests found. Unity Editor connection unverified.
- Unknown: scene UI wiring, Animator trigger, deploy target and production server hosting.
- Inspected 2026-10-09. Git commit unavailable because this folder is not a Git repository.
