using FluentAssertions;
using LegacyIsam.Core.Dictionary;

namespace LegacyIsam.Tests;

public class ActivDecodeTests
{
    [Fact]
    public void Activ_SingleRecord_CodigoActivAndNombreCp850()
    {
        if (!SampleTestContext.HasSamples)
        {
            return;
        }

        var dict = SampleTestContext.LoadDictionary();
        var rows = SampleTestContext.ReadFac(dict, "ACTIV", "activ.fac");

        rows.Should().ContainSingle();
        var row = rows[0];

        row.Columns["CodigoActiv"].Should().Be("464119");
        row.Columns["Nombre"].Should().Be("VENT MAYORIST PRODUC TEXTI NCP");
        row.Columns["_Offset"].Should().Be(0xA8L);
        row.Variant.Should().Be(0);
    }
}