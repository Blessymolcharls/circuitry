using Circuitry.Core.DigitalLogic;
using Xunit;

namespace Circuitry.Core.Tests.DigitalLogic;

public class SignalTests
{
    [Theory]
    [InlineData(Signal.Low, 0, false)]
    [InlineData(Signal.High, 1, true)]
    public void SignalHasExpectedBitAndBooleanValues(Signal signal, int bit, bool value)
    {
        Assert.Equal(bit, (int)signal);
        Assert.Equal(value, signal.ToBoolean());
        Assert.Equal(signal, SignalConversions.FromBoolean(value));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    [InlineData(int.MaxValue)]
    public void UndefinedSignalCannotBecomeABoolean(int invalid)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((Signal)invalid).ToBoolean());
    }
}
