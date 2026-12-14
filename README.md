# SimCore

**A modular Unity-based simulation framework for reinforcement learning research and experimentation.**


## Overview

SimCore is a simulation framework designed to provide a configurable, reproducible, and extensible environment for developing and evaluating reinforcement learning agents.

Built using Unity and C#, the project emphasizes explicit simulation control, modular software architecture, reliable environment state management, and integration with custom machine learning implementations.

Rather than relying on existing reinforcement learning frameworks such as Unity ML-Agents, SimCore is being developed from the ground up to explore the engineering challenges involved in connecting real-time simulation environments with external learning systems.

## Project Objectives

- Develop a modular and extensible simulation architecture.
- Implement explicit control over physics advancement and simulation timing.
- Establish reliable episode initialization and state restoration.
- Support reproducible environment generation through seeded randomization.
- Design configurable agent observation and action systems.
- Establish communication between Unity and external Python processes.
- Implement a custom Deep Q-Network (DQN) using PyTorch.
- Evaluate agent behavior, training performance, and simulation efficiency.
- Apply professional software engineering practices throughout development.

## Current Features

### Simulation Lifecycle Management

- Explicit simulation lifecycle states.
- Controlled start, pause, resume, completion, and reset operations.
- Event-driven lifecycle notifications.
- Lifecycle transition validation.
- Fault handling and execution safeguards.

### Configurable Simulation Timing

- Script-driven Unity physics simulation.
- Configurable physics timestep and decision frequency.
- Adjustable simulation speed.
- Step-based simulation time tracking.
- Automatic episode completion based on configured step limits.
- Independent physics and agent decision scheduling.

### Episode Reset and Environment State

- Priority-based reset registration and execution.
- Interface-driven resettable components.
- Rigidbody position, rotation, and velocity restoration.
- Seed-based episode randomization.
- Configurable randomized spawning.
- Centralized physics synchronization.
- Immediate physical and visual state restoration without additional physics advancement.

## Architecture

SimuCore follows a modular, loosely coupled architecture designed to separate simulation orchestration from environment behavior, agent logic, and external communication.

| Component | Responsibility |
|---|---|
| `SimManager` | Simulation lifecycle management and episode orchestration |
| `SimClock` | Physics advancement, decision scheduling, and simulation time tracking |
| `SimSettings` | Centralized simulation configuration |
| `SimResetRegistry` | Ordered registration and execution of resettable components |
| `SimResetOrder` | Reset execution priority definitions |
| `SimRandom` | Seeded episode-specific randomization |
| `ISimulationResettable` | Common contract for resettable simulation components |
| `ResettableRigidbody` | Physical object state restoration |
| `RandomizedSpawn` | Configurable environment spawn randomization |

### Engineering Principles

- Separation of concerns
- Single responsibility principle
- Interface-driven design
- Event-driven communication
- Explicit execution ordering
- Configuration-driven behavior
- Reproducibility
- Incremental development and validation

## Technology Stack

Technology 			 Purpose  				 	Status 
-------------------------------------------------------------------------------------
Unity 6000.6.2f1 		        | Simulation engine 				                | In use 
C# 				                  | Simulation and environment programming	  | In use 
Universal Render Pipeline 	| Rendering 					                      | In use 
Unity Input System 		      | Input handling 				                    | In use 
Git/GitHub 			            | Version control 				                  | In Use
Python				              | External learning infrastructure		      | Planned
PyTorch 			              | Neural network implementation 		        | Planned
WebSockets			            | Unity–Python communication			          | Planned
JSON				                | Communication message serialization		    | Planned


Project Structure

SimuCore/
├── Assets/
│   └── _Project/
│       ├── Art/
│       ├── Materials/
│       ├── Prefabs/
│       ├── Scenes/
│       ├── Settings/
│       ├── Tests/
│       └── Scripts/
│           ├── Agents/
│           ├── Communication/
│           ├── Core/
│           ├── Environment/
│           ├── Input/
│           ├── Interfaces/
│           ├── Sensors/
│           ├── Simulation/
│           └── UI/
├── Packages/
├── ProjectSettings/
├── docs/
│   └── ENGINEERING_LOG.md
└── README.md

Getting Started

Requirements

-Unity Hub
-Unity Editor 6000.6.2f1
-Git

Installation

-Clone or download this repository.
-Open Unity Hub.
-Add the cloned repository as an existing Unity project.
-Open the project using the specified Unity Editor version.
-Open the Main scene.
-Enter Play mode.

Development Controls

The current implementation includes temporary keyboard controls for testing the simulation lifecycle.

Key		Operation
---------------------------------
1		Start simulation

2		Pause simulation

3		Resume simulation

4		Complete episode

5		Reset simulation

These controls are intended for development and validation rather than the final agent control interface.
