# Lucky Reel Slot

A small Unity slot machine assignment project built with the provided slot-machine artwork. The game uses three animated reels, randomized outcomes, a simple credit/bet loop, and clear payout rules.

## Game Overview

- Spin three reels using the play button.
- Each reel result is drawn independently using a crypto-backed RNG helper.
- A win occurs only when all three reels land on the same symbol.
- Credits are deducted by the current bet unless a free spin is active.
- Winning payouts are calculated as `bet * symbol multiplier`.

## Payouts

| Symbol | Multiplier | Bonus |
| --- | ---: | --- |
| Lucky Seven | 12x | - |
| Cherries | 4x | - |
| Golden Bell | 6x | - |
| Triple BAR | 8x | Awards 1 free spin |

## Bonus Feature

Landing three BAR symbols awards the normal BAR payout and adds one free spin. A free spin uses the current bet amount for payout calculation but does not deduct credits.

## How To Run In Unity

1. Open this folder in Unity `2022.3 LTS` or newer.
2. Open `Assets/Scenes/Main.unity`.
3. Press Play.

The scene is intentionally lightweight. `SlotGameBootstrap` creates the playable UI at runtime and loads the provided textures from `Assets/Resources/SlotMachine`.

## How To Build WebGL

Install Unity WebGL Build Support, then use either option:

### Unity Menu

1. Open the project in Unity.
2. Select `Slot Machine > Build WebGL`.
3. The output is written to `Build/WebGL`.

### Batch Mode

```bash
/Applications/Unity/Hub/Editor/2022.3.50f1/Unity.app/Contents/MacOS/Unity \
  -batchmode \
  -quit \
  -projectPath "$(pwd)" \
  -executeMethod SlotMachineGame.Editor.WebGLBuild.BuildWebGL
```

After the build is generated, serve the folder with a local web server:

```bash
python3 -m http.server 8080 --directory Build/WebGL
```

Then open `http://localhost:8080`.

## Project Structure

```text
Assets/
  Animations/     Notes for future animation clips
  Editor/         WebGL build automation
  Prefabs/        Reserved for editor-authored prefabs
  Resources/      Provided slot-machine art loaded at runtime
  Scenes/         Main Unity scene
  Scripts/        Runtime gameplay, RNG, reels, and paytable
  Sounds/         Reserved for future audio
  UI/             UI organization notes
Build/WebGL/      WebGL build output target
Docs/             Original reference GIF
```

## Approach

The implementation keeps the scene simple and builds the slot machine through code so the layout remains reproducible. Gameplay responsibilities are split into small classes:

- `SlotRng` handles unbiased random integer selection.
- `SlotPaytable` defines symbols and evaluates win results.
- `ReelView` owns reel masking, symbol alignment, and easing animation.
- `SlotMachineController` manages credits, bets, spin flow, UI, and payouts.
- `SlotGameBootstrap` creates the controller automatically when the scene loads.

The reel animation uses staggered coroutine timing, eased travel, randomized intermediate symbols, and a short settle bounce to make the reels feel responsive without relying on editor-authored animation clips.
