# 🛡️ HeroEngine — Bytecroft Heroes Adventure

## 📖 Overview

**HeroEngine** is a C# game engine developed in Visual Studio 2022 that simulates a combat system between heroes and enemies in the kingdom of Bytecroft.

The system is designed following Object-Oriented Programming (OOP) principles, focusing on:

* Inheritance and polymorphism
* Abstraction through interfaces
* Extensible and reusable systems
* Clean architecture separation (Core, Interfaces, UI)

---

## ⚙️ General Rules

* All code must be written in English (classes, methods, variables, comments, console output).
* Each chapter is implemented in an independent Git branch:

  * `feature/hero-hierarchy`
  * `feature/ability-system`
  * `feature/combat-engine`
* Chapter 4 is delivered as:

  * `docs/ide-analysis.md`
* Each branch must include its own test cases documented in the README.
* Use Issues and Pull Requests per feature branch.
* All public methods must include XML documentation (`///`).
* Code duplication and plagiarism are strictly forbidden.

---

## 🧱 Project Structure

```
HeroEngine
│
├── Core
│   ├── Managers
│   │   ├── AbilityManager
│   │   ├── EnemyManager
│   │   ├── HeroManager
│   │
│   ├── Models
│   │   ├── Enums
│   │   │   ├── AbilityRarity
│   │   │   ├── AbilityType
│   │   │
│   │   ├── ACharacters
│   │   ├── AHeroes
│   │   ├── AEnemies
│   │   ├── Ability
│   │   ├── Warrior
│   │   ├── Rogue
│   │   ├── Minions
│   │   ├── Elite
│   │   ├── Boss
│   │
│   ├── Services
│       ├── CombatService
│
├── Interfaces
│   ├── ICombatant
│   ├── IAbility
│   ├── IAbilityUser
│
├── UI
│   ├── AbilityMenu
│   ├── CharacterMenu
│   ├── HeroMenu
│   ├── UIConfig
```

---

## 📘 Chapter 1 — Hero Hierarchy

### 🎯 Objective

Design a flexible and extensable hero class hierarchy using inheritance and abstraction.

### 🧩 Implementation

* `ACharacters` → Base abstract class implementing `ICombatant`
* `AHeroes` → Abstract class for all heroes

#### Specific hero types:

* Warrior
* Mage
* Rogue

### ⚙️ Key Features

* **Shared attributes:**

  * Name
  * MaxHP
  * CurrentHP

* **Common behaviors:**

  * `ReceiveDamage()`
  * `TakeTurn()`
  * `GetInitiative()`

* Polymorphic behavior per hero type

* Level-based scaling (applied in constructors)

### 🧠 Design Decisions

* Inheritance hierarchy to avoid duplication
* Polymorphism for `TakeTurn()` and attack logic
* Ability to treat all heroes generically via `ICombatant`

### 🧪 Test Cases (Documentation Only)

#### Test 1 — Hero Creation

Create a Level 3 Warrior
**Expected:**

* Scaled HP
* Correct attributes initialized

#### Test 2 — Presentation

Call `Presentation()`
**Expected:**

* Structured hero output
* No duplicated formatting logic

#### Test 3 — Damage Handling

Apply damage to hero
**Expected:**

* HP reduced correctly
* Cannot go below 0

#### Test 4 — Dead Hero

Reduce HP to 0
**Expected:**

* `IsAlive == false`
* Cannot act anymore

---

## ⚔️ Chapter 2 — Ability System

### 🎯 Objective

Create a generic and extensible ability system using enums and interfaces.

### 🧩 Implementation

* `Ability` class implements `IAbility`

#### Enums:

* `AbilityType`
* `AbilityRarity`

### ⚙️ Ability Types

* Attack
* Healing
* Defense
* Support

### ⚙️ Key Features

* Abilities are independent from hero types
* Rarity-based scaling via:

  * `GetRarityMultiplier()`
* Centralized configuration using `UIConfig`
* Prevent duplicate abilities per hero (managed externally)

### 🧠 Design Insight

The system follows the **Open/Closed Principle**:

> New abilities can be added without modifying existing logic.

All abilities follow a contract (`IAbility`), ensuring compatibility.

### 🧪 Test Cases (Documentation Only)

#### Test 1 — Ability Creation

Create abilities with different types and rarities
**Expected:**

* Correct properties assigned

#### Test 2 — Ability Execution

Use ability on target
**Expected:**

* Correct effect applied depending on type

#### Test 3 — Rarity Scaling

Compare Common vs Legendary
**Expected:**

* Higher rarity = stronger effect

#### Test 4 — Ability Listing

List hero abilities
**Expected:**

* Sorted by rarity

---

## ⚔️ Chapter 3 — Combat Engine

### 🎯 Objective

Implement a fully polymorphic combat system where heroes and enemies interact dynamically.

### 🧩 Implementation

#### Core Components

* `ICombatant` → shared contract
* `ACharacters` → base abstraction
* `AHeroes` and `AEnemies`
* `CombatService`

### 🔄 Combat Flow

1. Merge all combatants
2. Sort by initiative (`GetInitiative()`)
3. Execute turns using:

```
TakeTurn(List<ICombatant> allies, List<ICombatant> enemies)
```

4. Repeat until one side is defeated

### ⚙️ Key Features

* No type-checking (`if / switch`) in combat logic
* Fully polymorphic execution
* Turn-based system
* Dynamic initiative calculation
* Automatic removal of dead combatants

### 🧠 Design Insight

This chapter heavily relies on:

* Runtime polymorphism
* Interface-driven design
* Separation of concerns (`CombatService` vs Models)

### 🧪 Test Cases (Documentation Only)

#### Test 1 — Combat Start

Initialize heroes and enemies
**Expected:**

* Combat loop starts correctly

#### Test 2 — Turn Order

Different initiative values
**Expected:**

* Sorted correctly (descending)

#### Test 3 — Attack Execution

Each combatant performs action
**Expected:**

* Correct method called (no type checks)

#### Test 4 — Death Handling

Kill a combatant mid-round
**Expected:**

* Removed from future turns

#### Test 5 — Combat End

One team eliminated
**Expected:**

* Combat stops immediately

---

## 🧪 Future Improvements

* Combat logging to file (structured logs)
* Combat statistics system:

  * Total damage dealt
  * Most effective hero
  * Fastest enemy defeated
* Ability cooldown system
* Mana/stamina resource system
* Smarter AI decision-making

---

## 🛠️ Chapter 4 — IDE Analysis

See:

```
docs/ide-analysis.md
```

This document compares:

* JetBrains Rider
* Visual Studio 2022
* Visual Studio Code

Including:

* Debugging tools
* Refactoring capabilities
* Performance
* Git integration

---

## 🚀 How to Run

1. Open solution in Visual Studio 2022
2. Build the project (`Ctrl + Shift + B`)
3. Run (`F5`)
4. Follow console output

---

## 📌 Final Notes

* The project emphasizes clean architecture and extensibility
* All systems are designed to be scalable without modification
* Strong use of interfaces and abstraction
