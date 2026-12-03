using FluentAssertions;
using LegacyIsam.Core.Files;

namespace LegacyIsam.Tests;

public class RecordHeaderTests
{
    [Theory]
    [InlineData(new byte[] { 0x40, 0x24 }, 4, 36)]
    [InlineData(new byte[] { 0x30, 0x7E }, 3, 126)]
    [InlineData(new byte[] { 0x10, 0x04 }, 1, 4)]
    [InlineData(new byte[] { 0x31, 0x02 }, 3, 258)]
    public void ParseHeader_KnownValues(byte[] header, byte state, int length)
    {
        var parsed = RecordHeaderParser.Parse(header, declaredMaxRecordLength: 4095);
        parsed.State.Should().Be(state);
        parsed.Length.Should().Be(length);
    }

    [Fact]
    public void Alignment_255ByteRecordAt0x184()
    {
        var next = RecordHeaderParser.AlignNextOffset(0x184, 2, 255);
        next.Should().Be(0x288);
    }
}