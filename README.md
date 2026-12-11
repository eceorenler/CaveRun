# Cave Run

A clone of the Chrome Dino Game with prehistoric assets.

But this time a hungry T-Rex is chasing you! Run home to your village through the prehistoric forest.
Jump over obstacles, roll under flying creatures and collect gems on the way.

## Objective

- **Win:** run **3000 meters** and reach the village.
- **Lose:** hit an obstacle and the T-Rex catches you.
- **Score:** meters + 10 points for every gem.
- The game gets faster over time.

## Controls

| Key | Action |
|---|---|
| Enter | Start / choose character |
| Left / Right arrows | Change character |
| Space, W or Up arrow | Jump |
| S or Down arrow (hold) | Roll |
| R | Play again (after a run) |
| Esc | Back to the main menu (exit on the main menu) |

## Features

- Main menu, character select, game over and win screens
- 4 playable characters: Caveman, Girl, Lion, Egg
- 6 obstacle types: tooth, skull, turtle, plant (jump over), pterodactyl, bat (roll under)
- Run, jump and roll animations, animated enemies
- Collectible gems, distance counter and score
- Background music and sound effects
- T-Rex chasing the player, village at the end of the run

## How to Run

**Play the build:** download the zip from the [Releases](../../releases) page, unzip it and run `CaveRun.exe` (Windows).

**Run from source:**
1. Install the [.NET SDK](https://dotnet.microsoft.com/download) (9.0 or newer)
2. Clone this repository
3. In the project folder run:
   ```
   dotnet run
   ```

## Project Structure

| Class | What it does |
|---|---|
| `Game1` | Loads content, switches between screens |
| `TitleScreen`, `CharacterSelectScreen`, `GameplayScreen`, `GameOverScreen` | The screens of the game |
| `Player` | Jumping, rolling, gravity, animations |
| `ObstacleSpawner`, `Obstacle`, `ObstacleType` | Creating, moving and drawing obstacles |
| `Collectible` | Gems |
| `ScoreManager` | Distance, gems and score |
| `InputManager` | Keyboard input |
| `AudioManager` | Music and sound effects |
| `Animation` | Plays frames from a sprite sheet |
| `CharacterData` | Sprite sheet info of each character |
| `PixelFont` | Draws text with a bitmap font |
| `Ground`, `Background`, `Village`, `TRex` | Road, background and story elements |

## Team

- **Ece Mina Örenler**: gameplay, player, obstacles, animations, audio, assets
- **Arif Uğurçağ**: score system, title screen, game over screen, collectibles

## Credits

All assets were made by other people and are free to use. See [CREDITS.md](CREDITS.md).
No AI-generated assets were used.