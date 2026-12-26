[logo]: https://github.com/k10czar/K10/raw/master/icon.png "Logo"
![K10][logo]

A library of runtime systems and editor tools for Unity.

Scratched with [**Dungeonland**][DL]

Started on [**Star Vikings**][SV]

Perfected in [**Relic Hunters Legend**][RHL]

[DL]: https://www.youtube.com/watch?v=yxM9N1xOBqQ
[SV]: https://www.starvikings.com
[RHL]: https://www.relichunters.com.br

Battle-tested in [**Hell Clock**][HC] and its expansion [**Cursed War**][CW]

[HC]: https://store.steampowered.com/app/1782460/Hell_Clock/
[CW]: https://store.steampowered.com/app/3774910/

Still evolving...

## 🧰 Requirements

Only **Unity UI** (`com.unity.ugui`).

## 🤝 Extends other plugins

None of these is required. When your project has them, K10 adds to what they do: Addressables, Mathematics, Burst, NaughtyAttributes, DOTween, the Input System, TextMesh Pro, VFX Graph and the Microsoft GDK.

## 📥 Install

Add it as a submodule of your Unity project's repository:

```
git submodule add https://github.com/k10czar/K10.git "Assets/Plugins/K10/Core"
```

## 🗺️ What is inside

### Runtime

| Folder | What it holds |
|---|---|
| `Common/EventSystem` | Events, validators and observable states |
| `Common/Algorithm`, `Common/Utils` | Blackboard, cached collections, semaphores, random and general helpers |
| `Common/IO`, `Common/Serialization` | File and PlayerPrefs persistence, binary serialization |
| `Common/Math` | Geometry, interpolation and physics helpers |
| `Services` | Service locator, random and pooled spawning services |
| `Automation` | Operations, conditions and moments set up in the inspector |
| `Executables` | Find objects or materials and run actions on them |
| `Interactables` | Interactors, interactables, triggers and validators |
| `HashedSO` | ScriptableObject collections with stable ids and soft references |
| `Attributes` | Inspector attributes: read only, scene selector, bit masks and more |
| `Addressables`, `Asset` | Lazy and hybrid asset references |
| `Input` | Input groups and gestures |
| `DebugSystem` | Logs by category and on-screen notifications |
| `DebugMenu` | One in-game debug menu (F1) where each system adds its own buttons, toggles and lists |
| `Optimizations`, `ScreenVisibilitySystem` | Load balancing, mesh combining, statistics and screen visibility checks |
| `Porting` | Platform and hardware tiers, scaling per platform, Xbox (GDK) and Google Play services |
| `Camera`, `GuiOrganizer`, `Trees` | Camera shake and facing, simple layout organizers, enum trees |

### Editor

| Folder | What it holds |
|---|---|
| `Editor/GUI`, `Editor/SkyxEditor` | Building blocks for custom inspectors and windows |
| `Editor/Inspector` | Property drawers and inspector extensions |
| `Editor/Reports` | Texture density and UI texture reports |
| `Editor/Utils` | Define symbols, component search, editor icon and style catalogs |

## 🔌 Works with

[**Unity Health Metrics**](https://github.com/k10czar/UnityHealthMetrics): with `HEALTH_METRICS` and `CODE_METRICS` defined, K10's own measures show up in its panel.

## 🧩 More K10 modules

- [**Audio Tools**](https://github.com/k10czar/K10-Audio)
- [**Unity Shipyard**](https://github.com/k10czar/UnityShipyard): build, check and ship to Steam
- [**Unity Health Metrics**](https://github.com/k10czar/UnityHealthMetrics): how your game runs on a player's machine

## 🗑️ Remove the submodule

```
git submodule deinit -f "Assets/Plugins/K10/Core"
git rm -f "Assets/Plugins/K10/Core"
rm -rf ".git/modules/Assets/Plugins/K10/Core"
```

Then commit your project.
