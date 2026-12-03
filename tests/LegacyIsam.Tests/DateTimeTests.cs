using FluentAssertions;
using LegacyIsam.Core.Decoding;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class DateTimeTests
{
    [Fact]
    public void MfBinaryDate_20260128()
    {
        var fieldDecoder = new FieldDecoder(new DecodeOptions());
        var field = new FieldDefinition("T", 0, 1, "F", "F", LegacyFieldType.BinaryDate, 0, 4, 0, ' ', 0);
        var value = fieldDecoder.DecodeField(field, Convert.FromHexString("01352520"));
        value.Should().Be(new DateOnly(2026, 1, 28));
    }

    [Fact]
    public void BinaryDateZero_IsNull()
    {
        var fieldDecoder = new FieldDecoder(new DecodeOptions());
        var field = new FieldDefinition("T", 0, 1, "F", "F", LegacyFieldType.BinaryDate, 0, 4, 0, ' ', 0);
        var value = fieldDecoder.DecodeField(field, Convert.FromHexString("00000000"));
        value.Should().BeNull();
    }

    [Fact]
    public void BinaryTime_14403476()
    {
        var fieldDecoder = new FieldDecoder(new DecodeOptions());
        var field = new FieldDefinition("T", 0, 1, "H", "H", LegacyFieldType.BinaryTime, 0, 4, 0, ' ', 0);
        var value = fieldDecoder.DecodeField(field, Convert.FromHexString("00DBC794")) as TimeSpan?;
        value.Should().NotBeNull();
        value!.Value.Hours.Should().Be(14);
        value.Value.Minutes.Should().Be(40);
        value.Value.Seconds.Should().Be(34);
        value.Value.Milliseconds.Should().Be(760);
    }
}