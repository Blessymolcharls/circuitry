# Developing Circuitry

## Environment

Use Git, a terminal and the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). An editor with C# support is useful. No additional workloads, GUI frameworks, device drivers or robotics tools are needed for Phase 2.

Run these commands in the repository root so that the CLI finds the solution and SDK policy.

```sh
git status --short --branch
dotnet --version
dotnet --info
dotnet --list-sdks
dotnet sln Circuitry.slnx list
```

[global.json](../global.json) selects SDK `10.0.405` or a later stable patch in the `10.0.4xx` feature band. [Microsoft's SDK selection guide](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) explains how `latestPatch` works. If the SDK cannot be found, compare `dotnet --list-sdks` with this policy. A runtime alone cannot compile a project. Check that a newly installed SDK is visible in a fresh terminal before changing any files.

## Build and verify

```sh
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/Circuitry.CLI
dotnet run --project src/Circuitry.CLI -- --help
dotnet run --project src/Circuitry.CLI -- --version
dotnet run --project src/Circuitry.CLI -- gates
dotnet run --project src/Circuitry.CLI -- evaluate AND 1 0
dotnet run --project src/Circuitry.CLI -- truth-table NOT
```

Restore resolves NuGet packages and creates dependency information in `obj/`. Build compiles in dependency order. Test executes the existing test build. Rebuild after editing source before using `--no-build`, or run `dotnet test` to build and test together. A successful test run must discover and pass the expected tests.

The first run of `dotnet restore` may need network access to NuGet. Core and CLI have no direct package references. The test project uses [xUnit.net v3 with Microsoft Testing Platform](https://xunit.net/docs/getting-started/v3/microsoft-testing-platform) through `xunit.v3.mtp-v2`. Its package version is [4.0.4](https://www.nuget.org/packages/xunit.v3.mtp-v2/4.0.4). The package brings in the test runner, assertions and analyzers. Inspect the resolved dependencies with `dotnet package list --include-transitive`.

To reproduce the Release build and test steps after restore, run the following.

```sh
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
dotnet format Circuitry.slnx --verify-no-changes --no-restore
git status --short --untracked-files=all
git diff --check
```

The format and Git checks are local review steps. Review new files separately because `git diff --check` skips untracked files. Test the error path with `dotnet run --project src/Circuitry.CLI -- --unknown`. Expect an error hint, no normal output and exit code `2`. Read `$LASTEXITCODE` in PowerShell or `$?` in Bash immediately afterwards.

### Testing the digital logic engine

- [GateTests](../tests/Circuitry.Core.Tests/DigitalLogic/GateTests.cs) supplies 28 independent reference rows to xUnit. Each row checks the direct result, table length, pin order, output and repeatability after other evaluations. Negative cases cover invalid gate values, null inputs, incorrect counts and invalid signals at each pin.
- [SignalTests](../tests/Circuitry.Core.Tests/DigitalLogic/SignalTests.cs) checks the bit values, Boolean conversions and out-of-range values. [GateDefinitionTests](../tests/Circuitry.Core.Tests/DigitalLogic/GateDefinitionTests.cs) verifies metadata, pins and attempts to mutate public collections.
- CI runs the compiled CLI through PowerShell on Windows and Linux. It checks the exit code, stdout and stderr independently, including casing, missing arguments and empty strings. It also tests a stable version with source revision metadata. Keep the expected output independent of the CLI formatter.

## File guide

| File | Purpose |
| --- | --- |
| [AGENTS.md](../AGENTS.md) | Persistent project goals, phase approvals, engineering constraints and mentoring requirements. |
| [README.md](../README.md) | Current scope, setup, commands, contribution guidance and license. |
| [LICENSE](../LICENSE) | Circuitry's MIT License and copyright notice. |
| [Circuitry.slnx](../Circuitry.slnx) | XML solution grouping the three projects for the SDK and editors. |
| [global.json](../global.json) | Selects the SDK and [Microsoft Testing Platform mode](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-with-dotnet-test) for `dotnet test`. |
| [Directory.Build.props](../Directory.Build.props) | Centralizes the target framework, version, SPDX license expression (`MIT`), copyright, nullable checks, implicit usings, deterministic compilation, analysis level and warnings policy. |
| [.editorconfig](../.editorconfig) | Defines UTF-8, line endings, indentation, braces, namespaces and naming preferences for editors and formatters. |
| [.gitignore](../.gitignore) | Excludes generated outputs, IDE state, test results and platform-specific files from normal Git status. |
| [Core project](../src/Circuitry.Core/Circuitry.Core.csproj) and [ApplicationInfo.cs](../src/Circuitry.Core/ApplicationInfo.cs) | Build the shared class library with the project identity and version. The SDK supplies library defaults. |
| [DigitalLogic](../src/Circuitry.Core/DigitalLogic) | Contains signals, gate types, definitions, evaluation and truth-table generation. Start with the [digital logic guide](digital-logic.md). |
| [CLI project](../src/Circuitry.CLI/Circuitry.CLI.csproj) and [Program.cs](../src/Circuitry.CLI/Program.cs) | Select executable output, reference Core, interpret arguments and print results. |
| [Test project](../tests/Circuitry.Core.Tests/Circuitry.Core.Tests.csproj) and [ApplicationInfoTests.cs](../tests/Circuitry.Core.Tests/ApplicationInfoTests.cs) | Reference Core and xUnit, build a test executable and check the metadata contract. |
| [ci.yml](../.github/workflows/ci.yml) | Configures automated Release builds, unit tests and CLI checks for Windows and Linux. |
| [Examples](../examples/README.md) | Demonstrate how shell scripts consume CLI output and exit codes. |
| [Architecture](architecture.md), [roadmap](roadmap.md) and [lab guide](robotics-lab.md) | Record the dependency decisions, proposed phases and educational use cases. |

## Reading the code

### Beginner · C# and the command line

Start in `Program.cs`. C# top-level statements provide the executable entry point. The runtime supplies `args`, an array of strings. A `switch` chooses a branch. The [list patterns](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns#list-patterns) match the entire array. For instance, `["--help"]` matches one argument. A second argument sends the command to the default branch, even when the first option is valid.

`Console.WriteLine` writes normal output. `Console.Error.WriteLine` lets the terminal or another program distinguish a usage error. Returning an integer communicates success (`0`) or invalid input (`2`). Interpolated strings insert values inside braces. A raw string literal keeps the help text readable.

A **namespace** groups related types and prevents name collisions. `using Circuitry.Core;` makes `ApplicationInfo` available by its short name. A static class needs no object instance. Its constants hold fixed text. The read-only `Version` property is initialized from the build metadata.

### Intermediate · Projects and tests

- A **solution** groups builds. A C# **project** (`.csproj`) tells MSBuild what to compile and which dependencies it needs. Adding a project to a solution alone does not let another project call it.
- A **class library** supplies reusable types. A **console application** has an entry point. Both produce **assemblies** containing compiled .NET code and metadata. In Debug, inspect `src/Circuitry.Core/bin/Debug/net10.0/Circuitry.Core.dll`.
- A **project reference** points to local source and lets the build system order compilation. A **NuGet package** is a versioned dependency restored from a feed or cache. The test project uses both mechanisms.
- **Implicit usings** add common namespaces such as `System` during compilation. Specialized imports such as `System.Reflection` remain explicit.
- **Nullable reference types** let the compiler warn when a value may be null. Reading an attribute can return null. Core uses `?.` to avoid dereferencing a missing attribute and `?? throw` to signal missing metadata. These checks complement runtime validation.
- A **unit test** makes a specific claim about behavior. Each `[Fact]` is a case xUnit discovers. Check a public outcome against an expected result. For errors, verify the failure mode as well. Running the compiled CLI in CI also checks the interaction between Core, the entry point and the shell.

### Advanced · Build and architecture decisions

- **Reflection** reads assembly metadata at runtime. The version retains a prerelease suffix while omitting an optional source revision for display. See the [version example](architecture.md#how-the-version-reaches-the-user).
- **Debug and Release** are build configurations. Debug is the default and supports stepping through code. Release normally enables compiler optimizations. Match the configuration between build and test.
- **Deterministic compilation** aims to give identical compiler outputs for identical inputs. SDK version, source paths, build metadata and package versions can affect those inputs. It is distinct from deterministic simulation, which requires repeatable initial state, inputs and time advancement.
- **Continuous integration** runs checks on new changes. GitHub Actions is configured for pushes and pull requests, with separate Windows and Linux jobs. [Checkout](https://github.com/actions/checkout) reads the repository and [setup-dotnet](https://github.com/actions/setup-dotnet) uses `global.json`. A failed check makes a job fail. There is no deployment or publishing step.
- **Modular architecture** limits what depends on what. A future UI can present a domain result without changing its calculation. A physical device connection needs its own boundary so tests can run without touching a device.

## Working agreements

Read [AGENTS.md](../AGENTS.md) and inspect the working tree before editing. Stay within the approved phase, preserve user work and wait for approval before starting another phase. Never stage, commit, push or change the remote without approval. Never silently install software or introduce paid services without approval. Keep secrets out of the repository. Report actual results, limitations and skipped checks.

Use PascalCase for types and public members and camelCase for parameters and local variables. Prefer small named operations, clear errors and tests that expose regressions. Keep the runtime dependency list small. Fix warnings at their source. The shared configuration treats compiler warnings as errors.

Keep simulation domains independent of Avalonia. For future work, state input units, assumptions and accuracy limits. Confirm hardware models first. Require explicit approval before uploading firmware or activating any physical hardware. Never issue potentially damaging commands.

## Microsoft Learn and independent practice

| Level | Reading | Exercise |
| --- | --- | --- |
| Beginner | [First C# programs](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/) and [console control flow](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-3/) | Predict the output and exit codes for no arguments, `--help`, `--HELP` and two options. Run them and explain each branch. |
| Beginner | [Creating methods](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-5/) | In a practice copy, extract the overview into a method and verify that the output is unchanged. |
| Intermediate | [Class libraries](https://learn.microsoft.com/en-us/dotnet/core/tutorials/create-class-library) and [nullable references](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types) | Trace the version from MSBuild to the console. Explain how a missing attribute differs from an empty string. |
| Intermediate | [Testing C# with xUnit](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit) | Write a test in a practice copy that rejects a multiline status. Introduce a newline, watch the test fail, then restore the value. |
| Advanced | [Test validation in GitHub Actions](https://learn.microsoft.com/en-us/dotnet/devops/dotnet-test-github-action) | Compare Debug and Release output directories and explain why testing a stale Debug build would miss a Release regression. |
