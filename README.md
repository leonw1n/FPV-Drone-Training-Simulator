# FPV Drone Training Simulator

A physics-based FPV drone training simulator built with Unity and C#. The project provides a playable first-person drone flight experience with flight controls, timed training courses, telemetry collection, and flight replay.

## Features

* Physics-based FPV drone movement using Unity Rigidbody
* Throttle, pitch, roll, and yaw controls
* Keyboard and gamepad support through Unity's Input System
* FPV camera mounted directly to the drone
* Rate-based rotational flight controller
* Configurable speed, thrust, and rotation limits
* Timed five-gate training course
* Sequential checkpoint detection
* Active gate highlighting
* Real-time HUD displaying:

  * Throttle
  * Current target gate
  * Elapsed time
  * Flight speed
* Flight telemetry recording
* Flight replay with position and rotation interpolation
* Full course and drone reset system

## Controls

### Keyboard

| Input     | Action                  |
| --------- | ----------------------- |
| Space     | Increase throttle       |
| Left Ctrl | Decrease throttle       |
| W / S     | Pitch                   |
| A / D     | Roll                    |
| Q / E     | Yaw                     |
| R         | Reset training run      |
| P         | Replay completed flight |

### Gamepad

| Input         | Action   |
| ------------- | -------- |
| Left Stick Y  | Throttle |
| Left Stick X  | Yaw      |
| Right Stick Y | Pitch    |
| Right Stick X | Roll     |
| Start         | Reset    |

## Architecture

```text
Input Devices
     |
     v
Unity Input System
     |
     v
DroneController
     |
     v
Rigidbody Physics
     |
     +----------------+
     |                |
     v                v
FPV Camera      FlightRecorder
                      |
                      v
               Flight Telemetry
                      |
                      v
                FlightReplay
```

The flight controller converts pilot input into requested angular rates for pitch, roll, and yaw. A feedback controller compares those requested rates against the drone's current angular velocity and applies corrective angular acceleration through Unity's physics system.

## Training System

The simulator includes a five-gate course designed to test:

* Takeoff and throttle management
* Pitch and roll control
* Yaw control
* Altitude adjustment
* Precision navigation

Each gate contains an invisible trigger volume. `CourseManager` validates gates sequentially, manages the course timer, and detects course completion.

## Flight Telemetry

During each run, the simulator records:

* Timestamp
* Position
* Rotation
* Velocity
* Speed
* Throttle

Recorded flight data can be replayed after completing the course. Replay uses position interpolation and quaternion rotation interpolation to reconstruct the original flight path.

## Technology

* Unity 6
* C#
* Unity Input System
* Rigidbody Physics
* TextMesh Pro
* Git / GitHub

## Project Structure

```text
Assets/Scripts/
├── DroneController.cs
├── CourseManager.cs
├── GateTrigger.cs
├── GateVisual.cs
├── HUDController.cs
├── FlightRecorder.cs
└── FlightReplay.cs
```

## Future Improvements

* Direct FPV radio/controller integration
* More advanced quadcopter motor simulation
* Multiple flight profiles
* Additional training courses
* Persistent telemetry export
* Ghost racing against previous runs
* Expanded environmental assets

## Purpose

This project was built to explore real-time simulation, vehicle dynamics, controller integration, and flight-training systems using Unity.
