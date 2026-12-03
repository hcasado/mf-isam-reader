using FluentAssertions;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class Ac1dChainTests
{
    [Fact]
    public void Ac1d0126_VariantCounts()
    {
        if (!SampleTestContext.HasSamples)
        {
            return;
        }

        var dict = SampleTestContext.LoadDictionary();
        var rows = SampleTestContext.ReadFac(dict, "AC1D####", "ac1d0126.fac", "0126", new DateOnly(2026, 1, 1));

        rows.Count(r => r.Variant == 3).Should().Be(130);
        rows.Count(r => r.Variant == 4).Should().Be(130);
        rows.Count(r => r.Variant == 5).Should().Be(313);
    }

    [Fact]
    public void Ac1d0126_FirstChain_UnicoSiguienteAndImporteIva()
    {
        if (!SampleTestContext.HasSamples)
        {
            return;
        }

        var dict = SampleTestContext.LoadDictionary();
        var rows = SampleTestContext.ReadFac(dict, "AC1D####", "ac1d0126.fac", "0126", new DateOnly(2026, 1, 1));

        var v3 = rows.Should().ContainSingle(r => r.Variant == 3 && r.Columns["_Offset"]!.Equals(91L)).Subject;
        var v4 = rows.Should().ContainSingle(r => r.Variant == 4 && r.Columns["_Offset"]!.Equals(182L)).Subject;
        var v5 = rows.Should().ContainSingle(r => r.Variant == 5 && r.Columns["_Offset"]!.Equals(273L)).Subject;

        foreach (var link in new[] { v3, v4, v5 })
        {
            link.Columns["Unico"].Should().Be(2);
            link.Columns["Siguiente"].Should().Be(link.Variant);
        }

        v3.Columns["Leyenda"].Should().Be("Gravado");
        v3.Columns["TipoReg"].Should().Be(3);

        v4.Columns["leImporte"].Should().Be(719500m);
        v4.Columns["lePreUni"].Should().Be(719500m);
        v4.Columns["leIva"].Should().Be(10.5m);
        v4.Columns["leImpu"].Should().Be(322002m);
        v4.Columns["leCantidad"].Should().Be(1m);

        v5.Columns["Importe"].Should().Be(719500m);
        v5.Columns["PorcIva"].Should().Be(10.5m);
        v5.Columns["Imputacion"].Should().Be(322002m);
        v5.Columns["AntMayor"].Should().Be(109);
        v5.Columns["ProxMayor"].Should().Be(222);
        v5.Columns["DiaMayor"].Should().Be(28);
    }
}