using Circuitry.Core.DigitalLogic;
using Xunit;
using static Circuitry.Core.DigitalLogic.Signal;

namespace Circuitry.Core.Tests.DigitalLogic;

public class GateTests
{
    // Independent reference rows: gate, row number, ordered inputs, expected Y.
    public static TheoryData<GateType, int, Signal[], Signal> Rows => new()
    {
        { GateType.And, 0, [Low, Low], Low },
        { GateType.And, 1, [Low, High], Low },
        { GateType.And, 2, [High, Low], Low },
        { GateType.And, 3, [High, High], High },

        { GateType.Or, 0, [Low, Low], Low },
        { GateType.Or, 1, [Low, High], High },
        { GateType.Or, 2, [High, Low], High },
        { GateType.Or, 3, [High, High], High },

        { GateType.Not, 0, [Low], High },
        { GateType.Not, 1, [High], Low },

        { GateType.Nand, 0, [Low, Low], High },
        { GateType.Nand, 1, [Low, High], High },
        { GateType.Nand, 2, [High, Low], High },
        { GateType.Nand, 3, [High, High], Low },

        { GateType.Nor, 0, [Low, Low], High },
        { GateType.Nor, 1, [Low, High], Low },
        { GateType.Nor, 2, [High, Low], Low },
        { GateType.Nor, 3, [High, High], Low },

        { GateType.Xor, 0, [Low, Low], Low },
        { GateType.Xor, 1, [Low, High], High },
        { GateType.Xor, 2, [High, Low], High },
        { GateType.Xor, 3, [High, High], Low },

        { GateType.Xnor, 0, [Low, Low], High },
        { GateType.Xnor, 1, [Low, High], Low },
        { GateType.Xnor, 2, [High, Low], Low },
        { GateType.Xnor, 3, [High, High], High },

        { GateType.Buffer, 0, [Low], Low },
        { GateType.Buffer, 1, [High], High }
    };

    [Theory]
    [MemberData(nameof(Rows))]
    public void EvaluationAndOrderedTableMatchReferenceRow(
        GateType type, int index, Signal[] inputs, Signal expected)
    {
        var original = inputs.ToArray();
        Assert.Equal(expected, LogicGates.Evaluate(type, inputs));

        var table = TruthTable.Generate(type);
        Assert.Equal(inputs.Length == 1 ? 2 : 4, table.Length);
        Assert.Equal<Signal>(original, table[index].Inputs);
        Assert.Equal(expected, table[index].Output);

        // Generating the table exercises other inputs before repeating this row.
        Assert.Equal(expected, LogicGates.Evaluate(type, inputs));
        Assert.Equal(original, inputs);
    }

    [Theory]
    [InlineData(GateType.Not, 1)]
    [InlineData(GateType.Buffer, 1)]
    [InlineData(GateType.And, 2)]
    [InlineData(GateType.Or, 2)]
    [InlineData(GateType.Nand, 2)]
    [InlineData(GateType.Nor, 2)]
    [InlineData(GateType.Xor, 2)]
    [InlineData(GateType.Xnor, 2)]
    public void RejectsIncorrectCountsAndInvalidSignalsAtEveryPin(GateType type, int required)
    {
        Assert.Throws<ArgumentNullException>(() => LogicGates.Evaluate(type, null!));
        for (int count = 0; count < required; count++)
        {
            Assert.Throws<ArgumentException>(() => LogicGates.Evaluate(type, new Signal[count]));
        }

        Assert.Throws<ArgumentException>(() => LogicGates.Evaluate(type, new Signal[required + 1]));

        for (int pin = 0; pin < required; pin++)
        {
            // Check both possible values of the other pin, including short-circuit cases.
            foreach (var other in new[] { Low, High })
            {
                var inputs = Enumerable.Repeat(other, required).ToArray();
                inputs[pin] = (Signal)2;
                Assert.Throws<ArgumentOutOfRangeException>(() => LogicGates.Evaluate(type, inputs));
            }
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    [InlineData(int.MaxValue)]
    public void UnsupportedGateTypesAreRejectedByEveryEntryPoint(int invalid)
    {
        var type = (GateType)invalid;
        Assert.Throws<ArgumentOutOfRangeException>(() => LogicGates.Get(type));
        Assert.Throws<ArgumentOutOfRangeException>(() => LogicGates.Evaluate(type, Low, High));
        Assert.Throws<ArgumentOutOfRangeException>(() => TruthTable.Generate(type));
    }
}
