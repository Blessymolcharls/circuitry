# Architecture and simulation boundaries

## Current dependencies

Two projects consume one library. Each arrow denotes a compile-time project reference.

```text
Circuitry.CLI ──────────┐
                        ├──► Circuitry.Core
Circuitry.Core.Tests ───┘
```

- **Core owns the model.** [ApplicationInfo](../src/Circuitry.Core/ApplicationInfo.cs) exposes shared identity. [DigitalLogic](../src/Circuitry.Core/DigitalLogic) owns the two signal states, gate definitions, validation, evaluation and truth tables. Neither needs a console, UI framework, device or third-party package.
- **The CLI owns presentation.** [Program.cs](../src/Circuitry.CLI/Program.cs) interprets arguments, displays pin names and results, selects an output stream and returns an exit code. It matches names from the Core catalog instead of parsing numeric enum values.
- **Tests consume the public API.** [Digital logic tests](../tests/Circuitry.Core.Tests/DigitalLogic) and [application metadata tests](../tests/Circuitry.Core.Tests/ApplicationInfoTests.cs) call Core directly. The [workflow](../.github/workflows/ci.yml) checks the compiled CLI as a separate process. This keeps the unit test project independent of the console application.

A single console project would mix shared metadata and terminal output. Keeping the small library separate gives a future desktop client a way to use the same identity. A separate project for every planned workspace would require maintaining empty assemblies. Introduce one when it has behavior, a clear consumer and a dependency boundary worth enforcing.

### Single-gate evaluation

All eight operations have the same shape. Each takes an ordered sequence of signals and returns one signal. A single switch expression makes the Boolean rules easy to compare. Separate subclasses would repeat the same pin, validation and evaluation contracts.

1. A caller requests a definition by `GateType`. The catalog exposes immutable metadata. Pin counts come from the actual input and output lists. Its expressions are teaching text only.
2. `LogicGates.Evaluate` checks the gate and input count, then converts every supplied signal to a Boolean before applying the selected operation. Even an invalid B paired with LOW on an AND gate must fail validation.
3. `TruthTable.Generate` enumerates binary input patterns in ascending order and calls the same evaluator for each. Each returned row owns an immutable snapshot of the inputs. Reusing the internal work array cannot change earlier rows.
4. The CLI renders those values as digits. Other consumers can use the typed values directly. See the [digital logic guide](digital-logic.md) for the public API and an example.

The gate definitions describe pin names and directions. They have no instance identity, current value, coordinates or connections. A future circuit engine would need distinct gate instances, a mapping from output pins to input pins, and explicit policies for disconnected inputs, multiple drivers and cycles. An acyclic network could be evaluated in dependency order. Feedback and timing require separately defined semantics. None of those network behaviors are implemented here.

### How the version reaches the user

1. MSBuild imports `Version` from [Directory.Build.props](../Directory.Build.props) and the SDK writes informational version metadata into the assembly.
2. Core reads its own assembly. For a value such as `0.1.0-dev+abc123`, it keeps `0.1.0-dev`. The optional source revision stays available in the assembly. If the version attribute is missing, initialization fails with an explicit error.
3. The CLI writes that same value in the overview and in `--version`. A script can read it without interpreting the development status.

## Proposed boundaries for later phases

Only Core, CLI and Core.Tests exist today. The following names describe possible responsibilities. A workspace can use several libraries, and small features can share a project until a separate one is justified.

| Candidate project | Responsibility and dependency direction |
| --- | --- |
| `Circuitry.Simulation` | Evaluate digital networks with explicit timing rules. Keep the engine independent of presentation, hardware and other simulation clocks. |
| `Circuitry.Analysis` | Derive truth tables and other results from a model or evaluator. The evaluator should run without analysis. |
| `Circuitry.Components` | Describe observable component behavior, units and limits. Map signals to a particular engine through small adapters when needed. |
| `Circuitry.Embedded` | Describe board I/O and integrate with external firmware tools. Keep board mappings outside the logic engine. |
| `Circuitry.Robotics` | Model geometry, motion and control. Accept commands and measurements with explicit units and time steps. |
| `Circuitry.ROS` | Adapt supported ROS interfaces or external Python/C++ tools to application data. Keep ROS message types out of domain libraries. |
| `Circuitry.Hardware` | Isolate serial, BLE and device-specific I/O. Keep access optional and require explicit user approval for physical actuation or uploads. |
| `Circuitry.Desktop` | Host the proposed Avalonia editor and visualizations. Clients may reference domain code. Domain code must never depend on Avalonia. |

Keep `Circuitry.Core` small. Avoid moving unrelated domain types into it merely so that several projects can see them. Define an interface only when a concrete consumer needs a replaceable service, such as a source of readings. Both CLI and desktop clients should be able to use domain logic without calling each other.

## What a model can establish

Phase 2 implements the single-gate portion of the digital logic row. The remaining domains illustrate future engineering choices.

| Domain | Example question | Inputs and limits |
| --- | --- | --- |
| Digital logic | What discrete output follows from these bits? | Values and evaluation order matter. Voltage, current, heat and propagation delay require separate assumptions. |
| Behavioral components | What reading might a sensor report? | Map a stimulus to an observable response. Document range, saturation, noise and timing if modeled. An ideal response cannot establish electrical compatibility. |
| Continuous analog circuits | How does a voltage change as a capacitor charges? | Component equations, initial conditions and a numerical solver are required. Consider an established circuit solver for this work. |
| Firmware emulation | How does a compiled program interact with a timer? | Requires a matching processor, peripherals and clock model. An external compiler builds firmware. An emulator executes it. |
| Kinematics and physics | Where will a wheel command move a robot? | Kinematics predicts motion from geometry and speed. Contact forces, collisions, mass and slip need additional physics, potentially through Gazebo. |
| Physical communication | What did a connected device actually report? | A supported transport, device protocol and timestamps are required. Real devices can disconnect, return stale data or have side effects. |

### Example of a boundary between domains

A controller might request a 50% PWM duty cycle. A digital model can describe a signal that is high for half a period. A motor model would additionally need a driver, supply and load assumptions before predicting speed. A differential-drive model needs left and right wheel velocities and axle geometry before predicting a route. A physical encoder provides measured motion with its own timing and uncertainty.

Keep commands, predicted values and measured values distinguishable. When connecting domains, specify units, sample times and what happens to missing readings. Prefer explicit simulation steps and repeatable inputs for tests. Use supported ROS interfaces and existing physics or firmware tools when their capabilities are needed.
