# SimCore — Engineering Log



This document records significant engineering decisions, technical challenges, debugging investigations, architectural trade-offs, and lessons learned throughout the development of SimCore.



The purpose of this log is to document not only what was implemented, but why specific engineering decisions were made and how their effectiveness was validated.





### Entry 001 — Episode Reset and Physics Pose Synchronization



Date: December 14, 2026

Development Phase: Core Simulation Architecture

Feature: Episode Reset and Environment State

Status: Resolved



##### **-Context-**

SimCore requires reliable episode initialization and state restoration to support future reinforcement learning workloads. Each episode must begin from a controlled environment state without any unintended physical state carrying over from previous episodes.



To support this requirement, I implemented an ordered reset pipeline alongside Rigidbody state restoration and seeded environment randomization.





##### **-Problem-**

During testing, two unexpected behaviors were identified:



1. Rigidbody objects did not visually return to their initial position and rotation immediately after an episode reset. Their restored pose only 	became visible after starting another episode.
2. Objects containing both physical state restoration and randomized spawning components required two consecutive resets before displaying their 	intended randomized spawn position.



Although the reset operations appeared to execute successfully, the resulting object poses did not consistently reflect the expected environment state.





##### **-Troubleshooting-**

The observed behavior suggested a synchronization discrepancy between Unity's Transform representation and the Rigidbody's physical pose.



SimuCore uses manually controlled physics advancement through Physics.Simulate(). Consequently, a subsequent physics step could not be relied upon to resolve pose discrepancies during episode preparation.



Introducing an additional physics step during reset was rejected because it would allow physical state to advance independently of the simulation clock, compromising episode isolation and timing integrity.





##### **-Implemented Solution-**

Both ResettableRigidbody and RandomizedSpawn were updated to explicitly assign the intended position and rotation to the Transform and Rigidbody.



The existing reset execution order was preserved:



1. Simulation clock restoration.
2. Physical state restoration.
3. Environment randomization.
4. Physics synchronization.
5. Agent state restoration.
6. Statistics restoration.



The centralized Physics.SyncTransforms() boundary was retained to synchronize Transform changes with the physics engine before subsequent reset stages.



No modifications to the simulation clock, lifecycle manager, or reset registry were required to resolve the identified issues.





##### **-Validation-**

The corrections were validated through 16 targeted retest checks covering:



* Immediate restoration of initial position and rotation.
* Restoration of linear and angular velocities.
* Immediate randomized spawning after a single reset.
* Consistent randomization during repeated resets of the same upcoming episode.
* Preservation of stationary physical state while the simulation is Ready.
* Normal physics execution when the next episode begins.



All targeted retest checks passed.





##### **-Engineering Decisions and Trade-offs-**

Explicitly updating both pose representations introduces a small amount of duplicated logic across environment components. However, this approach provides predictable reset behavior without introducing additional physics advancement or unnecessary architectural complexity.



**-Notes-**

Manually stepped physics requires careful management of physical and visual object state.



Successful method execution does not necessarily guarantee that the resulting environment state is correct.



Reset execution ordering alone is insufficient if individual components do not consistently update their state representations.





##### \-Future Considerations-

Shared SimPoseUtility for consistent object teleportation and pose restoration.



Automated regression tests for episode reset behavior.

