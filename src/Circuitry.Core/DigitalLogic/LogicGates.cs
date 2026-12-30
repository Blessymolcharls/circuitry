using System.Collections.Immutable;

namespace Circuitry.Core.DigitalLogic;

/// <summary>Definitions and stateless evaluation of the supported combinational gates.</summary>
public static class LogicGates
{
    public static ImmutableArray<GateDefinition> All { get; } =
    [
        new(GateType.And, "Y = A AND B", "HIGH when both inputs are HIGH."),
        new(GateType.Or, "Y = A OR B", "HIGH when at least one input is HIGH."),
        new(GateType.Not, "Y = NOT A", "Inverts the input."),
        new(GateType.Nand, "Y = NOT (A AND B)", "LOW only when both inputs are HIGH."),
        new(GateType.Nor, "Y = NOT (A OR B)", "HIGH only when both inputs are LOW."),
        new(GateType.Xor, "Y = A XOR B", "HIGH when the inputs differ."),
        new(GateType.Xnor, "Y = NOT (A XOR B)", "HIGH when the inputs match."),
        new(GateType.Buffer, "Y = A", "Copies the input unchanged.")
    ];

    public static GateDefinition Get(GateType type) =>
        All.FirstOrDefault(gate => gate.Type == type)
        ?? throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported gate type.");

    /// <summary>Evaluates one gate with inputs in pin order, without retaining state.</summary>
    /// <exception cref="ArgumentNullException">The input array is null.</exception>
    /// <exception cref="ArgumentException">The input count does not match the gate.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The gate type or a signal is invalid.</exception>
    public static Signal Evaluate(GateType type, params Signal[] inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var gate = Get(type);
        if (inputs.Length != gate.InputCount)
        {
            throw new ArgumentException(
                $"Expected an input count of {gate.InputCount} for {gate.DisplayName} but received {inputs.Length}.",
                nameof(inputs));
        }

        // Validate every supplied signal before AND or OR can short-circuit.
        bool a = inputs[0].ToBoolean();
        bool b = inputs.Length == 2 && inputs[1].ToBoolean();

        bool output = type switch
        {
            GateType.And => a && b,
            GateType.Or => a || b,
            GateType.Not => !a,
            GateType.Nand => !(a && b),
            GateType.Nor => !(a || b),
            GateType.Xor => a ^ b,
            GateType.Xnor => a == b,
            GateType.Buffer => a,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported gate type.")
        };

        return SignalConversions.FromBoolean(output);
    }
}
