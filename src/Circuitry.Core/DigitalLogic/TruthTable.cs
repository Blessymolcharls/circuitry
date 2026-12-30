using System.Collections.Immutable;

namespace Circuitry.Core.DigitalLogic;

/// <summary>One immutable mapping from input pins in declaration order to output Y.</summary>
public sealed class TruthTableRow
{
    internal TruthTableRow(Signal[] inputs, Signal output)
    {
        Inputs = [.. inputs];
        Output = output;
    }

    public ImmutableArray<Signal> Inputs { get; }
    public Signal Output { get; }
}

public static class TruthTable
{
    /// <summary>Enumerates inputs in ascending binary order, with A as the most significant bit.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The gate type is unsupported.</exception>
    public static ImmutableArray<TruthTableRow> Generate(GateType type)
    {
        int inputCount = LogicGates.Get(type).InputCount;
        int rowCount = 1 << inputCount;
        var rows = ImmutableArray.CreateBuilder<TruthTableRow>(rowCount);
        var inputs = new Signal[inputCount];

        for (int row = 0; row < rowCount; row++)
        {
            for (int pin = 0; pin < inputCount; pin++)
            {
                int mask = 1 << (inputCount - 1 - pin);
                inputs[pin] = SignalConversions.FromBoolean((row & mask) != 0);
            }

            rows.Add(new TruthTableRow(inputs, LogicGates.Evaluate(type, inputs)));
        }

        return rows.MoveToImmutable();
    }
}
