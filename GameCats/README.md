# GameCats 2D Platformer Project

## Overview
This project is a 2D pixel platformer game featuring cats as the main characters. Players can choose from three unique cat characters, each with distinct abilities, and navigate through various levels filled with enemies and bosses.

## Folder Structure
The project is organized into a clear folder structure to facilitate easy navigation and management of assets, scripts, and scenes.

```
Assets
├── _Game
│   ├── Animations
│   │   ├── Player
│   │   ├── Enemies
│   │   ├── Bosses
│   │   └── UI
│   ├── Art
│   │   ├── Characters
│   │   ├── Enemies
│   │   ├── Bosses
│   │   ├── Tilesets
│   │   ├── Backgrounds
│   │   └── UI
│   ├── Audio
│   │   ├── Music
│   │   └── SFX
│   ├── Materials
│   ├── Prefabs
│   │   ├── Player
│   │   ├── Enemies
│   │   ├── Bosses
│   │   ├── Level
│   │   └── UI
│   ├── Scenes
│   │   ├── Boot.unity
│   │   ├── MainMenu.unity
│   │   ├── CharacterSelect.unity
│   │   ├── Level_01.unity
│   │   ├── Level_02.unity
│   │   ├── Level_03.unity
│   │   └── FinalLevel.unity
│   ├── ScriptableObjects
│   │   ├── Characters
│   │   ├── Enemies
│   │   ├── Bosses
│   │   └── Levels
│   ├── Scripts
│   │   ├── Core
│   │   │   ├── GameManager.cs
│   │   │   ├── GameState.cs
│   │   │   └── ServiceLocator.cs
│   │   ├── GameFlow
│   │   │   ├── SceneLoader.cs
│   │   │   └── SelectedCharacterService.cs
│   │   ├── Data
│   │   │   ├── CharacterData.cs
│   │   │   ├── EnemyData.cs
│   │   │   ├── BossData.cs
│   │   │   └── LevelData.cs
│   │   ├── Player
│   │   │   ├── PlayerController.cs
│   │   │   ├── PlayerHealth.cs
│   │   │   ├── PlayerCombat.cs
│   │   │   ├── PlayerAbilityController.cs
│   │   │   └── GroundChecker.cs
│   │   ├── Combat
│   │   │   ├── IDamageable.cs
│   │   │   ├── IAttacker.cs
│   │   │   ├── DamageHitbox.cs
│   │   │   └── Projectile.cs
│   │   ├── Enemies
│   │   │   ├── EnemyController.cs
│   │   │   ├── EnemyHealth.cs
│   │   │   └── EnemyState.cs
│   │   ├── Bosses
│   │   │   ├── BossController.cs
│   │   │   ├── BossHealth.cs
│   │   │   └── BossArenaTrigger.cs
│   │   ├── Levels
│   │   │   └── LevelManager.cs
│   │   ├── UI
│   │   │   ├── MainMenuUI.cs
│   │   │   ├── CharacterSelectUI.cs
│   │   │   ├── HUDController.cs
│   │   │   ├── PauseMenuUI.cs
│   │   │   ├── DeathScreenUI.cs
│   │   │   └── VictoryScreenUI.cs
│   │   ├── Audio
│   │   │   └── AudioManager.cs
│   │   ├── Save
│   │   └── Utilities
│   └── Settings
```

## Basic C# Classes
The project includes essential C# classes that define the core functionality of the game:

1. **GameManager.cs**: Manages game states and transitions.
2. **GameState.cs**: Enum defining various game states.
3. **ServiceLocator.cs**: Provides access to game services.
4. **SceneLoader.cs**: Handles scene loading.
5. **SelectedCharacterService.cs**: Manages selected character data.
6. **CharacterData.cs**: Holds character configuration.
7. **EnemyData.cs**: Holds enemy configuration.
8. **BossData.cs**: Holds boss configuration.
9. **LevelData.cs**: Holds level configuration.
10. **PlayerController.cs**: Manages player movement and actions.
11. **PlayerHealth.cs**: Manages player health.
12. **PlayerCombat.cs**: Handles player combat actions.
13. **PlayerAbilityController.cs**: Manages special abilities.
14. **GroundChecker.cs**: Checks if the player is grounded.
15. **IDamageable.cs**: Interface for damageable entities.
16. **IAttacker.cs**: Interface for attackable entities.
17. **EnemyController.cs**: Manages enemy behavior.
18. **EnemyHealth.cs**: Manages enemy health.
19. **BossController.cs**: Manages boss behavior.
20. **LevelManager.cs**: Manages level transitions and player spawn.
21. **MainMenuUI.cs**: Manages main menu UI interactions.
22. **HUDController.cs**: Manages HUD display.
23. **AudioManager.cs**: Manages audio playback.

## Prefab Templates
The project includes prefab templates for:
- Player
- Enemies (Slime, Flying Bat, Forest Goblin)
- Bosses (Giant Mushroom, Forest Troll, Dark Owl, Shadow Cat)
- UI (Main Menu, HUD, Pause Menu, Death Screen, Victory Screen)

## Scene Templates
The project includes scene templates for:
- Boot.unity
- MainMenu.unity
- CharacterSelect.unity
- Level_01.unity
- Level_02.unity
- Level_03.unity
- FinalLevel.unity

## Conclusion
This README provides an overview of the project structure and essential components for the 2D platformer game. It serves as a guide for developers to understand the organization and functionality of the game.