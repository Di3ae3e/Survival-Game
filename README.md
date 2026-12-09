# Survival Game (Unity)

A prototype survival game developed independently from scratch. The project served as a platform for practicing architectural patterns, optimization, and working with procedural generation.

## Stack

`Unity` · `C#` · `Shader Graph` · `URP` · `Unity UI` · `Git`

## Architecture

- **OOP, SOLID, design patterns** — code is divided into layers with minimal coupling
- **EventBus** — an event-driven system for loose coupling of components
- **FSM (Finite State Machine)** — used for enemy AI
- **ScriptableObjects-driven architecture** — configuration of items, inventory, and crafting is handled by ScriptableObjects, which simplifies content expansion without changing the code

## Implemented Mechanics

- Procedural generation of the game world based on Perlin noise
- FSM-based enemy AI
- Dynamic day-and-night cycle that affects gameplay and environmental behavior
- Inventory and crafting system based on ScriptableObjects
- Real-time object placement
- Saving and loading the world state via JSON serialization

## Optimization
- Profiling using the Unity Profiler and Memory Profiler (Deep Profiling)

## Tools and VCS

Git, GitHub, Visual Studio

