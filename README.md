# Active Ragdoll Humanoid

*Unity 6000.6.11f1 · C#*

An experimental project exploring physics-driven humanoid movement and procedural locomotion.

The general objective is to control an articulated humanoid through forces, torques, and joint constraints, while retaining its ability to interact with and respond to its physical environment.

## Architecture

### Controller, Sensors, and Motors

`RagdollController` orchestrates the behavior of a ragdoll through a collection of sensors and motors.

- **Sensors** observe or derive information about the physical state of the ragdoll.
- **Motors** compute control outputs based on player intentions, sensor readings, and the current physical state.
- **RagdollContext** provides shared information about the ragdoll, including its rigid bodies, configuration, and sensor readings.
- **MotorOutput** aggregates forces and torques for application by the controller. Some motors instead directly manipulate joint targets.

The intention behind this architecture is to separate different control responsibilities and allow individual control strategies to be experimented with independently.

### Physical Control

Movement is currently assisted by forces and torques applied directly to the ragdoll's rigid bodies.

These include:

- Horizontal forces for tracking a desired movement velocity.
- Vertical forces for maintaining the height of the root rigid body.
- Torques for maintaining upright orientation.
- Relative torques for stabilizing joints.
- Torques for controlling the facing direction.

Several of these controllers use proportional or proportional-derivative feedback.

The vertical and horizontal forces applied directly to the root are deliberate simplifications. The current controller does not rely exclusively on forces generated through contact between the feet and the ground.

## Procedural Locomotion

### Balance and Foot Placement

The current stepping strategy is inspired by Raibert-style foot placement.

The balance sensor evaluates the estimated center of mass relative to the positions of the feet. When an imbalance is detected, a step is initiated.

The landing position of the swing foot is determined using the estimated center of mass and horizontal velocity. A quadratic Bézier curve defines the trajectory of the foot target over a configurable step duration.

Foot targets are maintained in world space so that they remain independent of the movement of the root rigid body.

### Inverse Kinematics and Joint Control

**Ghost rig and configurable joint drives**

A separate skeleton, referred to as the ghost rig, represents the desired pose of the physical ragdoll. Inverse kinematics can be performed on this skeleton without directly manipulating the physical rig.

The local rotations of the ghost rig's bones are then used to determine the target rotations of the corresponding configurable joints.

**Analytical IK and direct torque control**

An alternative implementation calculates the desired thigh and shin orientations using an analytical two-bone IK solution.

Spring-damper torques are applied directly to the connected rigid bodies to move the physical limbs toward these orientations. Equal and opposite torques are applied to the bodies on either side of each actuated joint.

## Dependencies

- Unity Cinemachine
- Unity Animation Rigging
- Unity Input System
- [JscholarUtils](https://github.com/jscholar/unity-utils)

Dependencies are managed through Unity Package Manager.

## Current State

Locomotion is not yet convincing or consistently stable, and the effectiveness of the different control strategies has not been systematically evaluated.

Further investigation will focus on understanding the behavior of the existing control systems, identifying sources of instability, and improving procedural locomotion.

Achieving balance and locomotion primarily through physical ground contact is a longer-term area of interest.
