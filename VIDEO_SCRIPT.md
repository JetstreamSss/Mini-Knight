# Mini-Knight · Video script

## 2–3 minute MP4 outline and English narration

| Time | On screen | Voice |
| --- | --- | --- |
| 0:00–0:20 | Main menu and a few seconds of gameplay | “This is Mini-Knight, my 2D platformer. For Assignment 13 I added game feel to combat, movement and level progression. The FPS counter at the bottom shows the actual frame rate.” |
| 0:20–0:45 | Two takes of the same first sword hit, side by side. Label both clips. | “These clips show the first hit on the same enemy in the same position. On the right, sparks mark the impact, the enemy flashes, and the camera shakes. Hit stop holds the action for about fifty milliseconds.” |
| 0:45–1:15 | Jump and land, collect a coin, kill an enemy, and collect the third coin | “The landing creates dust at the player's feet. Coin pickups have a gold burst. Enemy deaths use violet fragments. Collecting the final coin triggers a larger gold and mint burst.” |
| 1:15–1:40 | Open `Assets/Resources/HitFlash.shadergraph`, then show the Volume in Play mode | “The Sprite Texture node reads the sprite. I use its alpha so the flash follows the visible silhouette. The material is shared and the original material comes back after the flash. The Volume adds light bloom, a slight color adjustment and vignette.” |
| 1:40–2:05 | Script map, then `StrongHit` and `EndOwnedHitStop` in the editor | “The attack script sends damage to the enemy health script. Health confirms the hit and calls JuiceEffects. Coins and landing call the same effect system from their own scripts. Hit stop uses unscaled time, and the pause menu ends it before pausing the game.” |
| 2:05–2:25 | Show real phone gameplay and Profiler capture | “This is my phone running the gameplay build with effects enabled. Here is the frame rate from that run. The Profiler is connected to the Android player while I fight an enemy and trigger particles.” |

Use your own voice and actual measurements in the final segment. Export an MP4 and upload the file to Canvas. Put the pushed repository branch link in the submission comment and attach the APK or iPhone recording, FPS screenshot, and Profiler screenshot.
