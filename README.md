# CS464 Assignment 05 · Mohsin Raza Ojla · BSSE23040

**Video (90–180 s):** https://drive.google.com/file/d/1TWEI3bcccGLpby7kK5Z8rN-F0PqZa-pL/view?usp=sharing

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="320" alt="FrameStats on the HUD of a build">
</p>

This repo started as a copy of my [Assignment 04 repo](https://github.com/bsse23040/CS464-A4-BSSE23040), history and all. I made and tested it in **Unity 6000.6.2f1**. The Unity 6.3 install on my computer will not start (its package manager program is missing), so I have not opened it in 6.3. To play, open `Assets/Scenes/MainMenu.unity` and press Play. In a level, E (or gamepad Y) opens a door.

About the video: the gameplay part is one continuous recording of the game running in the editor with its own sound. A script presses W, A, S, D and E, and moves the player ahead to each goal. FrameStats is hidden in that part, because editor readings include the editor's own work. The readings at the end are pictures from the two Development Builds.

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | Only interface, so it is flat and plain. The Credits use this row too. |
| 1 | Morning | #FFE6BF · 1.05 | #6F85A6 | #B4C4DA · 0.006 | 1 · 7 m | Baked | The first level should be the easiest to read, so it has the brightest sun. |
| 2 | Sunset | #FF9F5A · 0.90 | #55527A | #C98F6B · 0.009 | 2 · 8, 5 m | Mixed (goal), Baked (reward room) | A day passing: lower, redder and a bit darker than Level 1. |
| 3 | Embers | #6E86BC · 0.30 | #27304A | #0D1322 · 0.016 | 1 · 11 m | Realtime | Night, so one warm fire by the goal is the thing to walk to. |
| 4 | Frost | #B8E2FF · 0.48 | #34506E | #122B40 · 0.020 | 3 · 7, 6, 9 m | Baked | A cold dark drop, where the lamps mark the way over the jumps. |
| 5 | Storm | #BCC6D6 · 0.62 | #4D5766 | #39414C · 0.024 | 1 · 12 m | Realtime | Flat grey and thick air, so the one warm lamp stands out. |

The rows are one array in `LevelLighting.cs`, picked by the scene's build index. Brightest sun ÷ dimmest is 1.05 ÷ 0.30 = 3.5. Fog is Exponential Squared, so a level is 90% fogged at about 1.52 ÷ density.

### A reason for every number

| Level | Sun colour and intensity | Ambient | Fog | Lamps (intensity, range) |
|---|---|---|---|---|
| 1 | Pale warm yellow, like early sun. 1.05 gives the strongest light and shadow. | A medium blue, so shadows are cool against the warm sun and still readable. | Sky blue, 0.006: 90% at 253 m, so the whole level stays clear. | Goal lamp 14, 7 m: covers the 8 m goal platform without lighting the yard. |
| 2 | Deep orange for a low sun. 0.90 is dimmer than morning. | Purple, the opposite of the orange, so the long shadows have colour. | Dusty orange, 0.009: 90% at 169 m, a light haze toward the end. | Goal 16, 8 m, to read against the bright sky. Reward room 8, 5 m: small, an optional side room. |
| 3 | Dim blue moonlight. 0.30 is just enough to see walls. | Very dark blue, so what no light reaches stays dark. | Near black, 0.016: 90% at 95 m, the far end fades into night. | Fire 38, 11 m: lights the top of the ramp and spills down it. |
| 4 | Ice blue. 0.48 keeps the platforms visible without competing with the lamps. | Cold blue, so shadows look frozen and not black. | Deep blue, 0.020: 90% at 76 m, the drop looks bottomless. | 14, 7 m and 11, 6 m on the two ledges, each smaller than its platform. Goal 34, 9 m, the brightest, so it is the target. |
| 5 | Grey blue for overcast. 0.62 because cloud light is even and not dim. | Neutral grey, so there is little contrast. | Grey, 0.024: 90% at 63 m, the thickest, so the goal appears out of the storm. | Goal 44, 12 m: it has to reach through the fog. |

**Sun direction** (pitch, yaw) sets the time of day: Level 1 (32°, −55°), Level 2 (16°, −72°) almost flat, Level 3 (58°, 38°) a high moon, Level 4 (64°, −22°) from above, Level 5 (48°, 24°).

**What is left dark:** the spawn rooms, side walls and the drops around the platforms have no lamp. In Level 4 the ground room is lit only by the sun and a thin glowing strip. Lamps are on goals, on the Level 4 ledges and in the Level 2 reward room.

**Shadows:** the sun casts soft shadows in Levels 1, 2 and 4. It casts none in Level 3, where the moon is weak and the fire casts the shadows, or in Level 5, where an overcast sky has no sharp ones. No level has more than one light with realtime shadows. Thin floor slabs at ground level cast none (see the frame section).

### Baked, mixed or realtime, and the cost

| Level | Choice | What it costs |
|---|---|---|
| 1 | Realtime sun, one Baked lamp | 1 lightmap (512 px, about 2.2 MB of lighting files), 254 light probes, about 30 s to bake. The lamp cannot change in play. |
| 2 | Realtime sun, one Mixed (Baked Indirect) and one Baked lamp | 2 lightmaps (about 2.9 MB), 328 probes. The Mixed lamp pays twice: baked bounce, plus direct light every frame. |
| 3 | All realtime | No lightmap and no bounce light. The breathing fire is a point light with soft shadows, which draws its shadow casters again for each of six directions every frame. I did not measure Level 3 separately. |
| 4 | Realtime sun, three Baked lamps | 3 lightmaps (256 px, about 1.9 MB), 290 probes. Cheap in play, but I have to bake again after any geometry change. |
| 5 | All realtime | No lightmap. The one lamp breathes, so it cannot be baked, and it casts no shadow to stay cheap. |

In the baked levels, everything that never moves is **Contribute GI**. The player, guards, coins, doors, crushers and bounce pads are not, so they get the baked light from **light probes** laid every 3 m over the floors, at 0.4 m and 2.2 m up. The Lighting Settings asset and the lightmaps are committed beside the scenes.

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | `Door_Open`, and `Door_Close` with the same keys reversed · 0.6 s (36 frames) · 92° | Fast enough not to wait for. The `Hinge` child turns, not the root, and the panel swings away from the player's side. The Level 4 door is turned round, because stairs start right behind it. |
| The curve | 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, rest at 92° | Most of the swing comes early, then it passes the frame by 4.9° and settles, so it feels like it has weight. |
| Close delay · range | 1.5 s after leaving · 3 m | 1.5 s is long enough to walk through at 5 m/s. 3 m means you are clearly at this door. |
| Blend · exit time | 0.08 s · only on Opening → Open and Closing → Closed | A short blend hides the change of state. A clip always finishes, and the bool acts at once from Closed and Open. |
| Animation Events | `Door_Open` 0.02 s `door-open` · `Door_Close` 0.58 s `door-shut` | The latch is heard as it lets go (frame 1) and the thud as the door meets its frame (frame 35). |

The controller has one bool, `Open`, and four states. `Closed` holds the first frame of `Door_Open` at speed 0, and `Open` holds its last one. `Door.SetOpen` is the only place that writes the bool (hashed once with `Animator.StringToHash`), and both the E key and the level intro call it. There is a door in each level, and two in Level 2, one for each route.

**The first two seconds** (`LevelIntro.cs`): the sun goes from 0 to the level's intensity over 1.5 s with `SmoothStep`, and the door opens at 0.9 s. Both are coroutines, so the player can move from the first frame.

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| Coin: 120° a second · 0.12 m at 1.2 bobs a second. Speed pickup: 90° a second · 0.15 m at 1 bob a second | `bobPhase` 0, 1.1, 2.2 … radians (n × 1.1, kept under 2π), numbered along the level | Coins are switched off, not destroyed. Their burst comes from `BurstPool`, 6 prewarmed | A coin turns once in 3 s at any frame rate (I checked 30 and 120 fps). The coin used to be a ball, which looks the same while spinning, so it is now a disc with a glow. The speed pickup moves slower, so the two read differently. |

`PickupSpin` is three lines in `Update`, with no clip and no Animator. Six bursts are enough, because a burst lives 1.2 s and coins in a trail are about 0.6 s apart.

## The frame, in a development build

**Target:** 60 fps, so 16.7 ms a frame.

**How I measured:** Windows Development Builds, 1280 × 720 window, PC quality, Direct3D 11, Intel i7-9850H and NVIDIA Quadro T1000, vSync off and no frame cap. A script of mine that is not in the repo walks the same route through Level 2 (about 12.4 s, 18 coin pickups) and records every frame. I ran the two builds in turn, five times each. The numbers below are the **median of the five runs**. "Before" is commit `d09e9e8`, and "after" is `03ae4ee` (the `FrameStats` fix in `b03153f` is in both builds used for the pictures). Two later changes, a brighter coin glow and a menu label fix, came after the measurements.

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 3.99 ms | 4.06 ms | No real change. Runs of one build differ by more than this, and both are far inside 16.7 ms. |
| Worst frame | 11.04 ms | 10.18 ms | In both builds the Profiler shows slow frames mostly waiting in `DXGI.WaitOnSwapChain` for the last frame to be shown. It is not my code, so I do not count this as an improvement. |
| Batches (median) | 78 | 69 | The thin floor slabs at ground level stopped casting a shadow nobody can see. |
| GC Allocated In Frame, coin pickup frame (median) | 2,141 B | 51 B | The pool, and no `Debug.Log`, `Instantiate`, `Destroy` or new score strings. |

Other readings: 99th percentile frame 9.80 → 9.53 ms. Bytes allocated over the whole walk about 176 KB → 135 KB. No garbage collection ran during the walk in either build, so this game was not yet having collection spikes. A gameplay frame with no pickup still allocates **34 B**, not 0. The Profiler's call stacks show it comes from Unity's Input System (`NativeInputSystem.NotifyBeforeUpdate`, 17 B for each input update), not from a script of mine. Text that appears for the first time also allocates once inside TextMesh Pro, which is why one frame can still reach about 13 KB.

**The one real fix (the pool).** The Profiler's allocation call stacks showed that each A4 coin logged a message with a full stack trace, built strings, called `Instantiate` and formatted the score text. Now `BurstPool` makes the bursts at `Start`, the coin is switched off, and `SetText` writes the numbers. I also removed the boost text string that `GameManager.Update` built ten times a second, and the goal no longer builds its message on every physics step.

| Build before the fix, at a pickup | Build after, at the same pickup |
|---|---|
| ![FrameStats before](Docs/build-framestats-before.png) | ![FrameStats after](Docs/build-framestats.png) |

FrameStats shows one moment (batches change as the camera moves), so its batch numbers differ from the medians in the table.

### Draw calls, and why nothing is marked Batching Static

The props that never move are floors, walls, cover, pads and the goal, with one material for each family: `Floor`, `FloorDark`, `Wall`, `Cover`, `Goal`, `Spawn`, `Strip` and `Landmark`. The project's URP asset has the **GPU Resident Drawer** on, which already draws copies of the same mesh and material together. I tried the usual static batching and measured it on the same route:

| Setup | Median batches |
|---|---|
| Resident drawer on, nothing marked static (this project) | **78** |
| Resident drawer on, props marked Batching Static | 233 |
| Resident drawer off, props Batching Static | 340 |
| Resident drawer and SRP Batcher off, props Batching Static | 353 |
| Resident drawer off, nothing static | 424 |

Static batching helps only when the drawer is off, and even then it stays far behind. Marking the props made my game worse, because the combined meshes can no longer be drawn as copies of one mesh. So I left the drawer on, did not mark them Batching Static, and lowered the 78 with the shadow change instead (78 → 69).

**About the counters:** Unity 6000.6 no longer records `Batches Count`. The recorder still says it is valid and reads 0. `FrameStats` uses it when it has a value (as it should in 6.3, which I could not test), and otherwise adds up the draw call counters, of which `BRG Draw Calls Count` is the resident drawer. The Profiler's Rendering module in this version also leaves those draws out and shows 0 draw calls, so my batch numbers come from the counters and not from that window.

| Worst frame, CPU module | Rendering module in 6000.6 |
|---|---|
| ![A slow frame waiting for the swap chain](Docs/profiler-worst-frame.png) | ![The Rendering module](Docs/profiler-rendering.png) |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My sun is Realtime in every level because the intro fades it up, so it adds no baked bounce and its shadows are drawn again every frame. The Level 4 goal lamp is Baked. It costs lightmap memory and bake time, it cannot flicker or move, and it reaches the player only through light probes, so I must bake again after every geometry change.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The bool `Open` only says which way the door should be. `Closed` and `Open` hold a pose, and `Opening` and `Closing` play the two clips. The swing stays out of C# because its ease and overshoot are curve keys I can see and tune, and each sound sits on an exact frame of its clip. The script only decides when: E, the intro and the close delay.

3. **What allocated in my Update, and what the fix was:** In `Update`, `GameManager` built a new boost string ten times a second while a boost ran. The bigger cost was every coin: a log with a stack trace, `Instantiate`, `Destroy` and a new score string, about 2,141 B a pickup. Now bursts come from a pool, coins are switched off and `SetText` writes the numbers. A pickup frame is 51 B, from the Input System.

4. **My worst frame before the fix: what it was, what caused it, what it became:** It was 11.04 ms, the median worst of five runs. In a Profiler run, a slow 9.09 ms frame spent 7.22 ms in `DXGI.WaitOnSwapChain`, waiting for the screen. In four of the five runs the worst frame was not a pickup, and no run had a garbage collection. After the fix it was 10.18 ms, with the same kind of wait, so I do not credit the pool.

5. **What I cut, and why (Part D):** I left out a camera fly-over at the start of each level. The player must be able to move during the intro, and movement here follows the camera's direction, so a moving camera could change what W does in the middle of a step. The rising sun and the opening door already point the way, and there is nothing to sit through on a retry.

## Credits

- Sound effects (pickup, hit, button, win, lose, checkpoint, guard hum, goal beacon, door open, door shut) · Mohsin Raza Ojla · made with `Docs/make_audio.py` from sine waves and noise, no samples · in this repo · free to use
- Music loop (`music.wav`) · Mohsin Raza Ojla · made with the same script · in this repo · free to use
- Liberation Sans (the TextMesh Pro font) · Red Hat, Inc. · comes with the TextMesh Pro essentials in Unity · SIL Open Font License 1.1
- Lecture 11 shapes for the lighting script, the door, the pickup, the pool and FrameStats, and the earlier lecture scripts · CS464 course material
- The levels come from my Assignment 01, and the game from Assignments 03 and 04
