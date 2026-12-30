using Circuitry.Core.DigitalLogic;
using Xunit;

namespace Circuitry.Core.Tests.DigitalLogic;

public class GateDefinitionTests
{
    [Fact]
    public void CatalogListsAllEightGatesOnceInDisplayOrder()
    {
        string[] names = ["AND", "OR", "NOT", "NAND", "NOR", "XOR", "XNOR", "BUFFER"];
        Assert.Equal(names, LogicGates.All.Select(gate => gate.DisplayName));
        Assert.Equal(Enum.GetValues<GateType>(), LogicGates.All.Select(gate => gate.Type));
    }

    [Theory]
    [InlineData(GateType.And, "AND", "Y = A AND B", 2)]
    [InlineData(GateType.Or, "OR", "Y = A OR B", 2)]
    [InlineData(GateType.Not, "NOT", "Y = NOT A", 1)]
    [InlineData(GateType.Nand, "NAND", "Y = NOT (A AND B)", 2)]
    [InlineData(GateType.Nor, "NOR", "Y = NOT (A OR B)", 2)]
    [InlineData(GateType.Xor, "XOR", "Y = A XOR B", 2)]
    [InlineData(GateType.Xnor, "XNOR", "Y = NOT (A XOR B)", 2)]
    [InlineData(GateType.Buffer, "BUFFER", "Y = A", 1)]
    public void DefinitionDescribesTheGateAndItsPins(
        GateType type, string name, string expression, int inputCount)
    {
        var gate = LogicGates.Get(type);
        Assert.Equal(type, gate.Type);
        Assert.Equal(name, gate.DisplayName);
        Assert.Equal(expression, gate.Expression);
        Assert.False(string.IsNullOrWhiteSpace(gate.Description));

        string[] expectedNames = inputCount == 1 ? ["A"] : ["A", "B"];
        Assert.Equal(inputCount, gate.InputCount);
        Assert.Equal(expectedNames, gate.InputPins.Select(pin => pin.Name));
        Assert.All(gate.InputPins, pin => Assert.Equal(PinDirection.Input, pin.Direction));
        Assert.Equal(1, gate.OutputCount);
        var output = Assert.Single(gate.OutputPins);
        Assert.Equal("Y", output.Name);
        Assert.Equal(PinDirection.Output, output.Direction);
    }

    [Fact]
    public void PublicCollectionsCannotBeChangedThroughListInterfaces()
    {
        AssertReadOnly<GateDefinition>(LogicGates.All);
        foreach (var gate in LogicGates.All)
        {
            AssertReadOnly<GatePin>(gate.InputPins);
            AssertReadOnly<GatePin>(gate.OutputPins);
            var table = TruthTable.Generate(gate.Type);
            AssertReadOnly<TruthTableRow>(table);
            Assert.All(table, row => AssertReadOnly<Signal>(row.Inputs));
        }
    }

    private static void AssertReadOnly<T>(IList<T> items)
    {
        Assert.True(items.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => items[0] = items[0]);
        Assert.Throws<NotSupportedException>(() => items.Clear());
    }
}
