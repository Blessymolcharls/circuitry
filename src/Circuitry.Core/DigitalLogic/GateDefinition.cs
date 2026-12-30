using System.Collections.Immutable;

namespace Circuitry.Core.DigitalLogic;

public enum PinDirection
{
    Input,
    Output
}

/// <summary>A logical terminal on a gate, with no connection or stored signal.</summary>
public sealed class GatePin
{
    internal GatePin(string name, PinDirection direction)
    {
        Name = name;
        Direction = direction;
    }

    public string Name { get; }
    public PinDirection Direction { get; }
}

/// <summary>Describes a gate. The order of InputPins is the order used for evaluation.</summary>
public sealed class GateDefinition
{
    internal GateDefinition(GateType type, string expression, string description)
    {
        Type = type;
        DisplayName = type.ToString().ToUpperInvariant();
        Expression = expression;
        Description = description;
        InputPins = type is GateType.Not or GateType.Buffer
            ? [new("A", PinDirection.Input)]
            : [new("A", PinDirection.Input), new("B", PinDirection.Input)];
    }

    public GateType Type { get; }
    public string DisplayName { get; }
    public string Description { get; }
    public string Expression { get; }
    public ImmutableArray<GatePin> InputPins { get; }
    public ImmutableArray<GatePin> OutputPins { get; } = [new("Y", PinDirection.Output)];
    public int InputCount => InputPins.Length;
    public int OutputCount => OutputPins.Length;
}
