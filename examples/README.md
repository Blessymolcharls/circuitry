# Explore the CLI

Run these examples from the repository root after `dotnet build`. Everything after `--` goes to Circuitry.

## Evaluate one gate

```sh
dotnet run --no-build --project src/Circuitry.CLI -- gates
dotnet run --no-build --project src/Circuitry.CLI -- evaluate AND 1 0
dotnet run --no-build --project src/Circuitry.CLI -- evaluate NOT 1
dotnet run --no-build --project src/Circuitry.CLI -- evaluate XOR 1 0
```

The first command lists eight gates. The next three commands produce these lines in order.

```text
AND: A=1, B=0 -> Y=0
NOT: A=1 -> Y=0
XOR: A=1, B=0 -> Y=1
```

## Inspect every combination

```sh
dotnet run --no-build --project src/Circuitry.CLI -- truth-table AND
dotnet run --no-build --project src/Circuitry.CLI -- truth-table NOT
dotnet run --no-build --project src/Circuitry.CLI -- truth-table XNOR
```

Compare the `10` row in the AND table with the first evaluation above. The [digital logic guide](../docs/digital-logic.md) explains how the rows are ordered.

## Check a rejected signal

```sh
dotnet run --no-build --project src/Circuitry.CLI -- evaluate AND 0 2
```

Expect no standard output, exit code `2` and the following line on standard error.

```text
Input B must be 0 or 1. Run with --help for usage.
```

## Capture a version in PowerShell

```powershell
$version = dotnet run --no-build --project src/Circuitry.CLI -- --version
if ($LASTEXITCODE -ne 0) { throw "Version lookup failed" }
"Testing Circuitry $version"
```

The default build produces `Testing Circuitry 0.1.0-dev`. The version command returns one line so a script can use it without parsing the overview.

## Recognize invalid input in Bash

```bash
if dotnet run --no-build --project src/Circuitry.CLI -- --unknown; then
    echo "Unexpected success"
else
    echo "Exit code $?"
fi
```

The CLI sends a hint to standard error. Bash prints `Exit code 2`. Try substituting `--help` and predict which branch will run.
