# PresidentSimulator

Unity 6.6 (URP) game project. Game design lives in `Docs/GDD.md`.

## Design doc
- Read `Docs/GDD.md` before implementing gameplay features; follow decisions recorded there.
- When the design changes in conversation, update `Docs/GDD.md` (relevant section + a row in "Журнал решений" with the date).
- Items marked **TBD** are not decided yet — ask instead of inventing.
- Docs are written in Russian; code and identifiers in English.

## Code style — simple, modern, readable
- Simplest thing that works. No speculative abstractions, no frameworks (DI, ECS, reactive libs) unless a real need appears and is agreed.
- Modern Unity 6 C#: `Awaitable` for async flows, new Input System, `[SerializeField] private` fields instead of public fields, nullable-safe checks.
- Naming: PascalCase for types/methods/properties, `_camelCase` for private fields, one class per file, file name = class name.
- Namespace `PresidentSimulator.<Area>` (e.g. `PresidentSimulator.Economy`).
- Data-driven: countries, leaders, technologies, events = ScriptableObjects in `Assets/_Project/Data`, not hardcoded.
- Keep game rules in plain C# classes (no MonoBehaviour) so they can be unit-tested; MonoBehaviours only wire data to scene/UI.
- Small methods, early returns, no magic numbers/strings (use constants or ScriptableObject fields).
- No comments in code. Never.
- No `Find*` / `GetComponent` in `Update`; cache references.
- UI: uGUI (Canvas) + TextMeshPro, so every panel, button and map country is a GameObject in the Hierarchy. The world is 3D (globe, country meshes, flag pins) with the 2D Canvas on top. Prefabs live in `Assets/_Project/Prefabs`; all player-facing text is Russian, sentence case, never all caps; colours come from `Data/UI/UiPalette.asset`.
- Add EditMode tests (Unity Test Framework) for game rules (economy formulas, tech tree, diplomacy effects).
- After any code change, check the Unity console for compile errors and warnings and fix them before finishing.

## Project structure
```
Assets/_Project/
  Scripts/<Area>/   Data/   UI/   Art/   Audio/   Scenes/   Tests/
```
Third-party packs stay in their own folders outside `_Project`.

## Assets
- Visual target: clean, modern, polished — consistent palette and style across UI, map, icons and portraits.
- Every third-party asset must have its source and license recorded in `Docs/ASSETS.md` before use. Only CC0 / CC-BY / own / AI-generated-with-commercial-rights assets (game is a paid Steam release).

## Git
- Never add co-authorship or AI attribution to commits or PRs (no `Co-Authored-By`, no "Generated with Claude").
