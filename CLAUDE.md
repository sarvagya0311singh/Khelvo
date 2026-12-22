# Khelvo

One Android app with many short mini games. Offline, portrait, for players aged 13+.

- **Launch games:** Number Merge, Hand Cricket (vs CPU), Tower Stack, Dots and Boxes (vs CPU).
- **Later:** Brick Breaker, Fruit Slice, then more.
- **Later revenue:** ads, plus one "Remove Ads" purchase.
- **Status:** project setup only. No games, ads, purchases, analytics, login, coins or online features yet.

The owner is new to Unity. Explain things in simple words.

## Versions

- Unity **6000.7.0f1** (6.7 LTS). Do not change the version without asking.
- URP 17.7.0 (2D Renderer), Input System 6.7.0, uGUI with TextMeshPro 2.7.0, Test Framework 1.9.0, 2D Sprite 1.0.0.
- Unity Pipeline 1.2.0 lets the `unity` CLI control the Editor.
- Ask before adding or removing a package.

## Folders

The Git repository is this folder. The Unity project is the `Khelvo/` subfolder. Never create a second repository inside it.

Our files go in `Khelvo/Assets/_Khelvo/`:

| Folder | Contents |
|---|---|
| `Core/` | Shared code |
| `App/` | Startup and home screen |
| `Games/` | One folder per game |
| `Art/`, `Audio/`, `Fonts/`, `Prefabs/`, `Scenes/`, `Settings/` | Shared assets |
| `Tests/EditMode/` | Edit-mode tests |

`Assets/Settings/` holds Unity's render and input settings. `Assets/TextMesh Pro/` holds Unity's text files.

## Assemblies

| Assembly | May reference |
|---|---|
| `Khelvo.Core` | No App or Games assembly |
| `Khelvo.App` | `Khelvo.Core` |
| `Khelvo.Games.<Name>` (one per game) | `Khelvo.Core` only |
| `Khelvo.Tests.EditMode` | The assemblies it tests |

- Games never reference each other.
- Adding a game must never require changing another game.
- These rules are about Khelvo assemblies. Unity package assemblies are allowed where needed.

## Coding style

- The namespace matches the assembly, for example `Khelvo.Core`.
- One `MonoBehaviour` per file, and the file name matches the class name.
- PascalCase for types, methods and properties. camelCase for fields and variables.
- Use `[SerializeField] private` fields, not public fields.
- Classes are `sealed` unless they are meant to be inherited.
- Colours and font sizes come from `Settings/KhelvoTheme.asset`. Do not hard-code them.
- Screens use a Canvas that scales from 1080 x 1920, with content under Unity's `SafeArea` component with all four edges on.
- Use the new Input System only.

## Commands

Run these from this folder.

Open the project:

```bash
unity open Khelvo
```

Run the tests (close the project in Unity first):

```bash
unity test Khelvo --mode EditMode --output Khelvo/Logs/test-results.xml
```

Build the development APK:

```bash
unity build Khelvo --profile Android-Dev --output Khelvo/Builds/Android/Khelvo-dev.apk
```

The `Android-Dev` build profile makes a development build signed with Unity's default debug key. It cannot be published to Google Play.

## Product rules

- No real-money play, no betting, no coin stakes, no cash prizes.
- Never show an ad during a match.
- No pay-to-win.
- The CPU must never cheat.
- Original names, art and sound only.
- Keep all `.meta` files, and commit each one with its asset.
- Never commit keystores, passwords, builds, `Library`, `Temp` or `Logs`.

## Decisions

- **2026-12-22:** Unity 6.7 LTS, because it was already installed. 6.3 LTS was considered.
- **2026-12-22:** Package name `com.khelvo.games`, minimum API 26, target API 36, IL2CPP, ARMv7 and ARM64.
- **2026-12-22:** Not linked to Unity Cloud.
- **2026-12-22:** Removed 12 unused template packages and the template's sample files.
- **2026-12-22:** Use Unity's built-in `SafeArea` component instead of our own.
- **2026-12-22:** Colours and sizes in the theme are placeholders. The visual style is not decided.
