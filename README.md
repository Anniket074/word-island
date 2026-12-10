<h1 align="center">Word Island</h1>

<p align="center"><em>Spell words. Build a world.</em></p>

<p align="center">
  A cozy 3D word-building puzzle made in Unity.<br/>
  100 handcrafted levels across five floating islands &mdash; no timer, no energy, no fail state.
</p>

<p align="center">
  <img alt="Unity" src="https://img.shields.io/badge/Unity-6000.4.8f1-000000?logo=unity&logoColor=white">
  <img alt="URP" src="https://img.shields.io/badge/URP-17.0.1-4c9aff">
  <img alt="Platforms" src="https://img.shields.io/badge/Platforms-WebGL%20%7C%20Windows-2ea44f">
  <img alt="License" src="https://img.shields.io/badge/License-All%20rights%20reserved-lightgrey">
</p>

<p align="center">
  <img src="StoreAssets/cover_landscape_1920x1080.png" alt="Word Island key art" width="100%">
</p>

<p align="center">
  ▶ <a href="StoreAssets/preview_landscape_1920x1080.mp4">Landscape preview</a> ·
  <a href="StoreAssets/preview_portrait_1080x1620.mp4">Portrait preview</a>
</p>

---

## About the game

Word Island is a word puzzle played on a tiny floating island. You are given a
handful of letter tiles and a set of empty slots. Drag the letters into place to
spell each word, and every solved word adds a piece to the scene: a cottage, a
tree, a dock, a bridge, a lighthouse.

Finish the level and the camera pulls back on what you built. The island is the
reward, and it stays built.

The game ships with **100 levels** spread over five themed islands:

| Island | Theme |
|---|---|
| Cozy Cove | Cottages, docks and gardens |
| Dino Isle | Jungle, bones and volcanoes |
| Space Base | Landing pads, domes and satellites |
| Candy Atoll | Frosting, sprinkles and gumdrops |
| Pirate Bay | Ships, forts and buried treasure |

Around the campaign there is a **Daily Word** with a streak, a **7-day gift
calendar**, **postcards** you unlock and view as 3D dioramas, and a **star and
coin** economy for replaying levels.

Nothing is timed. There is no energy system and no lose state, so a level can be
left and returned to at any point.

## Screenshots

<table>
  <tr>
    <td width="50%"><img src="StoreAssets/shot_01_title.png" alt="Title screen"></td>
    <td width="50%"><img src="StoreAssets/shot_02_level.png" alt="Level 1 with the tutorial hand"></td>
  </tr>
  <tr>
    <td align="center"><sub>Title screen</sub></td>
    <td align="center"><sub>Level 1, first-run tutorial</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="StoreAssets/shot_03_building.png" alt="A completed island with a lighthouse"></td>
    <td width="50%"><img src="StoreAssets/shot_04_result.png" alt="Result card with three stars"></td>
  </tr>
  <tr>
    <td align="center"><sub>A finished island</sub></td>
    <td align="center"><sub>Level result</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="StoreAssets/shot_05_map.png" alt="Island map and level grid"></td>
    <td width="50%"><img src="StoreAssets/shot_06_gifts.png" alt="Seven day gift calendar"></td>
  </tr>
  <tr>
    <td align="center"><sub>Island map</sub></td>
    <td align="center"><sub>Gift calendar</sub></td>
  </tr>
  <tr>
    <td width="50%"><img src="StoreAssets/shot_07_postcard.png" alt="3D postcard viewer"></td>
    <td width="50%"><img src="StoreAssets/shot_08_collection.png" alt="Postcard collection"></td>
  </tr>
  <tr>
    <td align="center"><sub>Postcard viewer</sub></td>
    <td align="center"><sub>Postcard collection</sub></td>
  </tr>
</table>

## Features

- **100 levels** authored as data, each with target words, an optional bonus
  word, and the reward pieces it places.
- **3D islands that grow as you play** &mdash; props snap into a curated layout
  and the camera composes the finished scene.
- **Drag-and-drop board** with tap-to-place for touch, and assist tools (hint,
  shuffle, extra letter) that cost coins.
- **Star scoring** and coins, with replayable levels and a best-score record.
- **Daily Word**, streaks, a 7-day gift calendar, and collectible postcards.
- **Saves that survive**: versioned save data with a rolling backup and a
  field-wise merge that never lowers progress.
- **Mobile-ready layout**: safe-area insets, landscape scaling, and a page
  shell that blocks double-tap zoom and text selection.
- **No imported art or audio** in the gameplay build (see below).

## How to play

| Action | Input |
|---|---|
| Place a letter | Drag a tile into a slot and release |
| Place a letter (touch) | Tap a tile, then tap a slot |
| Take a letter back | Drag it out of the board, or tap the placed tile |
| Submit a word | Fill every slot &mdash; the word resolves automatically |
| Hint | Costs coins; reveals a letter for an empty slot |
| Pause | <kbd>Esc</kbd> |

There is no countdown, but stars are not free: three stars require solving with
no assists and within the level's par time. Hints, shuffles and extra letters are
bought with earned coins, so the economy stays a choice rather than a wall.

## Under the hood

This project is deliberately light on imported assets. The parts that are usually
content are code:

**Procedural art.** Every model in the game &mdash; islands, cottages, trees,
boats, the postcard dioramas, the UI icons &mdash; is assembled at runtime from
generated meshes (`Scripts/Art/MeshBuilder.cs`, `Pieces.cs`, `Island/`). There
are no imported models or textures; the game's own art assets are two fonts and
two shaders.

**Synthesised audio.** All music and sound effects are generated as PCM at
startup and wrapped in clips with `AudioClip.Create`
(`Scripts/Services/AudioService.cs`). The repository contains no audio files for
the game.

**Code-built UI.** Screens are constructed in C# with a small uGUI toolkit
(`Scripts/UI/UIFactory.cs`) rather than prefabs, so layout is reviewable in diff
form and scales predictably between desktop and phones.

**Data-driven levels.** Levels live in a tab-separated file
(`Resources/Data/levels.txt`) and are validated before every build.

**Content gate.** `ContentValidator` checks all 100 levels: every target word is
formable from its letter bank, every bonus word is real, and every reward piece
id resolves to a registered builder. A build with a broken level fails the
validator.

**Save safety.** Saves are versioned, written with a backup copy, and merged
field-by-field (best stars, most coins, union of postcards) so a cloud or local
conflict can never roll progress backwards.

## Getting started

**Requirements**

- Unity **6000.4.8f1** (Unity 6.4 LTS) with the **Universal Render Pipeline**
- WebGL Build Support module for web builds
- Windows Build Support for desktop builds

**Run the game**

1. Clone the repository.
2. Add the folder to Unity Hub and open it with `6000.4.8f1`.
3. Open `Assets/_Project/Scenes/Main.unity`.
4. Press **Play**.

The scene is intentionally almost empty: bootstrapping, camera, audio, UI and the
board are created at runtime, so the first launch of a level takes a moment
longer than later ones.

If the project settings have not been applied yet (for example after upgrading
the editor), run **Word Island &rarr; Setup Project** once. It configures URP,
materials, fonts, player settings and the scene, and is safe to run repeatedly.

## Building

Builds are available from the editor menu:

- **Word Island &rarr; Build Windows** &rarr; `Builds/Windows/WordIsland.exe`
- **Word Island &rarr; Build WebGL** &rarr; `Builds/WebGL/`

Or from the command line:

```powershell
Unity.exe -quit -batchmode -projectPath . `
  -executeMethod WordIsland.EditorTools.BuildTool.BuildWebGL `
  -logFile build.log
```

The WebGL output is a self-contained `index.html` plus a `Build/` folder and can
be served from any static host. Serve it over HTTP; opening `index.html` from the
file system will not work.

## Content pipeline

`Assets/_Project/Resources/Data/levels.txt` is the whole campaign. It is a
tab-separated table:

| Column | Meaning |
|---|---|
| `id` | Level number, 1&ndash;100 |
| `island` | Theme key: `cozy`, `dino`, `space`, `candy`, `pirate` |
| `targets` | Comma-separated target words, e.g. `CAT,HAT` |
| `bonus` | Optional bonus word |
| `pieces` | Reward piece ids placed on completion |
| `tutorial` | Tutorial step to show, `0` for none |

`Resources/Data/words.txt` holds the dictionary used for word validation and
hints.

After editing either file, run **Word Island &rarr; Validate Content**. The same
check runs in batch mode through
`WordIsland.EditorTools.ContentValidator.ValidateBatch` and exits non-zero on
failure, so it can gate a build.

## Project structure

```
Assets/
  _Project/
    Art/          Procedural mesh builder, palette, prop library
    Board/        Letter tiles, drag and drop, slot logic
    Content/      Level repository and word dictionary
    Core/         Bootstrap, screen flow, models, tweening, FX
    Island/       Island assembly and piece placement
    Level/        Level lifecycle, scoring, tutorial guide
    Screens/      Title, map, daily, result, collection, postcard, settings
    Services/     Save, audio, ads, analytics
    UI/           Code-built uGUI toolkit
    Editor/       Project setup, content validator, build tool
    Resources/    levels.txt, words.txt
    Scenes/       Main.unity
    Settings/     URP assets and volume profiles
  TextMesh Pro/
  WebGLTemplates/
Packages/
ProjectSettings/
StoreAssets/      Key art, screenshots and preview videos
```

## Credits

- **Design, code, art and audio**: this project &mdash; the art and sound are
  generated by the game's own code.
- **Fonts**: [Baloo 2](https://fonts.google.com/specimen/Baloo+2) and
  [Nunito](https://fonts.google.com/specimen/Nunito), SIL Open Font License.
- **TextMesh Pro** and the **Universal Render Pipeline**, Unity Technologies.

## License

All rights reserved. The repository is public so the work can be reviewed;
it is not licensed for reuse or redistribution. See [LICENSE](LICENSE).
