# Check the CLI from a script

Run these examples from the repository root after `dotnet build`. They use only the Phase 1 CLI.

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
