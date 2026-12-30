namespace Circuitry.Core.DigitalLogic;

/// <summary>Ideal logic levels, independent of any physical voltage.</summary>
public enum Signal
{
    Low = 0,
    High = 1
}

public static class SignalConversions
{
    public static Signal FromBoolean(bool value) => value ? Signal.High : Signal.Low;

    /// <exception cref="ArgumentOutOfRangeException">The signal is neither Low nor High.</exception>
    public static bool ToBoolean(this Signal signal) => signal switch
    {
        Signal.Low => false,
        Signal.High => true,
        _ => throw new ArgumentOutOfRangeException(nameof(signal), signal, "Expected Low (0) or High (1).")
    };
}
