# PathToHeaven

A roguelike board crawler with auto-battler combat, built in Unity 6.0 for mobile (WebGL).

## About

You are a hero attempting to climb 777 laps toward salvation. Each lap is a circular board of spaces — battles, shops, rest stops, stat boosts, and chance events. Combat is automatic: you choose your class, gear, and skills, then watch your hero fight. Runs are permadeath, but permanent progression carries forward between attempts.

**Core loop:**
1. Choose a class and equip gear from your stash
2. Roll dice to move around a circular board
3. Fight enemies, visit shops, face bosses, trigger events
4. Level up and pick skills to build your strategy
5. Collect gear, keep one piece per run, earn essence for permanent upgrades
6. Fail, then start again stronger

## Features

- **3 Playable Classes**, each with unique skills and playstyles:
  - **Shadowblade (Rogue)** — Dodges, counters, bleeds, poisons, and backstabs. Agility-focused.
  - **Spellweaver** — Arcane stacks, lightning, fire, frost, and shields. Intellect-focused.
  - **Paladin** — Holy shields, self-healing, and turning defense into damage. Strength-focused.
- **Auto-battler combat** — Skills trigger automatically based on chances and conditions.
- **Skill trees** — Skills have prerequisites, modifiers, and synergies. Invest in a build to unlock deeper abilities.
- **Gear system** — Equipment slots (weapon, off-hand, body, jewelry, trinket), rarities, star ratings, item levels, and soulbound items kept for good.
- **Permanent progression** — Essence lets you buy stat boosts between runs. Collected gear goes to your stash and can be equipped at the start of future runs.
- **Run continuity** — Pause mid-run, close the app, resume later from the exact same spot.

## Project Structure

```
Assets/
├── Editor/
│   ├── BuildWebGL.cs                 # WebGL build automation
│   └── RogueBoardSceneBaker.cs       # Bakes runtime UI into scene
├── Resources/
│   ├── Characters/                   # Enemy and character sprites
│   └── Icons/                        # Equipment slot and rarity icons
├── Scenes/
│   ├── MainMenu.unity                # Main menu scene
│   └── SampleScene.unity             # Main game scene (board + combat + UI)
├── Scripts/
│   ├── Design/                       # Design docs, feedback notes, skill plans
│   ├── Editor/                       # Editor tools (scene setup, menu creation)
│   ├── Menu/
│   │   └── MainMenuManager.cs        # Main menu navigation
│   └── RogueBoard/                   # Core game code (no UnityEngine in rules)
│       ├── GameData.cs               # Data types: SaveData, RunData, MetaData, HeroStats
│       ├── Classes.cs                # Class definitions and affinity
│       ├── Skills.cs                 # All class skills, modifiers, and level-up offers
│       ├── RunRules.cs               # Core game rules (movement, turns, lap progression)
│       ├── Combat.cs                 # Auto-battler combat logic
│       ├── BoardGenerator.cs         # Circular board layout and space placement
│       ├── ChanceEvents.cs           # Random events and their outcomes
│       ├── ItemData.cs               # Equipment definitions, slots, rarities
│       ├── Equipment.cs              # Gear application, soulbound, stash management
│       ├── ShopPopup.cs              # Shop offers: gear, potions, stat boosts, black market
│       ├── HeroPower.cs              # Essence upgrades and permanent stat boosts
│       ├── WorldRules.cs             # Lap scaling, boss rules, essence rewards
│       ├── SaveSystem.cs             # JSON save/load with run continuity
│       ├── GameController.cs         # Unity controller: builds UI, handles input, manages state
│       ├── LandscapeView.cs          # Board scroll, camera, token animation
│       ├── BattleStage.cs            # Combat UI: sprites, animations, health bars
│       ├── EventPopups.cs            # Popups: skill selection, events, rewards, level-up
│       └── ...                       # Supporting UI and utility scripts
├── Settings/                         # URP rendering settings
└── WebGLTemplates/                   # Custom WebGL build template
```

## Getting Started

### Open the Project

1. Open Unity 6.0 and load this project.
2. Open `Assets/Scenes/MainMenu.unity` for the main menu, or `Assets/Scenes/SampleScene.unity` for the game.

### Run the Game

The game is fully runtime-built — no manual scene setup required.

1. Open **SampleScene**.
2. Press **Play**.
3. The `GameController` component builds the board, UI, and all systems automatically.

### Build for WebGL

Run the build tool from the Unity Editor menu: **Tools → RogueBoard → Build WebGL**. This packages the game with the custom WebGL template.

## Core Systems

### Board & Movement

The board is a circular track of spaces. Each turn you roll two dice and move that many spaces. Space types:

- **Battle** — Fight a regular enemy
- **Boss** — Defeat a boss; choose between a skill or gear as reward
- **Shop** — Buy gear, potions, or stat boosts
- **Stat Boost** — Gain a temporary stat increase for the run
- **Rest** — Heal or recover
- **Treasure** — Earn gold or loot
- **Chance Event** — Random scenarios with choices and rewards
- **Start** — Crossing Start completes a lap; earn bonus essence based on lap count

### Combat

Combat is fully automatic. Your hero attacks each turn; enemies respond. Skills trigger based on their chances and conditions. Key mechanics:

- **Stats**: HP, Attack, Defense, Speed
- **Skills**: Each class has base skills and modifiers that enhance them
- **Triggers**: Many skills have a percentage chance to activate (e.g., Chain Lightning has a chance each attack to hit all enemies)
- **Stacks**: Some skills build stacks that persist through a battle, enhancing damage or triggering effects

### Progression

**Within a run:**
- Level up by defeating enemies → choose skills from random offers
- Buy gear and stat boosts in shops
- Collect loot; keep one piece at run's end

**Between runs:**
- Earn **essence** from completing laps and defeating bosses
- Spend essence on permanent stat boosts (Health, Attack, Defense)
- Pulled gear goes to your **stash**; equip up to 6 pieces at run start
- **Soulbound** items are permanently kept and carried into every run
- Upgrade equipment **slots** to accept higher-level gear
- **Smithing stones** from breaking gear can be used for upgrades

## Development Notes

- The core game rules (`RunRules`, `Combat`, `BoardGenerator`, `Skills`, etc.) contain no `UnityEngine` code and can be unit-tested independently.
- Save data is stored as JSON in `Application.persistentDataPath`.
- Enemy scaling is tuned for long runs up to 777 laps; stats increase gradually per lap.
- Skills are defined as data in `Skills.cs` with template text that is formatted with numbers at runtime.

## License

All rights reserved.
