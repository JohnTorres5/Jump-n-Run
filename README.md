# Jump 'n' Run (Working Title)

A classic 2D platformer built solo in Unity/C#.

## Play it
https://jsnaggy.itch.io/jump-n-run 

## How to play
- WASD or Arrow Keys to move
- Space to jump
- Collect coins to increase your score
- Reach the end of the level to win
- Avoid spikes and don't fall off the map

## What I built
- Physics-based movement with variable jump height, coyote time, and tuned fall gravity
- Tilemap level design with CompositeCollider2D for optimized collision
- Moving platforms using Vector2.MoveTowards with dynamic player parenting
- One-way platforms using PlatformEffector2D
- Collectible coin system with a static ScoreManager singleton
- Hazard and kill zone system with respawn logic and lives tracking
- 4-state Animator Controller (idle, run, jump, fall) driven by velocity parameters
- Scene flow across Main Menu, Level, Level Complete, and Game Over screens
- Score persistence across scenes using PlayerPrefs

## Built with
Unity · C# · Cinemachine · TextMeshPro · Git
