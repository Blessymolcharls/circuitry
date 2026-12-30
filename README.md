# Circuitry — Electronics & Robotics Design Studio

**Design. Connect. Simulate.**

Circuitry is a C# project for learning digital electronics, embedded systems and robotics. Its long-term goal is to let students design a system, predict its behavior and compare the prediction with observations from a lab.

**Phase 2 · Digital logic engine** — List eight gates, evaluate an input combination or generate a complete truth table. The CLI and the public C# API work with one ideal two-state gate at a time. No hardware is required. Circuit wiring, timing, the desktop editor, device communication and ROS tools remain planned.

## Try the CLI

From the repository root, use a stable [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) compatible with [global.json](global.json). The first restore needs access to NuGet.

```sh
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/Circuitry.CLI
```

A default build prints the following overview.

```text
Circuitry
Design. Connect. Simulate.
Version: 0.1.0-dev
Status: Phase 2 - Digital logic engine (in development)
```

| Command | Result | Exit code |
| --- | --- | --- |
| `dotnet run --project src/Circuitry.CLI` | Project overview | `0` |
| `dotnet run --project src/Circuitry.CLI -- --help` | Usage and supported options | `0` |
| `dotnet run --project src/Circuitry.CLI -- --version` | Version only | `0` |
| `dotnet run --project src/Circuitry.CLI -- gates` | All eight gates and their descriptions | `0` |
| `dotnet run --project src/Circuitry.CLI -- evaluate XOR 1 0` | `XOR: A=1, B=0 -> Y=1` | `0` |
| `dotnet run --project src/Circuitry.CLI -- truth-table NOT` | Both rows of the NOT table | `0` |
| `dotnet run --project src/Circuitry.CLI -- --unknown` | Usage hint on standard error | `2` |

The first `--` passes the remaining arguments to Circuitry. Commands and options are case-sensitive. Gate names accept any capitalization. Supply exactly `0` (LOW) or `1` (HIGH) for each input. Invalid arguments produce a message on standard error and exit code `2`.

## Explore one gate

NOT and BUFFER use input A. AND, OR, NAND, NOR, XOR and XNOR use A and B. Every gate has one output Y. Try predicting when XNOR is HIGH before running the command.

```sh
dotnet run --project src/Circuitry.CLI -- truth-table XNOR
```

```text
Truth table: XNOR

A  B  Y
0  0  1
0  1  0
1  0  0
1  1  1
```

XNOR reports equality. Both `00` and `11` produce HIGH. These are logical states with no specified voltage, electrical load or propagation delay. See the [digital logic guide](docs/digital-logic.md) for the model, API and practice exercises, or try the [CLI examples](examples/README.md).

## Why build Circuitry?

A robotics exercise often crosses several disciplines. For example, a line follower involves interpreting a sensor reading, deciding how to steer, and predicting how the wheels will move. Circuitry aims to help students examine each step, see which assumptions a model makes, and learn where measurements are needed. The [lab guide](docs/robotics-lab.md) connects these goals to 14 experiments.

## Planned workspaces

These are long-term workspace goals. The single-gate operations above are available in Core and the CLI today.

| Workspace | Intended use |
| --- | --- |
| Digital Logic Lab | Build circuits, derive truth tables, analyze Boolean expressions and explore sequential logic and Verilog. |
| Embedded Systems Lab | Explore breadboards, pinouts, GPIO, PWM, serial data and firmware tools for supported boards. |
| Robotics Lab | Study sensors, motors, differential drive, line following, localization and navigation. |
| ROS Studio | Inspect ROS 2 nodes, topics, services, recordings, LiDAR and maps, with external robotics tools. |
| Engineering Toolbox | Work through number conversions, electrical calculations, timing diagrams and robot kinematics. |
| Hardware Lab | Communicate with supported devices and inspect measurements through approved interfaces. |

## Code and technology

[Circuitry.slnx](Circuitry.slnx) groups three C# projects targeting .NET 10 LTS.

| Project | Responsibility |
| --- | --- |
| [Circuitry.Core](src/Circuitry.Core) | Application identity, strongly typed signals, gate definitions, evaluation and truth-table generation. |
| [Circuitry.CLI](src/Circuitry.CLI) | Parses arguments, calls Core and formats results and diagnostics. |
| [Circuitry.Core.Tests](tests/Circuitry.Core.Tests) | xUnit tests for metadata, validation, immutability and all 28 input combinations, run with Microsoft Testing Platform. |

The CLI and tests each reference Core. Neither production project uses third-party packages. Avalonia is the proposed desktop framework. Windows, Linux and macOS are targets where dependencies allow. The [CI workflow](.github/workflows/ci.yml) is configured for Windows and Linux.

## Roadmap and contributing

Phase 1 established the foundation. Phase 2 adds single-gate digital logic. The proposed later phases cover component behavior, a visual editor, embedded systems, robotics, hardware, ROS, advanced digital engineering and release preparation. See the [ten-phase roadmap](docs/roadmap.md) for scope and milestones.

Before proposing a change, review the [architecture](docs/architecture.md), [development guide](docs/development.md) and [repository instructions](AGENTS.md). Discuss scope in the [project repository](https://github.com/Blessymolcharls/circuitry), keep changes focused, include tests and document any model assumptions. Report the SDK, operating system, reproduction steps and expected and observed results when describing a bug.

## License

Circuitry is licensed under the [MIT License](LICENSE).

Copyright (c) 2026 Blessy Mol Charls
