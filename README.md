# Circuitry — Electronics & Robotics Design Studio

**Design. Connect. Simulate.**

Circuitry is a C# project for learning digital electronics, embedded systems and robotics. Its long-term goal is to let students design a system, predict its behavior and compare the prediction with observations from a lab.

**Phase 1 · Project foundation** — The command-line application reports project information, help and the build version. The desktop editor, simulation, device communication and ROS tools are planned. No hardware is required to build or run this version.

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
Status: Phase 1 - Project foundation (in development)
```

| Command | Result | Exit code |
| --- | --- | --- |
| `dotnet run --project src/Circuitry.CLI` | Project overview | `0` |
| `dotnet run --project src/Circuitry.CLI -- --help` | Usage and supported options | `0` |
| `dotnet run --project src/Circuitry.CLI -- --version` | Version only | `0` |
| `dotnet run --project src/Circuitry.CLI -- --unknown` | Usage hint on standard error | `2` |

Options are case-sensitive and must be used individually. The first `--` passes the remaining arguments to Circuitry. See the [CLI exercise](examples/README.md) for a way to check the result from a script.

## Why build Circuitry?

A robotics exercise often crosses several disciplines. For example, a line follower involves interpreting a sensor reading, deciding how to steer, and predicting how the wheels will move. Circuitry aims to help students examine each step, see which assumptions a model makes, and learn where measurements are needed. The [lab guide](docs/robotics-lab.md) connects these goals to 14 experiments.

## Planned workspaces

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
| [Circuitry.Core](src/Circuitry.Core) | Class library containing the shared identity, development status and version. |
| [Circuitry.CLI](src/Circuitry.CLI) | Console entry point that interprets arguments and writes output. |
| [Circuitry.Core.Tests](tests/Circuitry.Core.Tests) | xUnit tests for the Core metadata contract, run with Microsoft Testing Platform. |

The CLI and tests each reference Core. Neither production project uses third-party packages. Avalonia is the proposed desktop framework. Windows, Linux and macOS are targets where dependencies allow. The [CI workflow](.github/workflows/ci.yml) is configured for Windows and Linux.

## Roadmap and contributing

Phase 1 establishes the build, tests and CLI. The proposed next steps cover digital logic, component behavior and a visual editor, followed by embedded systems, robotics, hardware, ROS, advanced digital engineering and release preparation. See the [ten-phase roadmap](docs/roadmap.md) for scope and milestones.

Before proposing a change, review the [architecture](docs/architecture.md), [development guide](docs/development.md) and [repository instructions](AGENTS.md). Discuss scope in the [project repository](https://github.com/Blessymolcharls/circuitry), keep changes focused, include tests and document any model assumptions. Report the SDK, operating system, reproduction steps and expected and observed results when describing a bug.

## License

Circuitry is licensed under the [MIT License](LICENSE).

Copyright (c) 2026 Blessy Mol Charls
