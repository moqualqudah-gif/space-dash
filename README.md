# Space Dash

A two-player racing game made in Unity (C#) by a team of three at Connecticut College in spring 2022. I was the project leader.

Two rockets climb through the same level side by side. Each one swings back and forth like a pendulum, and the player picks the moment to launch. The first to reach the gate takes both players to the next level: Neptune, then Uranus, then Saturn. Stars carry over between levels.

## What I worked on

Our project plan lists me as the main owner of:

- the swing-and-launch movement
- the speed-up, slow-down, invincibility, and magnet power-ups
- the double-point stars
- the music and sound effects
- the project website (no longer online)

My teammates led the level design, collision effects, menus, and settings. The scripts were shared, so some files have work from more than one of us.

## Controls

| | Player 1 | Player 2 |
| --- | --- | --- |
| Launch | Tab | Return |
| Restart level | Q | ' |

P pauses the game.

## Power-ups

| Item | Effect |
| --- | --- |
| Speed up | Your rocket swings three times faster for 8 seconds |
| Slow down | Your opponent swings at half speed for 8 seconds |
| Invincibility | You pass through obstacles for 5 seconds |
| Magnet | Nearby stars drift toward you |

## Code

| Script | What it does |
| --- | --- |
| [PController.cs](Scripts/PController.cs) | Swing, launch, checkpoints, stars, and hits |
| [PowerUpsP1.cs](Scripts/PowerUpsP1.cs), [PowerUpsP2.cs](Scripts/PowerUpsP2.cs) | Power-ups and their timers |
| [LevelControl.cs](Scripts/LevelControl.cs) | Loads the next level at the gate |
| [Stars.cs](Scripts/Stars.cs), [ScoreManager.cs](Scripts/ScoreManager.cs) | Star display and score |
| [P1Objects.cs](Scripts/P1Objects.cs), [P2Objects.cs](Scripts/P2Objects.cs), [RotateObjects.cs](Scripts/RotateObjects.cs) | Moving and spinning obstacles |

## Known bugs

- The magnet never switches off once it is picked up, until the next level loads.
- When player 2 picks up the magnet, player 1 gets it.

## What is in this repo

Only the scripts. The art and sound came from outside sites, so they are not included and the game will not run from this repo alone. It was built with Unity 2020.3.25f1.
