# HS-001 — Player Health System

Version: 1.0

## Objective

Implement a player health system that supports damage, healing, death state and player reset.

## Functional requirements

| ID | Requirement |
|---|---|
| REQ-01 | Maximum player health is 100 HP. |
| REQ-02 | The player starts with 100 HP. |
| REQ-03 | Damage decreases current health. |
| REQ-04 | Current health must never be below 0. |
| REQ-05 | Healing increases current health. |
| REQ-06 | Current health must never exceed maximum health. |
| REQ-07 | The player enters the Dead state when health reaches 0. |
| REQ-08 | The UI displays current health and player state. |
| REQ-09 | Reset restores health to 100 and state to Alive. |
| REQ-10 | Negative damage and healing values must be rejected without changing health. |
| REQ-11 | Healing cannot restore health to a dead player. |
| REQ-12 | Damage applied to a dead player is processed, but health remains 0. |
| REQ-13 | Damage and healing support integer values only. |
| REQ-14 | Zero damage and zero healing do not change health. |
| REQ-15 | Death is triggered only when the player transitions from Alive to Dead. |
| REQ-16 | Invalid UI input must be rejected without changing player state. |

## Out of scope

- Armor and damage resistance
- Health regeneration
- Resurrection mechanics
- Multiplayer synchronization
- Combat animations
- Inventory integration