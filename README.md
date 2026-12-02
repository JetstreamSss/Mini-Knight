# Mini-Knight

Mini-Knight is a 2D platformer. Collect three coins to clear each of the first two levels, then defeat the boss in Level 3.

## Assignment 13 · Juice Pass

Open the project in **Unity 6000.6.0f1** and run `Assets/Scenes/MainMenu.unity`. A/D or the arrow keys move, Space jumps, and J attacks. On a phone, use the on-screen controls. The FPS counter uses unscaled time and updates twice a second.

| Event | What to show |
| --- | --- |
| Hit | Land a non-lethal sword hit. Amber sparks, a warm flash on the enemy, a short shake and a 50 ms hit stop. |
| Pickup | Collect a coin. A short gold burst marks the pickup. |
| Death | Finish an enemy. Violet fragments fade where it fell. |
| Landing | Jump and land on the ground. A small dust burst spreads from the feet. |
| Win | Collect the third coin or beat the Level 3 boss. Gold and mint particles mark the win. |

Press **F8** in a desktop gameplay scene to toggle all Assignment 13 effects. Restart the level between takes and stand in the same spot for both takes. The label shows `FX OFF` or `FX ON`. This toggle leaves the original gameplay, audio and HUD intact.

### Script map

```mermaid
flowchart TD
    A["PlayerAttack"] --> B["EnemyHealth / BossHealth"]
    B --> J["JuiceEffects"]
    H["PlayerHealth / PlayerController"] --> J
    C["CoinCollect"] --> M["CoinManager"]
    C --> J
    M --> V["VictoryManager"]
    V --> J
    P["PauseMenu"] --> J
    J --> R["Particles / HitFlash / camera / URP Volume"]
```

- Health scripts call the effect only after damage is accepted. The hit flash looks up the sprite's alpha in Shader Graph and uses a warm tint for the visible pixels. A shared material is reused and each renderer gets its original material back.
- `JuiceEffects` runs one capped particle emitter for the level. Both particles and flash advance in real time during the short freeze. Hit stop saves the previous time scale and restores it on expiry or teardown. Pause and coin victory explicitly end hit stop before taking control of the time scale.
- The runtime URP Volume uses bloom (threshold 0.9, intensity 0.23, four iterations), color adjustments (contrast +5, saturation +4), and vignette (intensity 0.13). It is created when a gameplay scene loads. During play it is under `JuiceEffects > Juice Global Volume` in the Hierarchy.

### Android and device proof

1. In Unity Hub, install **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** for this Unity version. Open **File → Build Profiles**, add or select **Android**, and click **Switch Profile**.
2. Choose **Mini-Knight → Build Android APK** for the submission build. Find `Mini-Knight.apk` under `Builds/Android/`.
3. Install it on your Android phone and play an active section with **FX ON**. Capture an actual device screenshot of **30+ FPS**. The mobile target is 60 FPS. The live counter reports what the device actually renders.
4. Choose **Mini-Knight → Build Android APK with Profiler**. Enable USB debugging on the phone, connect it, install and launch the profiler APK, and open **Window → Analysis → Profiler** in Unity. Select the Android player from the target dropdown and record a busy section with enemies and bursts. Capture the target name and CPU timeline in one screenshot. The two APKs share an app ID, so install the normal build again if you need it after profiling.
5. For iPhone, use your own phone recording in place of the APK and capture the FPS and connected Profiler proof from that device.

### Submission video

See [VIDEO_SCRIPT.md](VIDEO_SCRIPT.md) for the English narration and shot list.
