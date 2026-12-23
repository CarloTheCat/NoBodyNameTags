# NoBodyNameTags

A lightweight BepInEx plugin for **Gorilla Tag (PCVR)** that hides the default nametags on players' chests (`body_AnchorFrontRight_NameTag` and `Scaling Text Name`) so they do not overlap with floating overhead nametag mods.

> **Recommended:** Pair this mod with **BingusNametags+++** for clean floating overhead nametags without duplicate chest text.

## Features
- Automatically hides chest nametags on all players in the lobby.
- Caches `VRRig` references with zero map scans and zero framerate impact.
- Full **ComputerInterface** support—toggle the mod on or off anytime from the in-game **Mods** tab (works with or without ComputerInterface installed).

## Installation
1. Install **BepInEx** for *Gorilla Tag*.
2. Download `NoBodyNametags.dll` from the [Releases](../../releases) page.
3. Place `NoBodyNametags.dll` into your `Gorilla Tag\BepInEx\plugins` folder.
4. Launch the game.
