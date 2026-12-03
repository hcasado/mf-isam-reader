using FluentAssertions;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class Ac1hDecodeTests
{
    [Fact]
    public void Ac1h0126_Record78_BusinessGoldenValues()
    {
        if (!SampleTestContext.HasSamples)
        {
            return;
        }

        var dict = SampleTestContext.LoadDictionary();
        var rows = SampleTestContext.ReadFac(dict, "AC1H####", "ac1h0126.fac", "0126", new DateOnly(2026, 1, 1));

        var row = rows.First(r =>
        {
            var numero = r.Columns["Numero"]?.ToString()?.Trim();
            return string.Equals(numero, "00000078", StringComparison.Ordinal);
        });
        row.Variant.Should().Be(2);
        row.Columns["Numero"].Should().Be("00000078");
        row.Columns["ImporteTotal"].Should().Be(795047.50m);
        row.Columns["ImpDivisa"].Should().Be(795047.50m);
        row.Columns["CAICAE"].Should().Be(0);
        row.Columns["Dia"].Should().Be("28");
        row.Columns["FechaVto"].Should().Be(new DateOnly(2026, 1, 28));
        row.Columns["FechaOrigAnulacion"].Should().Be(new DateOnly(2026, 1, 28));

        var hora = row.Columns["HoraActu"].Should().BeOfType<TimeSpan>().Subject;
        hora.Hours.Should().Be(14);
        hora.Minutes.Should().Be(40);
        hora.Seconds.Should().Be(34);
        hora.Milliseconds.Should().Be(760);
    }
}