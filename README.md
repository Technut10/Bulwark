# Bulwark

**An Overwatch-inspired tank hero ability sandbox, built in Unity.**

Created by Anthony Putman (Technut10) · Started 10/20/2026

<!-- TODO: Add a GIF of Bulwark in action here once the abilities have visuals -->
<!-- TODO: Add a "Play it in your browser" link once the WebGL build is live -->

---

## About

Bulwark is an original, magnet-themed tank hero designed and built from scratch as a portfolio project. The goal is a small, polished sandbox that shows off clean, extensible gameplay code: a full hero kit, AI bots to fight, and systems that work together instead of standing alone.

The whole kit is built around one shared mechanic, **Charge**, so the abilities combo into each other.

## The Hero Kit

| Ability | Description |
|---|---|
| **Charge** (core mechanic) | Gauntlet hits build Charge stacks on enemies. Stacks fade over time. Charged enemies become targets for the ultimate. |
| **Magnetic Gauntlet** (primary fire) | Short-range magnetic bursts that deal damage and build Charge. |
| **Polarity Shield** (ability 1) | Raises a barrier for 3 seconds that absorbs up to 300 damage. For the first 0.4 seconds, projectiles are reflected back at whoever fired them. 8-second cooldown after it drops. |
| **Magnetic Tether** (ability 2) | Latch onto an enemy to pull them in or pull yourself to them. It can also latch onto walls and objects for mobility. |
| **Gauntlet Throw** (ultimate) | Bulwark throws his gauntlet, which flies from one charged enemy to the next, hitting each one, then snaps back to his hand. |

### Perks

| Tier | Option A | Option B |
|---|---|---|
| **Minor** | **Lingering Charge:** Charge stacks fade more slowly. | **Magnetic Recovery:** Tethering an enemy restores some shield health. |
| **Major** | **Reverse Polarity:** The tether can push enemies away as well as pull them. | **Overload Tether:** Tethering an enemy gives them full Charge instantly. |

## Tech Stack

- **Unity 6** with the Universal Render Pipeline (URP)
- **C#**
- **Unity Input System** for player controls
- **AI Navigation** (NavMesh) for bot pathfinding

## Architecture Highlights

### Ability System
- **`Ability`**: a base class that handles input, cooldowns, and an `Activated` event. A typed version, `Ability<TData>`, gives each ability its own data class without casting.
- **`AbilityData`**: ScriptableObjects that hold each ability's tunable numbers, so balance changes happen in the Inspector without touching code.
- Abilities can choose when their cooldown starts. Most start on activation, while the shield starts its cooldown when it drops. The base class supports this without changing existing abilities (open/closed principle).

### Combat
- **`Health`** and **`Charge`** are small, reusable components with events (`Damaged`, `Died`, `StacksChanged`), so other systems react to them without being tightly coupled (observer pattern).
- **`Projectile`** tracks its owner, so it never hits the bot that fired it, and supports being reflected, which transfers ownership to the reflector.

### Polarity Shield
- **`PolarityShield`**: the ability. It raises the barrier on right-click and can't be activated while the barrier is already up. Its cooldown starts when the barrier drops, not when it's raised.
- **`ShieldBarrier`**: the barrier itself. It tracks its own health and how long it's been up. During the 0.4-second reflect window, it sends projectiles back at the shooter's chest and makes Bulwark the new owner; after that, it blocks them and takes their damage. It fires a `Lowered` event when it times out or breaks, and the ability listens for that to start the cooldown (observer pattern).
- Projectiles check for a shield before checking for health, so shots that hit the barrier never damage the player behind it.

### AI
- **`ChaserBot`**: chases the player using a NavMeshAgent. It recalculates its path every 0.25 seconds instead of every frame, for better performance with many bots.
- **`ShooterBot`**: an enum-based **state machine** with Chase, Attack, and Retreat states, chosen each frame based on distance to the player. Each frame it decides its state first, then acts on it.

### Design Principles
- **Composition over inheritance:** bots, health, charge, and test feedback are separate components on the same GameObject, each with one job.
- **Data-driven design:** tuning values live in assets, not in code.
- **Event-driven communication** between systems.

## Getting Started

### Requirements
- Unity 6 (LTS) via Unity Hub
- Git and [Git LFS](https://git-lfs.com/)

### Setup
```bash
git lfs install
git clone https://github.com/Technut10/Bulwark.git
cd Bulwark
git lfs pull
```

1. In Unity Hub, choose **Add → Add project from disk** and select the `Bulwark` folder.
2. Open the project. The first import may take a few minutes.
3. Open the arena scene from **Assets/Scenes** and press Play.

### Controls

| Input | Action |
|---|---|
| WASD | Move |
| Mouse | Look |
| Space | Jump |
| Left click (hold) | Magnetic Gauntlet |
| Right click | Polarity Shield |
| *TBD* | Magnetic Tether |
| *TBD* | Gauntlet Throw (ultimate) |

## Project Structure

```
Assets/
├── Prefabs/          # Projectile and other reusable objects
├── Scenes/           # Test arena
└── Scripts/
    ├── Abilities/    # Ability base classes, data, and hero abilities
    ├── AI/           # ChaserBot, ShooterBot
    ├── Combat/       # Health, Charge, Projectile, TestDummy
    └── Player/       # First-person controller
```

## Roadmap

- [x] **Week 1:** Project setup and first-person movement
- [x] **Week 2:** Ability system, Magnetic Gauntlet, Health, and Charge
- [x] **Week 3:** Test arena, ChaserBot, ShooterBot, and projectiles
- [ ] **Week 4:** Polarity Shield and Magnetic Tether
  - [x] Polarity Shield
  - [ ] Magnetic Tether
- [ ] **Week 5:** Ultimate and perks
- [ ] **Week 6:** Visual and audio polish, HUD, automated tests (Unity Test Framework), CI/CD with GitHub Actions and GameCI, and a playable WebGL build

## Back Story

### Bulwark, a lone wolf.

<!-- TODO: Write Bulwark's backstory -->

## Author

**Anthony Putman** (Technut10)

- GitHub: [github.com/Technut10](https://github.com/Technut10)
- Portfolio: [anthonyputman.com](https://anthonyputman.com)

## Disclaimer

Bulwark is an original fan-made hero created as a personal portfolio project. It is inspired by Overwatch 2 but is not affiliated with, endorsed by, or sponsored by Blizzard Entertainment.
