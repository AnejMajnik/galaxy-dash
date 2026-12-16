# Galaxy Dash - Game Concept

## Core Gameplay
A 2D platformer set in space where you must jump between rotating celestial bodies (planets) without dying. The challenge comes from timing your jumps correctly as the planets rotate at different speeds.

### Key Mechanics
- **Jump Direction**: You jump radially outward from the planet you're standing on
- **Rotation Inheritance**: Player rotates with planet's rotation speed AND direction while standing on it
- **Gravity**: Toggleable gravity pulls toward nearest planet when jumping (G key)
- **Camera**: Camera smoothly follows player's current planet, centering on it
- **Planet Collision**: Landing detection works even when gravity is OFF

### Visual Style
- 2D side-scrolling perspective
- Celestial bodies drawn procedurally (no external assets needed)
- Player character with jump direction indicator arrow
- Stars in the background for depth
- Clean, solid planet designs with static surface details

---

# Current Progress

## ✅ Completed
- Set up C# project with raylib-cs NuGet package
- Created proper project structure with separate classes:
  - `Game.cs` - Main game manager and loop
  - `Planet.cs` - Planet class with procedural rendering
  - `Player.cs` - Player physics, jumping, and gravity
- **All graphics are procedural** - no external assets required!
- 4 unique planet types drawn procedurally:
  - Blue Gas Giant with storm spots
  - Red Rocky Planet with craters
  - Green Vegetated Planet with continents
  - Icy Ringed Planet with rings
- Created procedural astronaut player character
- Background stars with twinkling effect
- Jump direction indicator arrow (shows where you'll jump)
- Gravity toggle (G key)
- **Restart functionality** (R key to reset game)

## ✅ Phase 1: Collision & Rotation Direction - COMPLETE
- [x] Added minimum distance check when spawning planets (no overlap)
- [x] Added random rotation direction (50/50 clockwise or counter-clockwise)
- [x] Planets now have `RotationDirection` property (-1 or +1)

## ✅ Phase 2: Camera System - COMPLETE
- [x] Camera centers on player's current planet
- [x] Smooth lerp-based camera transitions between planets
- [x] Camera resets instantly on landing (no lag)
- [x] If no planet assigned, camera stays fixed at last position
- [x] Fixed camera offset formula: `offset = planetPos - screenCenter`

## ✅ Phase 3: Smooth Planet Transition - COMPLETE
- [x] When landing, smoothly interpolate to new planet (3 seconds)
- [x] Player position interpolates between old and new planet centers
- [x] Rotation angle updates smoothly during transition
- [x] Handles edge cases properly

## ✅ Phase 4: Collision Detection Fix - COMPLETE
- [x] Added `CheckForLanding()` for jumping players (with/without gravity)
- [x] Added `FindNearestPlanet()` for non-jumping state (gravity-off case)
- [x] Player can land on planets even when gravity is OFF
- [x] Continuous planet switching while not jumping

## ✅ Phase 5: Camera Smooth Transition - COMPLETE
- [x] Removed instant camera snaps on landing
- [x] Added smooth lerp-based camera transitions (1.6x speed)
- [x] Camera now smoothly glides to new planet when landing
- [x] Same timing/logic for when transitions happen

## ✅ Phase 6: Visual Fixes - COMPLETE
- [x] Fixed jump direction arrow stuck at initial position after landing
- [x] Arrow now correctly updates based on current planet angle
- [x] Arrow points radially outward in all coordinate systems

## ✅ Phase 7: Planet Spacing Improvements - COMPLETE
- [x] Increased spawn distance from 100-300 to 350-750 units
- [x] Better angle distribution (2.5π/6 with more randomness)
- [x] Increased collision buffer from 30 to 50 pixels
- [x] Updated death detection from 1000 to 1500 units

## ✅ Phase 8: Moving Planets - COMPLETE
- [x] Added velocity and direction properties to Planet class
- [x] Implemented planet movement across screen at random angles
- [x] Added spawner for planets outside viewport pointing toward center
- [x] Track visible planets based on camera position and size
- [x] Spawn new planets when count drops below 3 (MinVisiblePlanets)
- [x] Player's current planet stops moving automatically
- [x] Planet resumes moving when player jumps off (preserves original velocity)
- [x] Starting planet also moves when player leaves (random velocity)
- [x] Cleanup planets that move too far off screen (>2000 units from center)
- [x] Visual motion trail indicator for moving planets

## ✅ Phase 9: Enhanced Planet Dynamics - COMPLETE
- [x] Increased rotation speed to 0.5-1.0 rad/s (was 0.3-0.7)
- [x] All planets including starting planet now have random movement velocity
- [x] More dynamic planet rotation and movement overall

## ✅ Phase 10: Improved Planet Spawning - COMPLETE
- [x] Increased spawn distance from viewport center to 1000-1600 units (was 600-1000)
- [x] Planets now appear further outside the viewport before spawning
- [x] No more planets appearing at screen edge

## ✅ Phase 11: Smooth Planet Movement - COMPLETE
- [x] Added acceleration/deceleration system for smooth planet movement
- [x] Planets ease into motion when spawned (start from zero velocity)
- [x] Planets ease to stop when player lands (decelerate smoothly)
- [x] Current velocity lerps toward target velocity at 3.0x speed per second
- [x] No more jarring instant starts or stops

## ✅ Phase 12: Off-Screen Death Timer - COMPLETE
- [x] Added timer tracking time player spends off-screen without landing
- [x] Game restarts after 3 seconds of being off-screen (MaxTimeOffScreen)
- [x] Visual countdown timer displayed on screen with color changes:
  - White when >1.5s remaining
  - Red when <1.5s remaining
  - Bright red when <0.5s remaining
- [x] Timer resets to zero when player stands on a planet (using CurrentPlanet)
- [x] Increased planet cleanup distance to 3500 units (was 2000) so planets stay visible longer for aiming

## ✅ Phase 13: Fixed Planet Spawning - COMPLETE
- [x] Spawn planets relative to player's current position instead of fixed screen center
- [x] Limit spawn rate to 1 planet per frame (prevents massive spawning bursts)
- [x] Initial planets spread over larger area (600-1400 units from center, was 350-750)
- [x] No more 50+ planets accumulating when traveling far

## ✅ Phase 14: Total Planet Pool - COMPLETE
- [x] Track TOTAL planet count instead of visible count for spawning decisions
- [x] Maintain minimum 6 total planets in the game (MinTotalPlanets)
- [x] Planets can be off-screen but still count toward the pool
- [x] No more chain reaction spawning when planets are temporarily off-screen
- [x] Cleanup checks distance from PLAYER'S position, not fixed center
- [x] Debug logging: only prints when planets are despawned

---

# Project Structure
```
galaxy-dash/
├── RaylibDemo.csproj      # Project file
├── Program.cs             # Entry point
├── agents.md              # This document
├── assets/                # SVG graphics folder (unused - procedural rendering)
│   ├── player.svg
│   ├── planet_1.svg       # Blue Gas Giant
│   ├── planet_2.svg       # Red Rocky Planet
│   ├── planet_3.svg       # Green Vegetated Planet
│   └── planet_4.svg       # Icy/Ringed Planet
└── Game/                  # Game logic classes (properly separated)
    ├── Game.cs            # Main game manager, camera, planet spawning
    ├── Player.cs          # Player physics, jumping, gravity, landing detection
    └── Planet.cs          # Planet class with procedural rendering and rotation

```

## Key Classes
### `Game.cs`
- Manages game loop (update/draw)
- Spawns 6 planets in viewport area with collision detection
- Handles camera offset calculation and smooth transitions
- Manages gravity toggle state
- Detects death (player falls too far from all planets)

### `Player.cs`
- Player physics: velocity, position, jumping
- Lands on planets via `CheckForLanding()` and `FindNearestPlanet()`
- Rotates with current planet while standing on it
- Jump direction indicator arrow
- Procedural astronaut rendering

### `Planet.cs`
- Planet properties: position, radius, rotation speed/direction
- Procedural rendering for 4 unique types:
  - Blue Gas Giant with storm spots
  - Red Rocky Planet with craters
  - Green Vegetated Planet with continents
  - Icy Ringed Planet with rings

## Technical Notes
- Using raylib-cs for rendering (v3.5.0)
- Target: 60 FPS
- Window size: 1600x900
- Rotation speeds: 0.3 - 0.7 rad/s (absolute value, direction stored separately as -1 or +1)
- Gravity strength: 300 (tunable for floaty feel)
- Camera follow: Smooth lerp with 3x speed, instant reset on landing
- Camera offset formula: `offset = planetPosition - screenCenter`
- Player starts at angle -π/2 (top of first planet)
- Landing tolerance: radius + 5 pixels
- **All graphics are procedural** - no external assets required!

---

# How to Run
```bash
cd /home/anej/Projects/galaxy-dash
dotnet run
```

**Controls:**
- **SPACE** - Jump (radially outward from current planet)
- **G** - Toggle gravity on/off
- **R** - Restart/Reset game

Press SPACE to jump between planets!

## Next Steps / Future Enhancements
- [ ] Tune jump force, gravity strength, and rotation speeds for better gameplay feel
- [ ] Add score system (planets visited)
- [ ] Add timer or challenge modes
- [ ] Implement death animations/recovery
- [ ] Add sound effects (jump, land, ambient space sounds)
- [ ] Add more planet types or variety

