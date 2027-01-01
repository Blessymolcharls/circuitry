# Circuitry — Electronics & Robotics Design Studio

**Design. Connect. Simulate.**

Circuitry is a C# project for learning digital electronics, embedded systems and robotics. Its long-term goal is to help students design a system, predict how it will behave and compare those predictions with lab measurements.

**Phase 2 · Digital Logic Engine** | `0.1.0-dev`

The command-line interface (CLI) and public C# API let you list eight logic gates, evaluate a set of inputs or generate a complete truth table. You can explore one ideal two-state gate at a time without hardware.

Circuit wiring, timing simulation, the desktop editor, device communication and ROS tools are planned.

## Quick Start

Install a stable [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) compatible with [global.json](global.json). Run these commands from the repository root. The first restore requires access to NuGet.

```sh
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/Circuitry.CLI
```

Running the CLI without arguments prints the project overview.

```text
Circuitry
Design. Connect. Simulate.
Version: 0.1.0-dev
Status: Phase 2 - Digital logic engine (in development)
```

## Try a Logic Gate

Predict the output of XOR when A is HIGH and B is LOW. Then check your answer.

```sh
dotnet run --project src/Circuitry.CLI -- evaluate XOR 1 0
```

```text
XOR: A=1, B=0 -> Y=1
```

XOR outputs HIGH when its inputs differ. What happens if you use XNOR instead?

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

For the same inputs (`1 0`), XNOR outputs LOW. It outputs HIGH only when the inputs match (`0 0` or `1 1`).

### Supported Gates

Every gate has one output, Y. Inputs and outputs are logical states, with no specified voltage, electrical load or propagation delay.

| Gate | Inputs | Y is HIGH when |
| --- | --- | --- |
| NOT | A | A is LOW |
| BUFFER | A | A is HIGH |
| AND | A, B | Both inputs are HIGH |
| OR | A, B | At least one input is HIGH |
| NAND | A, B | At least one input is LOW |
| NOR | A, B | Both inputs are LOW |
| XOR | A, B | The inputs differ |
| XNOR | A, B | The inputs match |

See the [digital logic guide](docs/digital-logic.md) for the model, C# API and practice exercises, or try more [CLI examples](examples/README.md).

## CLI Reference

Use `--` to pass arguments from `dotnet run` to Circuitry.

```sh
dotnet run --project src/Circuitry.CLI -- gates
```

| Arguments after `--` | Result | Exit code |
| --- | --- | --- |
| None | Project overview | `0` |
| `--help` | Usage and supported options | `0` |
| `--version` | Version only | `0` |
| `gates` | All eight gates and their descriptions | `0` |
| `evaluate XOR 1 0` | `XOR: A=1, B=0 -> Y=1` | `0` |
| `truth-table NOT` | Both rows of the NOT truth table | `0` |
| `--unknown` | Usage hint on standard error | `2` |

- Commands and options are case-sensitive.
- Gate names accept any capitalization.
- Enter each input as `0` (LOW) or `1` (HIGH).
- Invalid arguments produce a message on standard error and exit code `2`.

## From Logic Gates to Robotics

A line-following robot reads sensors, decides which way to steer and adjusts its wheels. At each step, students can ask what the model predicts and what they need to measure on the robot.

The [robotics lab guide](docs/robotics-lab.md) connects these questions to 14 experiments.

## Planned Workspaces

| Workspace | Learning Goals |
| --- | --- |
| **Digital Logic Lab** | Build circuits, derive truth tables, analyze Boolean expressions and explore sequential logic and Verilog. |
| **Embedded Systems Lab** | Explore breadboards, pinouts, GPIO, PWM, serial data and firmware tools for supported boards. |
| **Robotics Lab** | Study sensors, motors, differential drive, line following, localization and navigation. |
| **ROS Studio** | Use external robotics tools to inspect ROS 2 nodes, topics, services, recordings, LiDAR data and maps. |
| **Engineering Toolbox** | Practice number conversions, electrical calculations, timing diagrams and robot kinematics. |
| **Hardware Lab** | Communicate with supported devices and inspect measurements through approved interfaces. |

## Project Structure

[Circuitry.slnx](Circuitry.slnx) groups three C# projects targeting .NET 10 LTS.

| Project | Responsibility |
| --- | --- |
| [Circuitry.Core](src/Circuitry.Core) | Defines application metadata, strongly typed signals and gates. Evaluates inputs and generates truth tables. |
| [Circuitry.CLI](src/Circuitry.CLI) | Parses arguments, calls Core and formats results and diagnostics. |
| [Circuitry.Core.Tests](tests/Circuitry.Core.Tests) | Uses xUnit and Microsoft Testing Platform to test metadata, validation, immutability and all 28 gate input combinations. |

The CLI and tests each reference Core. Neither production project requires third-party packages.

## Technology Stack

| Technology | Purpose |
| --- | --- |
| C# | Primary programming language |
| .NET 10 LTS | Application framework |
| xUnit | Unit testing |
| Microsoft Testing Platform | Test execution |
| GitHub Actions | Continuous integration |
| Avalonia UI | Planned cross-platform desktop interface |

The [CI workflow](.github/workflows/ci.yml) targets Windows and Linux.

Windows, Linux and macOS are planned desktop targets where dependencies allow.

## Roadmap

| Phase | Milestone | Status |
| --- | --- | --- |
| 01 | Project Foundation | Completed |
| 02 | Digital Logic Engine | In Development |
| 03 | Component Behavior | Planned |
| 04 | Visual Editor | Planned |
| 05 | Embedded Systems | Planned |
| 06 | Robotics | Planned |
| 07 | Hardware Integration | Planned |
| 08 | ROS Integration | Planned |
| 09 | Advanced Digital Engineering | Planned |
| 10 | Release Preparation | Planned |

See the [detailed roadmap](docs/roadmap.md) for scope and milestones.

## Documentation

| Document | Description |
| --- | --- |
| [Architecture](docs/architecture.md) | System architecture and design decisions |
| [Development Guide](docs/development.md) | Development environment and workflow |
| [Digital Logic Guide](docs/digital-logic.md) | Logic gates, API and practice exercises |
| [Robotics Lab](docs/robotics-lab.md) | Robotics experiments and learning objectives |
| [CLI Examples](examples/README.md) | Command-line usage examples |
| [Roadmap](docs/roadmap.md) | Development phases and future features |
| [Repository Instructions](AGENTS.md) | Repository guidelines and conventions |

## Contributing

Contributions, suggestions and bug reports are welcome.

Before proposing a change:

1. Review the architecture and development guide.
2. Read the repository instructions.
3. Discuss the scope in the [GitHub repository](https://github.com/Blessymolcharls/circuitry).
4. Keep changes focused and include relevant tests.
5. Document any assumptions your model makes.

When reporting a bug, include:

- .NET SDK version
- Operating system
- Steps to reproduce
- Expected behavior
- Actual behavior

## License

Circuitry is licensed under the [MIT License](LICENSE).

Copyright (c) 2026 Blessy Mol Charls
