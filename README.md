# 🐱 Cat Defender

A 2D tower-survival game built in Unity, where cats defend a door against endless waves of enemies. Developed as a personal project to practice clean C# architecture, gameplay systems, and performance optimization.

**🎮 [Play Demo](https://youtu.be/dkpEFVYQPD8)** · **📱 [Download APK](https://drive.google.com/file/d/1QfJa0iNMNH9fWj7OBSPXtogOSwXfZ1li)**

---

## About

Cat Defender is a tower-defense-style game: place cats around a door, each cat auto-attacks the nearest enemy in range, and you must survive escalating waves — including boss waves — while managing an in-game economy (shop, upgrades, inventory).

## Features

- **Wave-based enemy spawning** — data-driven wave configuration (`WaveData`) supporting normal enemies, boss-every-X-enemies, and boss-only waves, all tunable from the Inspector without touching code
- **Auto-targeting combat** — cats detect and engage the nearest enemy automatically
- **Leveling & progression** — cats level up with configurable stat growth curves (linear or exponential)
- **Shop & inventory system** — buy, place, and upgrade cats between battles
- **Save/Load** — persistent player progress across sessions
- **Object pooling** — enemies and bullets are pooled instead of instantiated/destroyed, keeping performance stable even at high enemy counts
- **Blocker mechanic** — enemies can be intercepted by blocker units before reaching the door

## Tech Highlights

| Concept | Where it's used |
|---|---|
| **Object Pooling** | `EnemyPoolManager` — dictionary-mapped pools per enemy prefab using `UnityEngine.Pool.ObjectPool<GameObject>` |
| **Factory Pattern** | `CatFactory` — centralizes cat instantiation logic |
| **Strategy Pattern** | `ITargetFinder` (targeting strategy) and `IStatGrowth` (Linear vs Exponential stat scaling) — swappable behavior via interfaces |
| **Interface Segregation** | `IDamageable` — shared by doors and blocker units so combat logic doesn't need to know the concrete type |
| **Manual Dependency Injection** | `CatShooter.Awake()` wires up its `ITargetFinder` and `IWeapon` dependencies explicitly |
| **Data-driven design** | `CatData` and `WaveData` as `ScriptableObject`/serializable configs, editable without recompiling |
| **Event-driven updates** | `EnemyHealth.OnDeath` event drives wave-completion logic instead of polling every frame |

## Tech Stack

- **Engine:** Unity 6000.5.2f1
- **Language:** C#
- **Rendering:** 2D (Physics2D, Sprite-based)
- **UI:** TextMesh Pro

## Project Structure

```
Assets/Scripts/
├── Cat/          # Cat combat, targeting, stat growth, factory
├── Enemy/        # Enemy AI, health, pooling, wave management
├── Door/         # Damageable door, health UI, game result
├── Loby/         # Lobby, cat placement, shop
├── TabCat/       # Cat selection UI
└── TabShop/      # Shop & wallet UI
```

## How to Run

1. Clone the repository
2. Open with **Unity 6000.5.2f1** (or later)
3. Open the main scene under `Assets/Scenes/`
4. Press Play

## Links

- 🎥 Demo video: https://youtu.be/dkpEFVYQPD8
- 📱 Android APK: https://drive.google.com/file/d/1QfJa0iNMNH9fWj7OBSPXtogOSwXfZ1li

## Author

**Hoàng Hữu Hậu** — [github.com/triph204](https://github.com/triph204)
