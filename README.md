# Second Hand Treasure



**[Play in your browser on itch.io](https://steviegw.itch.io/second-hand-treasure)**



A museum heist game developed for the GMTK Game Jam 2026.


After learning that a local museum's collection is worth millions, Robin Temu Sam decides to help himself to a few artifacts. 
Unfortunately, he only has a few minutes to get away with it.
Navigate museum exhibits, evade guards and security cameras, solve environmental puzzles, and steal as much as possible before time runs out.



<p align="center">
    <img src="Visuals/Gameplay.gif" alt="Second Hand Treasure gameplay" width="800">
    <br>
</p>



## About



Second Hand Treasure was developed by a team of four during the GMTK Game Jam 2026 using Unity and C#.
The game features 19 rooms across four level packs, with randomized room ordering, 
several minigames, and a variety of security systems and environmental obstacles.



<p align="center">
  <img src="Visuals/level-pack.png" alt="Level pack selection menu" width="650">
  <br>
  <em>Level selection and unlockable room packs.</em>
</p>



This repository contains the game jam submission with some post-jam cleanup, extra levels, and project reorganization.

## Technical Highlights



### Voxel-based navigation



Each room is represented by an 8 × 8 × 8 voxel grid. This provides a common representation of 
the environment for player movement, enemy navigation, and interactions with movable objects.



Pathfinding uses a custom A\* implementation with a binary heap priority queue. 
Movement costs account for elevation changes and environmental hazards, 
allowing different characters to navigate the same room under different constraints.



- [VoxelPathfinder.cs](Assets/Scripts/Gameplay/VoxelPathfinder.cs)
- [VoxelMap.cs](Assets/Scripts/Gameplay/VoxelMap.cs)



### Level authoring tools



To simplify level creation during the jam, I developed a custom Unity editor tool that converts room 
geometry into voxel occupancy data and stores it alongside gameplay information in ScriptableObjects.


This allowed us to create new rooms, configure patrol routes, place obstacles, 
and assign treasures without writing individual level scripts.



- [VoxelBaker.cs](Assets/Scripts/VoxelBaker.cs)
- [RoomBaker.cs](Assets/Editor/RoomBaker.cs)
- [RoomSO.cs](Assets/Scripts/Maps/RoomSO.cs)



### Runtime room management



Rooms are loaded dynamically from the player's selected level packs.
Guards, cameras, lasers, movable boxes, and other interactive objects
are initialized from reusable object pools as the player progresses.



- [MapManager.cs](Assets/Scripts/Gameplay/MapManager.cs)
- [GameplayManager.cs](Assets/Scripts/Gameplay/GameplayManager.cs)



## Controls



| Input | Action |
| --- | --- |
| Left click | Move to the selected tile |
| E | Interact with nearby objects and doors |



## Running Locally



- Unity 6000.2.10f1

- Git LFS



```bash

git clone https://github.com/mray0256-jpg/Second-Hand-Treasure.git

cd Second-Hand-Treasure

git lfs pull

```



Open the project through Unity Hub, load `Assets/MuseumScene.unity`,
and enter Play Mode.

<p align="center">
  <img src="Visuals/print.jpeg" alt="Level pack selection menu" width="650">
  <br>
  <em>3D print I made of one of the levels!</em>
</p>

## Team



| Contributor | Responsibilities |
| --- | --- |
| Joseph Ray | Gameplay programming, pathfinding, level authoring tools, level design, menu music |
| Braydon Angie | Card swipe minigame, shaders, highlighting, minigame manager, camera work, heist music |
| Stevie White | Pixel art, cutscenes, character animations |
| Michael Wustrau | Glass breaking minigame, keypad minigame, audio programming |



## Additional Links



- [Play Second Hand Treasure](https://steviegw.itch.io/second-hand-treasure)
- [GMTK Game Jam submission](https://itch.io/jam/gmtk-jam-2026/rate/4821959)

