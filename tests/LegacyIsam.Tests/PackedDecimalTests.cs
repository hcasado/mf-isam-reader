using FluentAssertions;
using LegacyIsam.Core.Decoding;

namespace LegacyIsam.Tests;

public class PackedDecimalTests
{
    [Fact]
    public void Zero()
    {
        var bytes = Convert.FromHexString("00000000000000000C");
        PackedDecimalDecoder.Decode(bytes, 0).Should().Be(0m);
    }

    [Fact]
    public void PositiveWithDecimals()
    {
        var bytes = Convert.FromHexString("00000007195000000C");
        PackedDecimalDecoder.Decode(bytes, 4).Should().Be(719500.0000m);
    }

    [Fact]
    public void Negative()
    {
        var bytes = Convert.FromHexString("00000000000000001D");
        PackedDecimalDecoder.Decode(bytes, 0).Should().BeNegative();
    }

    [Fact]
    public void InvalidNibble_Throws()
    {
        var bytes = Convert.FromHexString("0000000000000000AC");
        var act = () => PackedDecimalDecoder.Decode(bytes, 0);
        act.Should().Throw<FormatException>();
    }
}