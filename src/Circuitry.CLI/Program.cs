using Circuitry.Core;
using Circuitry.Core.DigitalLogic;

switch (args)
{
    case []:
        Console.WriteLine(ApplicationInfo.Name);
        Console.WriteLine(ApplicationInfo.Tagline);
        Console.WriteLine($"Version: {ApplicationInfo.Version}");
        Console.WriteLine($"Status: {ApplicationInfo.Status}");
        return 0;

    case ["--help"]:
        Console.WriteLine($"""
            Usage: {ApplicationInfo.Name}.CLI [command | --help | --version]

            With no arguments, show the project overview and development status.
              gates                   List the supported gates.
              evaluate GATE A [B]     Evaluate one gate. Try evaluate XOR 1 0.
              truth-table GATE        Print all input combinations and outputs.
              --help                  Show this help.
              --version               Print the application version.

            Gate names ignore case. Commands and options are case-sensitive.
            Use 0 (LOW) or 1 (HIGH). NOT and BUFFER take one input. Other gates take two.
            """);
        return 0;

    case ["--version"]:
        Console.WriteLine(ApplicationInfo.Version);
        return 0;

    case ["gates"]:
        foreach (var gate in LogicGates.All)
        {
            Console.WriteLine($"{gate.DisplayName,-8}{gate.Description}");
        }
        return 0;

    case ["evaluate" or "truth-table", ..]:
        return RunGateCommand(args);

    default:
        return UsageError("Unsupported command or arguments.");
}

static int RunGateCommand(string[] arguments)
{
    if (arguments.Length < 2 || string.IsNullOrWhiteSpace(arguments[1]))
    {
        return UsageError("A gate name is required.");
    }

    var gate = LogicGates.All.FirstOrDefault(candidate =>
        string.Equals(candidate.DisplayName, arguments[1], StringComparison.OrdinalIgnoreCase));
    if (gate is null)
    {
        return UsageError("Unknown gate. Use 'gates' to list supported names.");
    }

    if (arguments[0] == "truth-table")
    {
        if (arguments.Length != 2)
        {
            return UsageError("truth-table takes only a gate name.");
        }

        PrintTruthTable(gate);
        return 0;
    }

    if (arguments.Length - 2 != gate.InputCount)
    {
        var count = gate.InputCount == 1 ? "one input" : "two inputs";
        return UsageError($"{gate.DisplayName} requires exactly {count}.");
    }

    var inputs = new Signal[gate.InputCount];
    for (int pin = 0; pin < inputs.Length; pin++)
    {
        var value = arguments[pin + 2];
        if (value is not ("0" or "1"))
        {
            return UsageError($"Input {gate.InputPins[pin].Name} must be 0 or 1.");
        }

        inputs[pin] = SignalConversions.FromBoolean(value == "1");
    }

    var output = LogicGates.Evaluate(gate.Type, inputs);
    var assignments = gate.InputPins.Select((pin, index) => $"{pin.Name}={Bit(inputs[index])}");
    Console.WriteLine($"{gate.DisplayName}: {string.Join(", ", assignments)} -> {gate.OutputPins[0].Name}={Bit(output)}");
    return 0;
}

static void PrintTruthTable(GateDefinition gate)
{
    Console.WriteLine($"Truth table: {gate.DisplayName}");
    Console.WriteLine();
    var pins = gate.InputPins.Concat(gate.OutputPins);
    Console.WriteLine(string.Join("  ", pins.Select(pin => pin.Name)));
    foreach (var row in TruthTable.Generate(gate.Type))
    {
        Console.WriteLine(string.Join("  ", row.Inputs.Append(row.Output).Select(Bit)));
    }
}

static string Bit(Signal signal) => signal.ToBoolean() ? "1" : "0";

static int UsageError(string message)
{
    Console.Error.WriteLine($"{message} Run with --help for usage.");
    return 2;
}
