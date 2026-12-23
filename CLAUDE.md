# Khelvo

One Android app with many short mini games. Offline, portrait, for players aged 13+.

- **Launch games:** Number Merge, Hand Cricket (vs CPU), Sky Stack, Dots and Boxes (vs CPU). Sky Stack replaced the old 2D Tower Stack. Its folder, assembly and id are still `TowerStack` / `tower-stack`.
- **Later:** Brick Breaker, Fruit Slice, then more.
- **Later revenue:** ads, plus one "Remove Ads" purchase.
- **Status:** shared game system and all four launch games are built. The lobby, Settings and all games share one neon look. Only Sky Stack has its own sounds. See "Known issues". No other games, ads, purchases, analytics, login, coins or online features yet.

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

`Assets/Settings/` holds Unity's render and input settings. `docs/sky-stack/spec.md` is the design of Sky Stack. `Assets/TextMesh Pro/` holds Unity's text files.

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
- Colours and font sizes come from `Settings/KhelvoTheme.asset`, or from a game's own theme. Do not hard-code them.
- Screens use a Canvas that scales from 1080 x 1920, with content under Unity's `SafeArea` component with all four edges on.
- Use the new Input System only.

## How the app fits together

Scenes: `Boot` opens `Home`. `Home` is the lobby. It shows a card for each game in `Settings/GameCatalogue.asset`. Tapping a card opens `GameShell`, which loads the game's own scene next to it.

`GameShell` gives every game the top bar, pause menu, result screen, back button, auto-pause and best score. It knows only the game contract, never a particular game.

### Game contract

Every game has one component that inherits `Khelvo.Core.MiniGame`.

| The app calls | The game fills in |
|---|---|
| `StartGame(context)` | `OnStartGame()`: load a save or start new |
| `PauseGame()` / `ResumeGame()` | `OnPauseGame()` / `OnResumeGame()` |
| `RestartGame()` | `OnRestartGame()`: always a new match |
| `QuitGame()` | `OnQuitGame()`: save an unfinished match |
| `HandleBack()` | Return true if the game closed its own message |

- The game calls `SetScore(score)` when the score changes, and `Finish(outcome)` once at the end (`Win`, `Lose` or `Draw`). `Finish(outcome, details)` shows the game's own lines on the result screen instead of score and best.
- Override `RestartWarning` to make the pause menu ask "Are you sure?" first. Return null for no question. Home never asks: it saves and leaves at once.
- Call `SetStatus("5 - 3", "You vs CPU (Easy)")` to put the game's own words in the top bar. Without it the bar shows score and best for a solo game, and the game's name for a CPU game.
- Use `OnTick()`, not Unity's `Update()`. It runs only while playing. `PlaySeconds` counts by itself.
- `Context` gives the game its save slot, light vibration, first-time hint flag and CPU difficulty. The app always passes Medium. Hand Cricket has its own setup screen and ignores it.
- Keep rules in plain C# with no Unity code, and take random numbers through `IRandomSource` so tests can control them.
- Put `TapGuard` on messages that can appear while the player is still tapping or swiping.

- `Finish(outcome, words)` puts the game's own title, text and button words on the result screen (`ResultWords`).
- `Context.Haptics` has `Tap()` (light) and `Strong()`. Both obey the Vibration setting.
- Sound needs no check in a game: the app sets the volume of everything to 0 when Sound is off.

### The shared look

- `Settings/KhelvoTheme.asset` holds the shared colours, fonts, text sizes and button and message pictures. Change the look there, not in scenes.
- Every text and picture gets its look from a `ThemedGraphic`. Turn on its **Font Only** when a script sets the colour.
- `Art/Neon/` holds the shared pictures and the night sky. `NightSky.mat` is for the lobby, and the calmer `NightSkyCalm.mat` is for games. Put it on a full-screen `Background` image. No blur or post effects.
- `Art/Logos/` holds the logos and icons. Their drawings and `export.swift` are in `Art/Logos/Source~/`. After changing a drawing, run `swift export.swift` in that folder.
- Every button is at least 144 units, which is 48 dp on a small phone.

### The lobby

- `HomeScreen` makes one `LobbyCard` per game. `CardGrid` uses 2 columns on phones, and 3 or 4 on wider screens.
- A card's logo, colour and tag come from the game's definition. The tag comes from its Type.
- The line on the card and the "Continue" words come from the game's `GameCardReader`. It only reads the save, and never changes it.
- `PlayerProfile.RecentGames` remembers what was opened last, for the Continue card.
- `Prefabs/Wordmark.prefab` is the KHELVO logo. Replace it there.
- New lobby buttons go into `TopBar/Buttons` in `Home.unity`. They line up by themselves.
- `CardMotion` moves the cards. All of them are in place within 0.4 seconds, and they can be tapped at once. `ScreenFade` is the short fade between the lobby and a game.

### The bar inside games

- `Prefabs/GameTopBar.prefab` is the one bar for every game: home, words in the middle, pause. Its line and small words take the game's accent colour.
- It catches touches, so a tap on it is never a move. A game that reads touches itself must ignore those that start on it, as `TapInput` and `SwipeInput` do.
- New buttons go into its `LeftButtons` or `RightButtons`.

### A game with its own look

These are optional fields in the game's definition.

- **Theme:** another `KhelvoTheme` asset with its own colours, fonts, text materials and button pictures. `GameShell` gives it to its top bar, pause menu and result screen through `ThemedGraphic.Use()`. Sky Stack uses `Games/TowerStack/SkyStackTheme.asset`.
- **Records Version:** raise it when new rules make old best scores unfair. Old ones are then ignored.
- A theme with a see-through Surface colour has no message box, so an "Are you sure?" question would sit on top of the pause menu's words. Give Surface a colour before using `RestartWarning` with such a theme.
- Fonts live in `Fonts/`, with licences in `Fonts/Licences/`. Every font must also be named in `Settings/Credits.txt`, which Settings > Credits shows. The font files made for text hold only the letters we use, so add new letters to them before using new symbols.

### Saves

- `SaveStore` writes small JSON files with a version number, and keeps the previous copy as a backup. A damaged file is renamed to `.damaged` and ignored.
- When a game's saved fields change, raise its save version and pass an `upgrade` function to `Context.Save.TryLoad`.
- Always pass an `isValid` check too.
- `PlayerProfile` holds settings, best scores and seen hints.

### How a CPU game works

Hand Cricket is the example to follow. All of this is plain C#.

| Class | Job |
|---|---|
| `HandCricketMatch` | The rules. It gets both picks together and does not know how they were made |
| `CpuView` | The only thing the CPU sees: the situation and the completed balls |
| `ICpuBrain` (`EasyCpu`, `MediumCpu`, `HardCpu`) | Picks a number from a `CpuView` |
| `HandCricketSession` | Joins them. It locks the CPU's pick as soon as the last ball ends |

- Lock the CPU's choice before the player's buttons turn on. Never pass the player's current choice to CPU code.
- Save the locked choice with the match, so reopening the app cannot change it.
- The CPU learns only from the current match. Never change results, luck or difficulty secretly.
- Always label the opponent "CPU".
- Prove it with tests: the CPU's pick must be the same whatever the player picks.
- Run a simulation for each difficulty. Hand Cricket's writes `Khelvo/Logs/hand-cricket-win-rates.md` every time the tests run.

**When the CPU has to think for longer**, follow Dots and Boxes:

- Think in the background with `Task.Run`, on a copy of the board (`CpuView`). Check for the answer in `OnTick()`, so the screen never freezes.
- Give the thinking a time limit (`ThinkingLimit`) and always have a sensible move ready. Hard stops at 0.4 seconds.
- Create the CPU and its random numbers once per match, so an old match can never disturb a new one.
- Save the chosen move before it is played.
- `HardCpu` takes free boxes, searches the rest of the match when 30 or fewer lines are left, and before that plays quick practice games. `BoardReader` understands chains and loops.
- `DotsCpuTests` compares Hard with a slow search that tries everything. Run it after any change to the CPU.
- CPU against CPU is written to `Khelvo/Logs/dots-and-boxes-results.md` every time the tests run.

### How a real-time game works

Sky Stack is the example to follow. Use this for any game where the moment of a tap matters.

| Class | Job |
|---|---|
| `TowerRules` | The rules. It works out where the slab is from how long it has been sliding. It knows nothing about frames |
| `BlockClock` | Measures that time from real times, and stops during a pause |
| `TapInput` | Reports the first finger's touch down, with the exact time of the touch |
| `TowerStackGame` | Joins them. It gives the tap's time to the rules, then saves, then starts the show |
| `SkyStage` | Moves everything that is only for show: camera, sky, dust, flash, rings and falling pieces |

- Never add up frame times to decide a result. Work out positions from exact time, so 30, 60 and 120 FPS all agree. A test proves it.
- Use the touch's own time (`Touch.startTime`), not the time of the frame that noticed it. It is on the same clock as `Time.realtimeSinceStartupAsDouble`.
- Decide the result and save it first, then animate.
- Buttons and messages must block taps. `TapInput` ignores a touch that is over any UI.
- Show a countdown after every pause and when a saved game is opened.
- `OnTick()` stops when a game ends. Put things that must keep moving behind the result screen in a separate component, as `SkyStage` does.
- Make a fixed number of objects once and reuse them.

### How Sky Stack is drawn

- `docs/sky-stack/spec.md` is the source of every number. They are all in `Games/TowerStack/TowerStackSettings.asset`. Do not tune them without asking.
- **Renderer:** the 2D Renderer is still the default (number 0). `Assets/Settings/SkyStackRenderer.asset` (number 1) is used only by the Sky Camera. 4x MSAA is on in the render settings but switched off on the cameras of Boot, Home and GameShell.
- **Turned-round Z:** the spec is right-handed and Unity is left-handed. The rules use the spec's Z. Only `TowerView.PlaceOf`, `SkyCamera.Place`, `DropEffects` (movement and spin) and the slab shader's sun direction turn it round.
- **Shaders** in `Games/TowerStack/Shaders/`: `Slab` (its own light, smooth edges, flash), `Sky`, `Floor`, `Ring` and `Dust`. No real lights, shadows, bloom or blur.
- **The tower is one mesh** (`SlabMesh`), so 300 slabs draw as fast as 3. Slabs off screen are left out.
- **The dust** moves inside its shader, so it costs the processor nothing.
- **Sounds** are made in code by `ToneMaker`, following section 8 of the spec.
- A web page blends see-through colours differently from Unity. The pictures in `Games/TowerStack/Look/` and the `Ring` and `Dust` shaders already allow for this.
- `TowerRules.TryContinue()` allows one continue after a miss. Nothing uses it yet.

### How to add a new game

1. Make `Games/<Name>/` with `Khelvo.Games.<Name>.asmdef`, which references `Khelvo.Core` and any Unity packages it needs.
2. Write the rules in plain C#, with tests in `Tests/EditMode/`. Add the new assembly to `Khelvo.Tests.EditMode.asmdef`.
3. Write a class that inherits `MiniGame`.
4. Make the scene `Games/<Name>/<Name>.unity` with exactly one `MiniGame`. Leave the top 220 units of the safe area free for the top bar. Do not add an `EventSystem` or `AudioListener`, because `GameShell` has them. Add a camera only if the game draws outside a Canvas.
5. Draw its logo as an SVG in `Art/Logos/Source~/`: square, see-through background, no words, same thick glowing lines. Export it, and set it to a Sprite in Unity.
6. Write a small class that inherits `GameCardReader`, and make its asset. Use `GameCardInfo.ForScore` or `ForWins`.
7. Create its definition with **Create > Khelvo > Game Definition**. Fill in the logo, accent colour, type and card reader. Never change the `id` after release.
8. Add the definition to `Settings/GameCatalogue.asset`, and the scene to the build's scene list. Its card then appears by itself.
9. Run the tests. `GameCatalogueTests` reports anything missed in steps 4 to 8.

## Known issues and unfinished items

**All games**
- Only Sky Stack has sounds.
- Hand Cricket's hands and the number tiles are still simple shapes.
- Players who switch off animations on their phone still see the short card and fade animations.
- For games played before the lobby redesign, the app does not know which was last. The Continue card then uses the lobby's order.
- The real back gesture, vibration, tablets and folding phones have not been tested on a device.
- `ChoiceButton` and `MessageDialog` exist in both Hand Cricket and Dots and Boxes. Move them to `Core` if a third game needs them.
- The APK is a development build signed with the debug key. A release build has not been made.
- The Editor sometimes changes `Assets/TextMesh Pro/.../LiberationSans SDF.asset` by itself. Do not commit that change.

**Number Merge:** nothing known.

**Hand Cricket:** the winning streak and win counts show only on the setup screen.

**Sky Stack**
- Frame rate has been measured only on a computer, not on a phone.
- The best height and best perfect streak of all time are saved but not shown.
- The shake is not turned off for players who switch off animations on their phone. The spec asks for this on the web.
- Continuing once after a miss is ready in the rules, but nothing uses it.

**Dots and Boxes**
- Hard's thinking time has been measured only on a computer. The time limit applies on phones too, but a slow phone plays fewer practice games, so Hard may be slightly weaker there.
- The wins on its card are for all board sizes and difficulties together.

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
- **2026-12-22:** Number Merge counts as a win once 2048 is reached, even if the player keeps going and gets stuck later.
- **2026-12-22:** Vibration uses Android's light touch feedback, which needs no permission and follows the phone's own setting.
- **2026-12-22:** Avoid static fields. Unity 6.7 warns about them because Play mode does not reset them. Where one is needed, use `[AutoStaticsCleanup]`, as in `AppSession`.
- **2026-12-22:** Hand Cricket keeps one winning streak across all difficulties and formats. Restarting after at least one ball counts as a loss.
- **2026-12-22:** Hand Cricket's match and record share one save file, so a finished match is removed and counted in one step.
- **2026-12-22:** Sky Stack does not ask "Are you sure?" before Restart or Home. Restart throws the current tower away but keeps the records.
- **2026-12-22:** Dots and Boxes keeps one winning streak across all difficulties and boards. Restarting counts as a loss once the player has drawn a line. The first turn alternates after every counted match.
- **2026-12-22:** Dots and Boxes has its own copies of two small Hand Cricket screen classes, so that Hand Cricket stayed unchanged.
- **2026-12-23:** Sky Stack replaced Tower Stack. Old Tower Stack records and saves are ignored, because the rules are different.
- **2026-12-23:** Sky Stack's slab edges are 1.5 dp thick, not 1 pixel as on the web, so they show on phones. Panels have no blur.
- **2026-12-23:** The lobby, Settings and all games share the dark neon look that started in Sky Stack.
- **2026-12-23:** Home inside a game saves and returns at once, without a question. Restart still asks in Hand Cricket and Dots and Boxes.
- **2026-12-23:** Sky Stack's score and best moved from its own boxes into the shared bar.
