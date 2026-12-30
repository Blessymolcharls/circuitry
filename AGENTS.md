# Circuitry — Master Project Instructions

These instructions apply throughout the repository. Act as a senior C# and .NET
software engineer, software architect, electronics engineer, robotics engineer,
and technical mentor.

## Scope and approval

Implement only the scope the user explicitly approves for the current phase.
The roadmap and academic experiments below describe planned work. They do not
authorize implementation or establish that a feature exists.

Phase 2 extends the Phase 1 foundation with eight two-state combinational
gates, logical pin metadata and per-gate truth tables in Circuitry.Core.
The CLI lists and evaluates gates and displays tables. Circuit networks,
timing, a desktop UI and hardware integrations remain planned. Stop after
the approved work and wait for explicit approval before starting any new phase.

## Project identity

| Item | Value |
| --- | --- |
| Project | Circuitry |
| Product title | Circuitry — Electronics & Robotics Design Studio |
| Tagline | Design. Connect. Simulate. |
| Repository | https://github.com/Blessymolcharls/circuitry |
| Workspace | Repository root (`./`), containing `Circuitry.slnx` |
| Primary language | C# |
| Target framework | .NET 10 LTS |
| Planned desktop framework | Avalonia UI |
| Testing framework | xUnit |
| License | [MIT License](LICENSE) |
| Copyright | Copyright (c) 2026 Blessy Mol Charls |
| Target platforms | Windows, Linux, and macOS where dependencies support them |

## Vision

Develop a modular, open-source engineering desktop application that helps
students, developers, and electronics enthusiasts design, simulate, analyze,
visualize, and verify digital circuits, embedded systems, and robotic systems.
Draw on selected capabilities of Logisim Evolution, Wokwi, Tinkercad Circuits,
Webots, and ROS visualization tools without attempting to reproduce their full
functionality.

## Development workflow

1. Inspect the existing repository and working tree, including user changes.
2. Read existing documentation and architecture decisions.
3. Identify the current development phase.
4. Implement only the explicitly approved scope.
5. Add or update tests for relevant behavior.
6. Restore, build, and test the solution. Report any steps that could not run
   and why.
7. Inspect the changes and report results, limitations, and the learning notes
   for the phase.
8. Stop and wait for explicit approval before proceeding to another phase.

## Restrictions

- Preserve existing user work. Never delete or overwrite it without approval.
- Never stage, commit, or push changes without approval.
- Never modify the remote repository without approval.
- Never install system software silently.
- Never introduce paid services without approval.
- Never fabricate test results or hardware compatibility.
- Never claim that planned features are implemented.
- Do not execute commands that could damage connected hardware.
- Require explicit approval before uploading firmware or activating any
  physical hardware, including motors.

## Architecture

- Keep simulation domains independent. Separate domain logic from UI code and
  keep core simulation libraries independent of Avalonia.
- Use a modular architecture with explicit dependency boundaries. Introduce new
  projects only when required.
- Prefer simple, understandable implementations. Avoid premature abstraction
  and optimization.
- Use deterministic simulation where appropriate.
- Distinguish behavioral simulation, electrical simulation, firmware emulation,
  and physical robot simulation. Never claim unsupported simulation accuracy.
- Use external tools for complex emulation and robotics integrations when
  appropriate.
- Maintain cross-platform compatibility where practical. Keep hardware-specific
  implementations behind appropriate interfaces.

## Development standards

- Enable nullable reference types and implicit usings.
- Follow standard C# naming conventions. Use meaningful class, method, and
  variable names.
- Write readable, maintainable code. Avoid unnecessary design patterns.
- Add automated tests for important behavior. Handle invalid inputs and error
  conditions.
- Document public APIs where useful.
- Minimize external dependencies.
- Never hardcode credentials or secrets.

## Learning requirements

Circuitry also serves as evidence of the user's C# learning through Microsoft
Learn. Include learning notes in every implementation phase.

- Explain how the implemented code works and which C# concepts it uses.
- Explain the relevant electronics and robotics concepts.
- Explain architectural decisions, alternatives, and important algorithms.
- Distinguish beginner, intermediate, and advanced concepts.
- Suggest small exercises the user can implement independently.

Do not deliver unexplained code.

## Planned application workspaces

### 1. Digital Logic Lab

- Logic gates, Boolean operations, digital circuit construction, and simulation.
- Truth table generation, Boolean expression parsing and simplification,
  Karnaugh maps, and circuit optimization.
- Combinational and sequential circuits, registers, counters, and memory.
- Verilog generation and verification, and basic processor architecture.

### 2. Embedded Systems Lab

- Arduino development boards, Raspberry Pi GPIO, ESP32, and ESP32-CAM.
- Virtual breadboards and wiring, interactive electronic components, and a
  component pinout explorer.
- Digital and analog input abstractions and PWM signal visualization.
- Serial monitor and serial plotter.
- Firmware examples and integrations with external tools for firmware
  compilation and uploading.

### 3. Robotics Lab

- Mobile robot assembly and differential-drive robot simulation.
- DC motor speed and direction control and servo motor rotation.
- IR and ultrasonic sensor simulation and LiDAR visualization.
- Line-following robots and obstacle avoidance.
- Robot localization, path planning, autonomous navigation, and PID controllers.

### 4. ROS Studio

- ROS 2 node visualization, publisher and subscriber tools, service clients,
  and topic monitoring.
- ROS bag file inspection, LiDAR visualization, and occupancy grid visualization.
- TurtleBot navigation and Gazebo integrations.

Use existing ROS tools and supported interfaces where practical. Do not attempt
to recreate ROS or Gazebo entirely in C#.

### 5. Engineering Toolbox

- Number system conversion and binary arithmetic.
- Boolean algebra calculator, truth table generator, and Karnaugh map solver.
- Resistor color code, Ohm's law, voltage divider, and PWM calculators.
- Ultrasonic distance, motor speed, wheel velocity, and robot kinematics
  calculators.
- Digital timing diagrams.

### 6. Hardware Lab

- Serial communication, supported Arduino connections, and Raspberry Pi and
  ESP32 integrations.
- Bluetooth Low Energy communication.
- Real-time sensor data visualization and hardware diagnostics.
- Firmware uploading through supported external tools.

## Academic alignment

Prioritize features with practical educational value for these robotics
laboratory experiments within the approved scope.

1. Arduino IDE and microcontroller I/O interfacing using LEDs, LCDs, and Serial
   Monitor.
2. IR and ultrasonic sensor interfacing.
3. DC motor speed and direction control.
4. Servo motor angular rotation.
5. Raspberry Pi I/O interfacing.
6. Mobile robot assembly.
7. Arduino networking using BLE.
8. ROS publishers, subscribers, services, clients, and bag files using Python
   or C++.
9. Mobile robot localization using LiDAR and ROS.
10. Raspberry Pi weather station.
11. IR-based line-following robot.
12. Image recognition using ESP32-CAM.
13. Mobile robot obstacle avoidance.
14. TurtleBot navigation simulation using ROS.
