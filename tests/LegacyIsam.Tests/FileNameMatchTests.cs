using FluentAssertions;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class FileNameMatchTests
{
    [Fact]
    public void Ac1h0126_MatchesPattern()
    {
        FileNameMatcher.Matches("ac1h####", "ac1h0126").Should().BeTrue();
        var (period, date) = FileNameMatcher.ExtractPeriod("ac1h####", "ac1h0126");
        period.Should().Be("0126");
        date.Should().Be(new DateOnly(2026, 1, 1));
    }

    [Fact]
    public void BancoSis_CaseInsensitive()
    {
        FileNameMatcher.Matches("BancoSis_##", "bancosis_03").Should().BeTrue();
    }
}